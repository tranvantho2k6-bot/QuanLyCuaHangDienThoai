namespace QuanLyDienThoai.DTO
{
    public class DienThoai
    {
        public int MaDienThoai { get; set; }
        public string MaHienThi { get { return MaDienThoai.ToString("D8"); } }
        public string TenDienThoai { get; set; }
        public string Hang { get; set; }
        public string MauSac { get; set; }
        public string RAM { get; set; }
        public string BoNhoTrong { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public int TonToiThieu { get; set; }
        public int BaoHanhThang { get; set; }
        public string DuongDanAnh { get; set; }
        public string TinhTrang
        {
            get
            {
                if (SoLuong == 0) return "Hết hàng";
                if (SoLuong <= TonToiThieu) return "Sắp hết";
                return "Đủ hàng";
            }
        }
        public string CauHinhHienThi
        {
            get { return (MauSac ?? "") + " / RAM " + (RAM ?? "") + " / " + (BoNhoTrong ?? ""); }
        }
        public string TenHienThi
        {
            get { return TenDienThoai + " - " + CauHinhHienThi + " - " + GiaBan.ToString("N0") + " đ (còn " + SoLuong + ")"; }
        }
    }
}
