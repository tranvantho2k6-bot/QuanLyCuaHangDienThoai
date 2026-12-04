using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.DAL
{
    public class KhachHangDAL
    {
        public List<KhachHang> LayTatCa(string tuKhoa)
        {
            List<KhachHang> ds = new List<KhachHang>();
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                string sql = @"SELECT MaKhachHang, HoTen, SoDienThoai, DiaChi FROM dbo.KhachHang
                               WHERE @TuKhoa=N'' OR HoTen LIKE @Tim OR SoDienThoai LIKE @Tim
                               ORDER BY MaKhachHang DESC";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
                    cmd.Parameters.AddWithValue("@Tim", "%" + (tuKhoa ?? "") + "%");
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                            ds.Add(new KhachHang
                            {
                                MaKhachHang = Convert.ToInt32(rd["MaKhachHang"]),
                                HoTen = rd["HoTen"].ToString(),
                                SoDienThoai = rd["SoDienThoai"].ToString(),
                                DiaChi = rd["DiaChi"] == DBNull.Value ? "" : rd["DiaChi"].ToString()
                            });
                    }
                }
            }
            return ds;
        }

        public bool SoDienThoaiDaTonTai(string sdt, int boQuaMa)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.KhachHang WHERE SoDienThoai=@SDT AND MaKhachHang<>@Ma", cn))
                {
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    cmd.Parameters.AddWithValue("@Ma", boQuaMa);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public void Them(KhachHang item) { Luu(item, false); }
        public void Sua(KhachHang item) { Luu(item, true); }

        private void Luu(KhachHang item, bool sua)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                string sql = sua
                    ? "UPDATE dbo.KhachHang SET HoTen=@Ten, SoDienThoai=@SDT, DiaChi=@DiaChi WHERE MaKhachHang=@Ma"
                    : "INSERT INTO dbo.KhachHang(HoTen, SoDienThoai, DiaChi) VALUES(@Ten, @SDT, @DiaChi)";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Ten", item.HoTen);
                    cmd.Parameters.AddWithValue("@SDT", item.SoDienThoai);
                    cmd.Parameters.AddWithValue("@DiaChi", item.DiaChi ?? "");
                    if (sua) cmd.Parameters.AddWithValue("@Ma", item.MaKhachHang);
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 0 && sua) throw new Exception("Không tìm thấy khách hàng cần sửa.");
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601) throw new Exception("Số điện thoại đã được sử dụng bởi khách hàng khác.");
                        throw;
                    }
                }
            }
        }

        public void Xoa(int ma)
        {
            using (SqlConnection cn = Db.GetConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.KhachHang WHERE MaKhachHang=@Ma", cn))
                {
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new Exception("Không tìm thấy khách hàng cần xóa.");
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547) throw new Exception("Khách hàng đã phát sinh hóa đơn nên không thể xóa.");
                        throw;
                    }
                }
            }
        }
    }
}
