using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using QuanLyDienThoai.DAL;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.BLL
{
    public class KhoBLL
    {
        private readonly KhoDAL dal = new KhoDAL();
        public DataTable LayNhaCungCap() { return dal.LayNhaCungCap(); }
        public DataTable LayTaiKhoan() { return dal.LayTaiKhoan(); }
        public DataTable LayVatTu() { return dal.LayVatTu(); }
        public DataTable LayHangHoaNhapXuat() { return dal.LayHangHoaNhapXuat(); }
        public DataTable LayTonKho() { return dal.LayTonKho(); }
        public int LaySoLuongCapSac() { return dal.LaySoLuongCapSac(); }
        public int LayTongDienThoaiTonKho() { return dal.LayTongDienThoaiTonKho(); }
        public DataTable LayPhieuNhap() { return dal.LayPhieuNhap(); }
        public DataTable LayPhieuXuat() { return dal.LayPhieuXuat(); }
        public DataTable LayChiTietPhieuNhap(int maPN) { return dal.LayChiTietPhieuNhap(maPN); }
        public DataTable LayChiTietPhieuXuat(int maPX) { return dal.LayChiTietPhieuXuat(maPX); }

        public void ThemNhaCungCap(NhaCungCap item) { KiemTraNhaCungCap(item); dal.ThemNhaCungCap(item); }
        public void SuaNhaCungCap(NhaCungCap item)
        {
            if (item == null) throw new Exception("Thông tin nhà cung cấp không hợp lệ.");
            if (item.MaNCC <= 0) throw new Exception("Vui lòng chọn nhà cung cấp cần sửa.");
            KiemTraNhaCungCap(item);
            dal.SuaNhaCungCap(item);
        }
        public void XoaNhaCungCap(int ma) { if (ma <= 0) throw new Exception("Vui lòng chọn nhà cung cấp."); dal.XoaNhaCungCap(ma); }

        private void KiemTraNhaCungCap(NhaCungCap item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.TenNCC)) throw new Exception("Tên nhà cung cấp không được để trống.");
            if (string.IsNullOrWhiteSpace(item.SDT) || !Regex.IsMatch(item.SDT.Trim(), @"^0[0-9]{9}$"))
                throw new Exception("Số điện thoại nhà cung cấp phải gồm 10 chữ số và bắt đầu bằng số 0.");
            item.SDT = item.SDT.Trim();
        }

        public void ThemVatTu(VatTu item) { KiemTraVatTu(item); dal.ThemVatTu(item); }
        public void SuaVatTu(VatTu item)
        {
            if (item == null) throw new Exception("Thông tin vật tư không hợp lệ.");
            if (item.MaVT <= 0) throw new Exception("Vui lòng chọn vật tư cần sửa.");
            KiemTraVatTu(item);
            dal.SuaVatTu(item);
        }
        public void XoaVatTu(int ma) { if (ma <= 0) throw new Exception("Vui lòng chọn vật tư."); dal.XoaVatTu(ma); }

        private void KiemTraVatTu(VatTu item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.TenVT)) throw new Exception("Tên vật tư không được để trống.");
            if (string.IsNullOrWhiteSpace(item.DonViTinh)) throw new Exception("Đơn vị tính không được để trống.");
            if (item.DonGiaNhap < 0 || item.TonToiThieu < 0 || item.SoLuongDau < 0) throw new Exception("Giá và số lượng không được nhỏ hơn 0.");
        }

        public int TaoPhieuNhap(int maNCC, string taiKhoan, string ghiChu, List<KhoDong> ds)
        {
            KiemTraDanhSach(ds);
            if (maNCC <= 0) throw new Exception("Vui lòng chọn nhà cung cấp.");
            if (string.IsNullOrWhiteSpace(taiKhoan)) throw new Exception("Vui lòng chọn người lập phiếu.");
            return dal.TaoPhieuNhap(maNCC, taiKhoan, ghiChu, ds);
        }

        public int TaoPhieuXuat(string taiKhoan, string nguoiNhan, string lyDo, string ghiChu, List<KhoDong> ds)
        {
            KiemTraDanhSach(ds);
            if (string.IsNullOrWhiteSpace(taiKhoan)) throw new Exception("Vui lòng chọn người lập phiếu.");
            if (string.IsNullOrWhiteSpace(lyDo)) throw new Exception("Lý do xuất kho không được để trống.");
            return dal.TaoPhieuXuat(taiKhoan, nguoiNhan, lyDo, ghiChu, ds);
        }

        private void KiemTraDanhSach(List<KhoDong> ds)
        {
            if (ds == null || ds.Count == 0) throw new Exception("Chưa có mặt hàng trong phiếu.");

            HashSet<string> maHangDaCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (KhoDong item in ds)
            {
                if (item == null)
                    throw new Exception("Chi tiết phiếu không được để trống.");

                bool laDienThoai = item.LoaiHang == "DT" && item.MaDienThoai > 0 && item.MaVT == 0;
                bool laVatTu = item.LoaiHang == "VT" && item.MaVT > 0 && item.MaDienThoai == 0;
                if ((!laDienThoai && !laVatTu) || item.SoLuong <= 0 || item.DonGia < 0)
                    throw new Exception("Chi tiết phiếu có mặt hàng, số lượng hoặc đơn giá không hợp lệ.");

                string khoa = item.KhoaHang;
                if (!maHangDaCo.Add(khoa))
                    throw new Exception("Một mặt hàng đang xuất hiện nhiều lần trong phiếu. Vui lòng gộp số lượng vào một dòng.");
            }
        }
    }
}
