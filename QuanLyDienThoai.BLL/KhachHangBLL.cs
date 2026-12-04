using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using QuanLyDienThoai.DAL;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.BLL
{
    public class KhachHangBLL
    {
        private readonly KhachHangDAL dal = new KhachHangDAL();
        public List<KhachHang> LayTatCa(string tuKhoa) { return dal.LayTatCa(tuKhoa); }

        public void Them(KhachHang item)
        {
            KiemTra(item);
            if (dal.SoDienThoaiDaTonTai(item.SoDienThoai, 0)) throw new Exception("Số điện thoại đã tồn tại. Vui lòng nhập số khác.");
            dal.Them(item);
        }
        public void Sua(KhachHang item)
        {
            if (item == null) throw new Exception("Thông tin khách hàng không hợp lệ.");
            if (item.MaKhachHang <= 0) throw new Exception("Vui lòng chọn khách hàng cần sửa.");
            KiemTra(item);
            if (dal.SoDienThoaiDaTonTai(item.SoDienThoai, item.MaKhachHang)) throw new Exception("Số điện thoại đã thuộc về một khách hàng khác.");
            dal.Sua(item);
        }
        public void Xoa(int ma)
        {
            if (ma <= 0) throw new Exception("Vui lòng chọn khách hàng cần xóa.");
            dal.Xoa(ma);
        }

        private void KiemTra(KhachHang item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.HoTen)) throw new Exception("Họ tên khách hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(item.SoDienThoai)) throw new Exception("Số điện thoại không được để trống.");
            item.SoDienThoai = item.SoDienThoai.Trim();
            if (!Regex.IsMatch(item.SoDienThoai, @"^0[0-9]{9}$")) throw new Exception("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");
        }
    }
}
