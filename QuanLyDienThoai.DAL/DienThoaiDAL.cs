using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.DAL
{
    public class DienThoaiDAL
    {
        public List<DienThoai> LayTatCa(string tuKhoa)
        {
            List<DienThoai> ds = new List<DienThoai>();
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                string sql = @"SELECT MaDienThoai, TenDienThoai, Hang, MauSac, RAM, BoNhoTrong, GiaNhap, GiaBan, SoLuong, TonToiThieu, BaoHanhThang, DuongDanAnh
                               FROM dbo.DienThoai
                               WHERE @TuKhoa = N'' OR TenDienThoai LIKE @Tim OR Hang LIKE @Tim OR MauSac LIKE @Tim OR RAM LIKE @Tim OR BoNhoTrong LIKE @Tim
                               ORDER BY MaDienThoai DESC";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
                    cmd.Parameters.AddWithValue("@Tim", "%" + (tuKhoa ?? "") + "%");
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            ds.Add(new DienThoai
                            {
                                MaDienThoai = Convert.ToInt32(rd["MaDienThoai"]),
                                TenDienThoai = rd["TenDienThoai"].ToString(),
                                Hang = rd["Hang"].ToString(),
                                MauSac = rd["MauSac"].ToString(),
                                RAM = rd["RAM"].ToString(),
                                BoNhoTrong = rd["BoNhoTrong"].ToString(),
                                GiaNhap = Convert.ToDecimal(rd["GiaNhap"]),
                                GiaBan = Convert.ToDecimal(rd["GiaBan"]),
                                SoLuong = Convert.ToInt32(rd["SoLuong"]),
                                TonToiThieu = Convert.ToInt32(rd["TonToiThieu"]),
                                BaoHanhThang = Convert.ToInt32(rd["BaoHanhThang"]),
                                DuongDanAnh = rd["DuongDanAnh"] == DBNull.Value ? "" : rd["DuongDanAnh"].ToString()
                            });
                        }
                    }
                }
            }
            return ds;
        }

        public void Them(DienThoai item)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                KiemTraTrungCauHinh(cn, item);
                string sql = @"INSERT INTO dbo.DienThoai(TenDienThoai, Hang, MauSac, RAM, BoNhoTrong, GiaNhap, GiaBan, SoLuong, TonToiThieu, BaoHanhThang, DuongDanAnh)
                               VALUES(@Ten, @Hang, @MauSac, @RAM, @BoNhoTrong, @GiaNhap, @Gia, @SoLuong, @TonToiThieu, @BaoHanh, @Anh)";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    GanThamSo(cmd, item, true);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Sua(DienThoai item)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                KiemTraTrungCauHinh(cn, item);
                // Khong cap nhat SoLuong tai man hinh thong tin dien thoai.
                // Ton kho chi thay doi qua phieu nhap, phieu xuat hoac hoa don ban hang.
                string sql = @"UPDATE dbo.DienThoai SET TenDienThoai=@Ten, Hang=@Hang, MauSac=@MauSac, RAM=@RAM, BoNhoTrong=@BoNhoTrong, GiaNhap=@GiaNhap, GiaBan=@Gia,
                               TonToiThieu=@TonToiThieu, BaoHanhThang=@BaoHanh, DuongDanAnh=@Anh
                               WHERE MaDienThoai=@Ma";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    GanThamSo(cmd, item, false);
                    cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                    if (cmd.ExecuteNonQuery() == 0) throw new Exception("Không tìm thấy điện thoại cần sửa.");
                }
            }
        }

        public void Xoa(int ma)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.DienThoai WHERE MaDienThoai=@Ma", cn))
                {
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new Exception("Không tìm thấy điện thoại cần xóa.");
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547) throw new Exception("Điện thoại đã có trong hóa đơn hoặc phiếu nhập/xuất nên không thể xóa.");
                        throw;
                    }
                }
            }
        }

        private void KiemTraTrungCauHinh(SqlConnection cn, DienThoai item)
        {
            string sql = @"SELECT COUNT(1) FROM dbo.DienThoai
                WHERE TenDienThoai=@Ten AND MauSac=@MauSac AND RAM=@RAM AND BoNhoTrong=@BoNhoTrong
                AND MaDienThoai<>@Ma";
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@Ten", item.TenDienThoai);
                cmd.Parameters.AddWithValue("@MauSac", item.MauSac);
                cmd.Parameters.AddWithValue("@RAM", item.RAM);
                cmd.Parameters.AddWithValue("@BoNhoTrong", item.BoNhoTrong);
                cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new Exception("Phiên bản điện thoại với màu sắc, RAM và bộ nhớ trong này đã tồn tại.");
            }
        }

        private void GanThamSo(SqlCommand cmd, DienThoai item, bool themSoLuong)
        {
            cmd.Parameters.AddWithValue("@Ten", item.TenDienThoai);
            cmd.Parameters.AddWithValue("@Hang", item.Hang);
            cmd.Parameters.AddWithValue("@MauSac", item.MauSac);
            cmd.Parameters.AddWithValue("@RAM", item.RAM);
            cmd.Parameters.AddWithValue("@BoNhoTrong", item.BoNhoTrong);
            cmd.Parameters.AddWithValue("@GiaNhap", item.GiaNhap);
            cmd.Parameters.AddWithValue("@Gia", item.GiaBan);
            if (themSoLuong)
                cmd.Parameters.AddWithValue("@SoLuong", item.SoLuong);
            cmd.Parameters.AddWithValue("@TonToiThieu", item.TonToiThieu);
            cmd.Parameters.AddWithValue("@BaoHanh", item.BaoHanhThang);
            cmd.Parameters.AddWithValue("@Anh", string.IsNullOrWhiteSpace(item.DuongDanAnh) ? (object)DBNull.Value : item.DuongDanAnh);
        }
    }
}
