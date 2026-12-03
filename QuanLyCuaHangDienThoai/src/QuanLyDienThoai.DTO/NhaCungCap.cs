namespace QuanLyDienThoai.DTO
{
    public class NhaCungCap
    {
        public int MaNCC { get; set; }
        public string MaHienThi { get { return MaNCC.ToString("D8"); } }
        public string TenNCC { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public bool TrangThai { get; set; }
    }
}
