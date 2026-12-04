using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.DAL
{
    public class KhoDAL
    {
        public DataTable LayNhaCungCap()
        {
            return Db.GetTable(@"SELECT MaNCC, RIGHT('00000000' + CONVERT(VARCHAR(8), MaNCC), 8) AS MaHienThi,
                TenNCC, SDT, Email, DiaChi, TrangThai FROM dbo.NhaCungCap ORDER BY MaNCC DESC");
        }

        public DataTable LayTaiKhoan()
        {
            return Db.GetTable(@"SELECT TenDangNhap, HoTen, VaiTro FROM dbo.TaiKhoan
                WHERE TrangThai=1
                ORDER BY CASE WHEN VaiTro=N'Quản lý kho' THEN 0 ELSE 1 END, HoTen");
        }

        public DataTable LayVatTu()
        {
            return Db.GetTable(@"SELECT MaVT, RIGHT('00000000' + CONVERT(VARCHAR(8), MaVT), 8) AS MaHienThi,
                TenVT, DonViTinh, DonGiaNhap, TonToiThieu, SoLuongDau, TrangThai, GhiChu
                FROM dbo.VatTu ORDER BY MaVT DESC");
        }

        public DataTable LayHangHoaNhapXuat()
        {
            return Db.GetTable(@"SELECT N'DT' AS LoaiHang, d.MaDienThoai, CAST(NULL AS INT) AS MaVT,
                    d.TenDienThoai + N' - ' + d.MauSac + N' / RAM ' + d.RAM + N' / ' + d.BoNhoTrong AS TenHang, N'Cái' AS DonViTinh, d.GiaNhap AS DonGiaNhap,
                    d.SoLuong AS SoLuongTon
                FROM dbo.DienThoai d
                UNION ALL
                SELECT N'VT' AS LoaiHang, CAST(NULL AS INT) AS MaDienThoai, v.MaVT,
                    v.TenVT AS TenHang, v.DonViTinh, v.DonGiaNhap,
                    k.SoLuongTon
                FROM dbo.VatTu v
                INNER JOIN dbo.TonKho k ON k.MaVT=v.MaVT AND k.LoaiHang=N'Phụ kiện'
                WHERE v.TrangThai=1
                ORDER BY TenHang");
        }

        public DataTable LayTonKho()
        {
            return Db.GetTable(@"SELECT LoaiHang, MaDienThoai, MaVT, MaHienThi, TenHang, MauSac, RAM, BoNhoTrong, DonViTinh,
                SoLuongDau, TongNhap, TongXuat, SoLuongTon, TonToiThieu, TinhTrang, DonGiaNhap
                FROM dbo.TonKho ORDER BY LoaiHang, TenHang");
        }

        public int LaySoLuongCapSac()
        {
            object value = Db.ExecuteScalar(@"SELECT ISNULL(MAX(SoLuongTon),0) FROM dbo.TonKho
                WHERE LoaiHang=N'Phụ kiện' AND TenHang=N'Cáp sạc USB-C'");
            return Convert.ToInt32(value);
        }

        public int LayTongDienThoaiTonKho()
        {
            object value = Db.ExecuteScalar("SELECT ISNULL(SUM(SoLuong),0) FROM dbo.DienThoai");
            return Convert.ToInt32(value);
        }

        public DataTable LayPhieuNhap()
        {
            return Db.GetTable(@"SELECT pn.MaPN, RIGHT('00000000' + CONVERT(VARCHAR(8), pn.MaPN), 8) AS MaHienThi,
                pn.NgayNhap, ncc.TenNCC, tk.HoTen AS NguoiLap, pn.TongTien, pn.GhiChu
                FROM dbo.PhieuNhap pn INNER JOIN dbo.NhaCungCap ncc ON pn.MaNCC=ncc.MaNCC
                INNER JOIN dbo.TaiKhoan tk ON pn.TenDangNhap=tk.TenDangNhap ORDER BY pn.MaPN DESC");
        }

        public DataTable LayPhieuXuat()
        {
            return Db.GetTable(@"SELECT px.MaPX, RIGHT('00000000' + CONVERT(VARCHAR(8), px.MaPX), 8) AS MaHienThi,
                px.NgayXuat, tk.HoTen AS NguoiLap, px.NguoiNhan, px.LyDo, px.GhiChu
                FROM dbo.PhieuXuat px INNER JOIN dbo.TaiKhoan tk ON px.TenDangNhap=tk.TenDangNhap
                ORDER BY px.MaPX DESC");
        }

        public void ThemNhaCungCap(NhaCungCap item) { LuuNhaCungCap(item, false); }
        public void SuaNhaCungCap(NhaCungCap item) { LuuNhaCungCap(item, true); }

        private void LuuNhaCungCap(NhaCungCap item, bool sua)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                string sql = sua
                    ? @"UPDATE dbo.NhaCungCap SET TenNCC=@Ten, SDT=@SDT, Email=@Email, DiaChi=@DiaChi, TrangThai=@TrangThai WHERE MaNCC=@Ma"
                    : @"INSERT INTO dbo.NhaCungCap(TenNCC, SDT, Email, DiaChi, TrangThai) VALUES(@Ten, @SDT, @Email, @DiaChi, @TrangThai)";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Ten", item.TenNCC);
                    cmd.Parameters.AddWithValue("@SDT", item.SDT);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(item.Email) ? (object)DBNull.Value : item.Email);
                    cmd.Parameters.AddWithValue("@DiaChi", item.DiaChi ?? "");
                    cmd.Parameters.AddWithValue("@TrangThai", item.TrangThai);
                    if (sua) cmd.Parameters.AddWithValue("@Ma", item.MaNCC);
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 0 && sua) throw new Exception("Không tìm thấy nhà cung cấp cần sửa.");
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601) throw new Exception("Số điện thoại nhà cung cấp đã được sử dụng.");
                        throw;
                    }
                }
            }
        }

        public void XoaNhaCungCap(int ma)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.NhaCungCap WHERE MaNCC=@Ma", cn))
                {
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new Exception("Không tìm thấy nhà cung cấp cần xóa.");
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547) throw new Exception("Nhà cung cấp đã có phiếu nhập nên không thể xóa.");
                        throw;
                    }
                }
            }
        }

        public void ThemVatTu(VatTu item) { LuuVatTu(item, false); }
        public void SuaVatTu(VatTu item) { LuuVatTu(item, true); }

        private void LuuVatTu(VatTu item, bool sua)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlTransaction tran = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        bool laCapSacHeThong = false;
                        if (sua)
                        {
                            using (SqlCommand cmd = new SqlCommand("SELECT TenVT FROM dbo.VatTu WITH (UPDLOCK,HOLDLOCK) WHERE MaVT=@Ma", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ma", item.MaVT);
                                object value = cmd.ExecuteScalar();
                                if (value == null || value == DBNull.Value) throw new Exception("Không tìm thấy vật tư cần sửa.");
                                laCapSacHeThong = string.Equals(value.ToString(), "Cáp sạc USB-C", StringComparison.OrdinalIgnoreCase);
                            }
                        }

                        if (laCapSacHeThong)
                        {
                            if (!string.Equals(item.TenVT.Trim(), "Cáp sạc USB-C", StringComparison.OrdinalIgnoreCase) || !item.TrangThai)
                                throw new Exception("Cáp sạc USB-C là mặt hàng dùng cho quà tặng. Không thể đổi tên hoặc ngừng kinh doanh mặt hàng này.");

                            int tongNhap;
                            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM dbo.ChiTietPhieuNhap WHERE MaVT=@Ma", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ma", item.MaVT);
                                tongNhap = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            int tongXuat;
                            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM dbo.ChiTietPhieuXuat WHERE MaVT=@Ma", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ma", item.MaVT);
                                tongXuat = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                            int tongDienThoai;
                            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM dbo.DienThoai WITH (UPDLOCK,HOLDLOCK)", cn, tran))
                                tongDienThoai = Convert.ToInt32(cmd.ExecuteScalar());

                            int tonCapSauSua = item.SoLuongDau + tongNhap - tongXuat;
                            if (tonCapSauSua < tongDienThoai)
                                throw new Exception("Không thể giảm số lượng cáp sạc xuống " + tonCapSauSua +
                                    " vì kho đang có " + tongDienThoai + " điện thoại. Cần giữ ít nhất một cáp cho mỗi điện thoại.");
                        }
                        else if (!sua && string.Equals(item.TenVT.Trim(), "Cáp sạc USB-C", StringComparison.OrdinalIgnoreCase))
                        {
                            int tongDienThoai;
                            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM dbo.DienThoai WITH (UPDLOCK,HOLDLOCK)", cn, tran))
                                tongDienThoai = Convert.ToInt32(cmd.ExecuteScalar());
                            if (item.SoLuongDau < tongDienThoai)
                                throw new Exception("Số lượng cáp sạc ban đầu phải lớn hơn hoặc bằng số điện thoại đang có trong kho (" + tongDienThoai + ").");
                        }

                        string sql = sua
                            ? @"UPDATE dbo.VatTu SET TenVT=@Ten, DonViTinh=@DonVi, DonGiaNhap=@Gia,
                                TonToiThieu=@TonMin, SoLuongDau=@Dau, TrangThai=@TrangThai, GhiChu=@GhiChu WHERE MaVT=@Ma"
                            : @"INSERT INTO dbo.VatTu(TenVT, DonViTinh, DonGiaNhap, TonToiThieu, SoLuongDau, TrangThai, GhiChu)
                                VALUES(@Ten, @DonVi, @Gia, @TonMin, @Dau, @TrangThai, @GhiChu)";
                        using (SqlCommand cmd = new SqlCommand(sql, cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Ten", item.TenVT);
                            cmd.Parameters.AddWithValue("@DonVi", item.DonViTinh);
                            cmd.Parameters.AddWithValue("@Gia", item.DonGiaNhap);
                            cmd.Parameters.AddWithValue("@TonMin", item.TonToiThieu);
                            cmd.Parameters.AddWithValue("@Dau", item.SoLuongDau);
                            cmd.Parameters.AddWithValue("@TrangThai", item.TrangThai);
                            cmd.Parameters.AddWithValue("@GhiChu", item.GhiChu ?? "");
                            if (sua) cmd.Parameters.AddWithValue("@Ma", item.MaVT);
                            try
                            {
                                if (cmd.ExecuteNonQuery() == 0 && sua) throw new Exception("Không tìm thấy vật tư cần sửa.");
                            }
                            catch (SqlException ex)
                            {
                                if (ex.Number == 2627 || ex.Number == 2601) throw new Exception("Tên vật tư đã tồn tại.");
                                throw;
                            }
                        }
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public void XoaVatTu(int ma)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand check = new SqlCommand("SELECT TenVT FROM dbo.VatTu WHERE MaVT=@Ma", cn))
                {
                    check.Parameters.AddWithValue("@Ma", ma);
                    object value = check.ExecuteScalar();
                    if (value != null && value != DBNull.Value && string.Equals(value.ToString(), "Cáp sạc USB-C", StringComparison.OrdinalIgnoreCase))
                        throw new Exception("Không thể xóa Cáp sạc USB-C vì đây là mặt hàng dùng để tặng kèm khi bán điện thoại.");
                }
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.VatTu WHERE MaVT=@Ma", cn))
                {
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new Exception("Không tìm thấy vật tư cần xóa.");
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547) throw new Exception("Vật tư đã có trong phiếu nhập hoặc phiếu xuất nên không thể xóa.");
                        throw;
                    }
                }
            }
        }

        public int TaoPhieuNhap(int maNCC, string tenDangNhap, string ghiChu, List<KhoDong> ds)
        {
            if (ds == null || ds.Count == 0) throw new Exception("Danh sách nhập kho đang trống.");
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlTransaction tran = cn.BeginTransaction())
                {
                    try
                    {
                        decimal tongTien = 0;
                        foreach (KhoDong item in ds) tongTien += item.SoLuong * item.DonGia;
                        int maPN;
                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.PhieuNhap(MaNCC, TenDangNhap, NgayNhap, TongTien, GhiChu)
                            VALUES(@NCC, @TaiKhoan, GETDATE(), @Tong, @GhiChu); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@NCC", maNCC);
                            cmd.Parameters.AddWithValue("@TaiKhoan", tenDangNhap);
                            cmd.Parameters.AddWithValue("@Tong", tongTien);
                            cmd.Parameters.AddWithValue("@GhiChu", ghiChu ?? "");
                            maPN = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (KhoDong item in ds)
                        {
                            if (item.LoaiHang == "DT")
                            {
                                using (SqlCommand cmd = new SqlCommand(@"UPDATE dbo.DienThoai
                                    SET SoLuong=SoLuong+@SL, GiaNhap=@Gia WHERE MaDienThoai=@Ma", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmd.Parameters.AddWithValue("@Gia", item.DonGia);
                                    cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                                    if (cmd.ExecuteNonQuery() != 1) throw new Exception("Không tìm thấy điện thoại " + item.TenVT + ".");
                                }
                                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ChiTietPhieuNhap(MaPN, MaDienThoai, SoLuong, DonGiaNhap)
                                    VALUES(@PN, @Ma, @SL, @Gia)", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@PN", maPN);
                                    cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                                    cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmd.Parameters.AddWithValue("@Gia", item.DonGia);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ChiTietPhieuNhap(MaPN, MaVT, SoLuong, DonGiaNhap)
                                    VALUES(@PN, @Ma, @SL, @Gia)", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@PN", maPN);
                                    cmd.Parameters.AddWithValue("@Ma", item.MaVT);
                                    cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmd.Parameters.AddWithValue("@Gia", item.DonGia);
                                    cmd.ExecuteNonQuery();
                                }
                                using (SqlCommand cmd = new SqlCommand("UPDATE dbo.VatTu SET DonGiaNhap=@Gia WHERE MaVT=@Ma", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@Gia", item.DonGia);
                                    cmd.Parameters.AddWithValue("@Ma", item.MaVT);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        tran.Commit();
                        return maPN;
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
        }

        public int TaoPhieuXuat(string tenDangNhap, string nguoiNhan, string lyDo, string ghiChu, List<KhoDong> ds)
        {
            if (ds == null || ds.Count == 0) throw new Exception("Danh sách xuất kho đang trống.");
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlTransaction tran = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        foreach (KhoDong item in ds)
                        {
                            if (item.LoaiHang == "DT")
                            {
                                using (SqlCommand cmd = new SqlCommand("SELECT SoLuong FROM dbo.DienThoai WITH (UPDLOCK,HOLDLOCK) WHERE MaDienThoai=@Ma", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                                    object value = cmd.ExecuteScalar();
                                    if (value == null || value == DBNull.Value) throw new Exception("Không tìm thấy điện thoại: " + item.TenVT);
                                    int ton = Convert.ToInt32(value);
                                    if (item.SoLuong > ton) throw new Exception("Điện thoại " + item.TenVT + " chỉ còn " + ton + " cái.");
                                }
                            }
                            else
                            {
                                string sqlTon = @"SELECT vt.SoLuongDau
                                    + ISNULL((SELECT SUM(ct.SoLuong) FROM dbo.ChiTietPhieuNhap ct WHERE ct.MaVT=vt.MaVT), 0)
                                    - ISNULL((SELECT SUM(cx.SoLuong) FROM dbo.ChiTietPhieuXuat cx WHERE cx.MaVT=vt.MaVT), 0)
                                    FROM dbo.VatTu vt WITH (UPDLOCK, HOLDLOCK) WHERE vt.MaVT=@MaVT AND vt.TrangThai=1";
                                using (SqlCommand cmd = new SqlCommand(sqlTon, cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@MaVT", item.MaVT);
                                    object value = cmd.ExecuteScalar();
                                    if (value == null || value == DBNull.Value) throw new Exception("Không tìm thấy vật tư đang hoạt động: " + item.TenVT);
                                    int ton = Convert.ToInt32(value);
                                    if (item.SoLuong > ton) throw new Exception("Vật tư " + item.TenVT + " chỉ còn " + ton + " " + item.DonViTinh + ".");
                                }
                            }
                        }

                        // Không cho xuất cáp sạc nếu thao tác làm số cáp còn lại thấp hơn số điện thoại trong kho.
                        int soDienThoaiXuat = 0;
                        foreach (KhoDong dong in ds)
                            if (dong.LoaiHang == "DT") soDienThoaiXuat += dong.SoLuong;

                        int maCapSac = 0;
                        using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 MaVT FROM dbo.VatTu WITH (UPDLOCK, HOLDLOCK)
                            WHERE TenVT=N'Cáp sạc USB-C'", cn, tran))
                        {
                            object value = cmd.ExecuteScalar();
                            if (value != null && value != DBNull.Value) maCapSac = Convert.ToInt32(value);
                        }

                        int soCapSacXuat = 0;
                        if (maCapSac > 0)
                        {
                            foreach (KhoDong dong in ds)
                                if (dong.LoaiHang == "VT" && dong.MaVT == maCapSac) soCapSacXuat += dong.SoLuong;
                        }

                        if (soCapSacXuat > 0)
                        {
                            int tongDienThoai;
                            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM dbo.DienThoai WITH (UPDLOCK,HOLDLOCK)", cn, tran))
                                tongDienThoai = Convert.ToInt32(cmd.ExecuteScalar());

                            int tonCapSac;
                            using (SqlCommand cmd = new SqlCommand(@"SELECT SoLuongDau
                                + ISNULL((SELECT SUM(ct.SoLuong) FROM dbo.ChiTietPhieuNhap ct WHERE ct.MaVT=vt.MaVT),0)
                                - ISNULL((SELECT SUM(cx.SoLuong) FROM dbo.ChiTietPhieuXuat cx WHERE cx.MaVT=vt.MaVT),0)
                                FROM dbo.VatTu vt WITH (UPDLOCK,HOLDLOCK) WHERE vt.MaVT=@MaVT", cn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaVT", maCapSac);
                                tonCapSac = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            int dienThoaiSauXuat = tongDienThoai - soDienThoaiXuat;
                            int capSauXuat = tonCapSac - soCapSacXuat;
                            if (capSauXuat < dienThoaiSauXuat)
                                throw new Exception("Không thể xuất số cáp sạc này. Sau phiếu xuất sẽ còn " + capSauXuat +
                                    " cáp nhưng còn " + dienThoaiSauXuat + " điện thoại trong kho. Cần giữ đủ một cáp cho mỗi điện thoại.");
                        }

                        int maPX;
                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.PhieuXuat(TenDangNhap, NgayXuat, NguoiNhan, LyDo, GhiChu)
                            VALUES(@TaiKhoan, GETDATE(), @NguoiNhan, @LyDo, @GhiChu); SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@TaiKhoan", tenDangNhap);
                            cmd.Parameters.AddWithValue("@NguoiNhan", nguoiNhan ?? "");
                            cmd.Parameters.AddWithValue("@LyDo", lyDo);
                            cmd.Parameters.AddWithValue("@GhiChu", ghiChu ?? "");
                            maPX = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (KhoDong item in ds)
                        {
                            if (item.LoaiHang == "DT")
                            {
                                using (SqlCommand cmd = new SqlCommand("UPDATE dbo.DienThoai SET SoLuong=SoLuong-@SL WHERE MaDienThoai=@Ma", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                                    cmd.ExecuteNonQuery();
                                }
                                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ChiTietPhieuXuat(MaPX, MaDienThoai, SoLuong, DonGiaXuat)
                                    VALUES(@PX, @Ma, @SL, @Gia)", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@PX", maPX);
                                    cmd.Parameters.AddWithValue("@Ma", item.MaDienThoai);
                                    cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmd.Parameters.AddWithValue("@Gia", item.DonGia);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.ChiTietPhieuXuat(MaPX, MaVT, SoLuong, DonGiaXuat)
                                    VALUES(@PX, @Ma, @SL, @Gia)", cn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@PX", maPX);
                                    cmd.Parameters.AddWithValue("@Ma", item.MaVT);
                                    cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    cmd.Parameters.AddWithValue("@Gia", item.DonGia);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        tran.Commit();
                        return maPX;
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
        }

        public DataTable LayChiTietPhieuNhap(int maPN)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT RIGHT('00000000' + CONVERT(VARCHAR(8), ISNULL(ct.MaDienThoai, ct.MaVT)), 8) AS MaHang,
                    CASE WHEN ct.MaDienThoai IS NOT NULL THEN N'Điện thoại' ELSE N'Phụ kiện' END AS LoaiHang,
                    CASE WHEN dt.MaDienThoai IS NOT NULL THEN dt.TenDienThoai + N' - ' + dt.MauSac + N' / RAM ' + dt.RAM + N' / ' + dt.BoNhoTrong ELSE vt.TenVT END AS TenHang,
                    dt.MauSac, dt.RAM, dt.BoNhoTrong, ct.SoLuong,
                    CASE WHEN dt.MaDienThoai IS NOT NULL THEN N'Cái' ELSE vt.DonViTinh END AS DonViTinh,
                    ct.DonGiaNhap, ct.ThanhTien
                    FROM dbo.ChiTietPhieuNhap ct
                    LEFT JOIN dbo.DienThoai dt ON ct.MaDienThoai=dt.MaDienThoai
                    LEFT JOIN dbo.VatTu vt ON ct.MaVT=vt.MaVT
                    WHERE ct.MaPN=@Ma ORDER BY TenHang", cn))
                {
                    cmd.Parameters.AddWithValue("@Ma", maPN);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable(); adapter.Fill(table); return table;
                    }
                }
            }
        }

        public DataTable LayChiTietPhieuXuat(int maPX)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT RIGHT('00000000' + CONVERT(VARCHAR(8), ISNULL(ct.MaDienThoai, ct.MaVT)), 8) AS MaHang,
                    CASE WHEN ct.MaDienThoai IS NOT NULL THEN N'Điện thoại' ELSE N'Phụ kiện' END AS LoaiHang,
                    CASE WHEN dt.MaDienThoai IS NOT NULL THEN dt.TenDienThoai + N' - ' + dt.MauSac + N' / RAM ' + dt.RAM + N' / ' + dt.BoNhoTrong ELSE vt.TenVT END AS TenHang,
                    dt.MauSac, dt.RAM, dt.BoNhoTrong, ct.SoLuong,
                    CASE WHEN dt.MaDienThoai IS NOT NULL THEN N'Cái' ELSE vt.DonViTinh END AS DonViTinh,
                    ct.DonGiaXuat, ct.ThanhTien
                    FROM dbo.ChiTietPhieuXuat ct
                    LEFT JOIN dbo.DienThoai dt ON ct.MaDienThoai=dt.MaDienThoai
                    LEFT JOIN dbo.VatTu vt ON ct.MaVT=vt.MaVT
                    WHERE ct.MaPX=@Ma ORDER BY TenHang", cn))
                {
                    cmd.Parameters.AddWithValue("@Ma", maPX);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable(); adapter.Fill(table); return table;
                    }
                }
            }
        }
    }
}
