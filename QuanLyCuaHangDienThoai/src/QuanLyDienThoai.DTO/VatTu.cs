namespace QuanLyDienThoai.DTO
{
    public class VatTu
    {
        public int MaVT { get; set; }
        public string MaHienThi { get { return MaVT.ToString("D8"); } }
        public string TenVT { get; set; }
        public string DonViTinh { get; set; }
        public decimal DonGiaNhap { get; set; }
        public int TonToiThieu { get; set; }
        public int SoLuongDau { get; set; }
        public bool TrangThai { get; set; }
        public string GhiChu { get; set; }
    }
}
