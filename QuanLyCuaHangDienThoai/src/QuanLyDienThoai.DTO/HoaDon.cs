using System;
namespace QuanLyDienThoai.DTO
{
    public class HoaDon
    {
        public int MaHoaDon { get; set; }
        public string MaHienThi { get { return MaHoaDon.ToString("D8"); } }
        public DateTime NgayLap { get; set; }
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public decimal TongTien { get; set; }
    }
}
