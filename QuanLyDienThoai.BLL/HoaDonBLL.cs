using System;
using System.Collections.Generic;
using System.Data;
using QuanLyDienThoai.DAL;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.BLL
{
    public class HoaDonBLL
    {
        private readonly HoaDonDAL dal = new HoaDonDAL();
        public int LaySoLuongCapSac() { return dal.LaySoLuongCapSac(); }

        public int TaoHoaDon(int maKhachHang, string tenDangNhap, List<ChiTietHoaDon> chiTiet, out bool daTangCap)
        {
            if (maKhachHang <= 0) throw new Exception("Vui lòng chọn khách hàng.");
            if (string.IsNullOrWhiteSpace(tenDangNhap)) throw new Exception("Vui lòng chọn nhân viên bán hàng.");
            if (chiTiet == null || chiTiet.Count == 0) throw new Exception("Giỏ hàng đang trống.");

            HashSet<int> maDienThoaiDaCo = new HashSet<int>();
            foreach (ChiTietHoaDon item in chiTiet)
            {
                if (item == null)
                    throw new Exception("Chi tiết giỏ hàng không được để trống.");
                if (item.MaDienThoai <= 0 || item.SoLuong <= 0)
                    throw new Exception("Dữ liệu sản phẩm trong giỏ hàng không hợp lệ.");
                if (!maDienThoaiDaCo.Add(item.MaDienThoai))
                    throw new Exception("Một phiên bản điện thoại đang có nhiều dòng trong giỏ hàng. Vui lòng gộp số lượng vào một dòng.");
            }

            return dal.TaoHoaDon(maKhachHang, tenDangNhap.Trim(), chiTiet, out daTangCap);
        }
        public List<HoaDon> LayTatCa() { return dal.LayTatCa(); }
        public DataTable LayChiTiet(int maHoaDon) { return dal.LayChiTiet(maHoaDon); }
    }
}
