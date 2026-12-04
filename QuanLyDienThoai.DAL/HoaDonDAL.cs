using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.DAL
{
    public class HoaDonDAL
    {
        public int TaoHoaDon(int maKhachHang, string tenDangNhap, List<ChiTietHoaDon> chiTiet, out bool daTangCap)
        {
            daTangCap = false;
            if (maKhachHang <= 0) throw new Exception("Mã khách hàng không hợp lệ.");
            if (string.IsNullOrWhiteSpace(tenDangNhap)) throw new Exception("Chưa chọn nhân viên bán hàng.");
            if (chiTiet == null || chiTiet.Count == 0) throw new Exception("Giỏ hàng đang trống.");

            int tongSoDienThoai = 0;
            HashSet<int> maDienThoaiDaCo = new HashSet<int>();
            foreach (ChiTietHoaDon dong in chiTiet)
            {
                if (dong == null || dong.MaDienThoai <= 0 || dong.SoLuong <= 0)
                    throw new Exception("Chi tiết hóa đơn không hợp lệ.");
                if (!maDienThoaiDaCo.Add(dong.MaDienThoai))
                    throw new Exception("Hóa đơn có phiên bản điện thoại bị lặp. Vui lòng gộp số lượng.");
                tongSoDienThoai += dong.SoLuong;
            }
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlTransaction tran = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(@"SELECT COUNT(1) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                            WHERE TenDangNhap=@TaiKhoan AND TrangThai=1", cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@TaiKhoan", tenDangNhap.Trim());
                            if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                                throw new Exception("Tài khoản nhân viên bán hàng không tồn tại hoặc đã ngừng hoạt động.");
                        }

                        decimal tongTien = 0;
                        List<ChiTietHoaDon> dsDaTinh = new List<ChiTietHoaDon>();
                        foreach (ChiTietHoaDon item in chiTiet)
                        {
                            decimal gia;
                            using (SqlCommand cmd = new SqlCommand("SELECT GiaBan FROM dbo.DienThoai WITH (UPDLOCK,HOLDLOCK) WHERE MaDienThoai=@Ma AND SoLuong>=@SL", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                                cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                object value = cmd.ExecuteScalar();
                                if (value == null || value == DBNull.Value)
                                    throw new Exception("Điện thoại mã " + item.MaDienThoai.ToString("D8") + " không tồn tại hoặc không đủ hàng.");
                                gia = Convert.ToDecimal(value);
                            }
                            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.DienThoai SET SoLuong=SoLuong-@SL WHERE MaDienThoai=@Ma AND SoLuong>=@SL", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                                cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                if (cmd.ExecuteNonQuery() != 1) throw new Exception("Số lượng tồn kho đã thay đổi. Hãy tải lại danh sách.");
                            }
                            ChiTietHoaDon dong = new ChiTietHoaDon
                            {
                                MaDienThoai = item.MaDienThoai,
                                SoLuong = item.SoLuong,
                                DonGia = gia,
                                ThanhTien = gia * item.SoLuong
                            };
                            dsDaTinh.Add(dong);
                            tongTien += dong.ThanhTien;
                        }

                        int maHoaDon;
                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.HoaDon(MaKhachHang, NgayLap, TongTien)
                            VALUES(@MaKH, GETDATE(), @Tong); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaKH", maKhachHang);
                            cmd.Parameters.Add("@Tong", SqlDbType.Decimal).Value = tongTien;
                            cmd.Parameters["@Tong"].Precision = 18;
                            cmd.Parameters["@Tong"].Scale = 2;
                            maHoaDon = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (ChiTietHoaDon item in dsDaTinh)
                        {
                            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ChiTietHoaDon(MaHoaDon, MaDienThoai, SoLuong, DonGia, ThanhTien)
                                VALUES(@MaHD, @MaDT, @SL, @Gia, @Tien)", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                                cmd.Parameters.AddWithValue("@MaDT", item.MaDienThoai);
                                cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                cmd.Parameters.AddWithValue("@Gia", item.DonGia);
                                cmd.Parameters.AddWithValue("@Tien", item.ThanhTien);
                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new Exception("Không thể lưu chi tiết hóa đơn.");
                            }
                        }

                        // Moi dien thoai ban ra duoc tang kem mot cap sac neu kho con du.
                        int maCapSac = 0;
                        int tonCapSac = 0;
                        using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 vt.MaVT,
                                vt.SoLuongDau
                                + ISNULL((SELECT SUM(ct.SoLuong) FROM dbo.ChiTietPhieuNhap ct WHERE ct.MaVT=vt.MaVT), 0)
                                - ISNULL((SELECT SUM(cx.SoLuong) FROM dbo.ChiTietPhieuXuat cx WHERE cx.MaVT=vt.MaVT), 0)
                            FROM dbo.VatTu vt WITH (UPDLOCK, HOLDLOCK)
                            WHERE vt.TenVT=N'Cáp sạc USB-C' AND vt.TrangThai=1", cn, tran))
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                maCapSac = Convert.ToInt32(rd[0]);
                                tonCapSac = Convert.ToInt32(rd[1]);
                            }
                        }

                        int tongDienThoaiConLai;
                        using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM dbo.DienThoai WITH (UPDLOCK,HOLDLOCK)", cn, tran))
                        {
                            tongDienThoaiConLai = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Chi tang cap khi sau giao dich, so cap con lai van du de phu so may con trong kho.
                        if (maCapSac > 0 && tonCapSac >= tongDienThoaiConLai + tongSoDienThoai)
                        {
                            int maPX;
                            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.PhieuXuat(TenDangNhap, NgayXuat, NguoiNhan, LyDo, GhiChu)
                                VALUES(@TaiKhoan, GETDATE(), N'Khách mua hàng', N'Tặng kèm cáp sạc khi bán điện thoại', @GhiChu);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@TaiKhoan", tenDangNhap.Trim());
                                cmd.Parameters.AddWithValue("@GhiChu", "Cáp sạc tặng kèm theo hóa đơn " + maHoaDon.ToString("D8"));
                                maPX = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ChiTietPhieuXuat(MaPX, MaVT, SoLuong, DonGiaXuat)
                                VALUES(@PX, @MaVT, @SL, 0)", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@PX", maPX);
                                cmd.Parameters.AddWithValue("@MaVT", maCapSac);
                                cmd.Parameters.AddWithValue("@SL", tongSoDienThoai);
                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new Exception("Không thể lưu chi tiết phiếu xuất cáp sạc.");
                            }
                            daTangCap = true;
                        }
                        tran.Commit();
                        return maHoaDon;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public int LaySoLuongCapSac()
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT ISNULL(MAX(SoLuongDau + ISNULL(TongNhap,0) - ISNULL(TongXuat,0)),0)
                    FROM dbo.TonKho WHERE LoaiHang=N'Phụ kiện' AND TenHang=N'Cáp sạc USB-C'", cn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<HoaDon> LayTatCa()
        {
            List<HoaDon> ds = new List<HoaDon>();
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                string sql = @"SELECT h.MaHoaDon, h.NgayLap, h.MaKhachHang, k.HoTen AS TenKhachHang, k.SoDienThoai, h.TongTien
                               FROM dbo.HoaDon h INNER JOIN dbo.KhachHang k ON h.MaKhachHang=k.MaKhachHang
                               ORDER BY h.MaHoaDon DESC";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) ds.Add(new HoaDon
                    {
                        MaHoaDon = Convert.ToInt32(rd["MaHoaDon"]),
                        NgayLap = Convert.ToDateTime(rd["NgayLap"]),
                        MaKhachHang = Convert.ToInt32(rd["MaKhachHang"]),
                        TenKhachHang = rd["TenKhachHang"].ToString(),
                        SoDienThoai = rd["SoDienThoai"].ToString(),
                        TongTien = Convert.ToDecimal(rd["TongTien"])
                    });
                }
            }
            return ds;
        }

        public DataTable LayChiTiet(int maHoaDon)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                string sql = @"SELECT RIGHT('00000000' + CONVERT(VARCHAR(8), c.MaDienThoai), 8) AS MaDienThoai,
                    d.TenDienThoai, d.MauSac, d.RAM, d.BoNhoTrong, c.SoLuong, c.DonGia, c.ThanhTien
                    FROM dbo.ChiTietHoaDon c INNER JOIN dbo.DienThoai d ON c.MaDienThoai=d.MaDienThoai
                    WHERE c.MaHoaDon=@Ma ORDER BY d.TenDienThoai";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Ma", maHoaDon);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }
    }
}
