namespace QuanLyDienThoai.DTO
{
    public class KhachHang
    {
        public int MaKhachHang { get; set; }
        public string MaHienThi { get { return MaKhachHang.ToString("D8"); } }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public string TenHienThi { get { return HoTen + " - " + SoDienThoai; } }
    }
}
