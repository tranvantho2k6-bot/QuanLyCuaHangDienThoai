namespace QuanLyDienThoai.DTO
{
    public class GioHangItem
    {
        public int MaDienThoai { get; set; }
        public string MaHienThi { get { return MaDienThoai.ToString("D8"); } }
        public string TenDienThoai { get; set; }
        public string MauSac { get; set; }
        public string RAM { get; set; }
        public string BoNhoTrong { get; set; }
        public string CauHinhHienThi { get { return (MauSac ?? "") + " / RAM " + (RAM ?? "") + " / " + (BoNhoTrong ?? ""); } }
        public string TenHienThi { get { return TenDienThoai + " - " + CauHinhHienThi; } }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGia; } }
    }
}
