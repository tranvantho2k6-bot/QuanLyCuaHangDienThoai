using System;
using System.Collections.Generic;
using QuanLyDienThoai.DAL;
using QuanLyDienThoai.DTO;

namespace QuanLyDienThoai.BLL
{
    public class DienThoaiBLL
    {
        private readonly DienThoaiDAL dal = new DienThoaiDAL();
        public List<DienThoai> LayTatCa(string tuKhoa) { return dal.LayTatCa(tuKhoa); }

        public void Them(DienThoai item)
        {
            KiemTra(item, true);
            dal.Them(item);
        }

        public void Sua(DienThoai item)
        {
            if (item == null) throw new Exception("Thông tin điện thoại không hợp lệ.");
            if (item.MaDienThoai <= 0) throw new Exception("Vui lòng chọn điện thoại cần sửa.");
            KiemTra(item, false);
            dal.Sua(item);
        }
        public void Xoa(int ma)
        {
            if (ma <= 0) throw new Exception("Vui lòng chọn điện thoại cần xóa.");
            dal.Xoa(ma);
        }

        private void KiemTra(DienThoai item, bool kiemTraSoLuong)
        {
            if (item == null) throw new Exception("Thông tin điện thoại không hợp lệ.");
            if (string.IsNullOrWhiteSpace(item.TenDienThoai)) throw new Exception("Tên điện thoại không được để trống.");
            if (string.IsNullOrWhiteSpace(item.Hang)) throw new Exception("Hãng điện thoại không được để trống.");
            if (string.IsNullOrWhiteSpace(item.MauSac)) throw new Exception("Vui lòng chọn màu sắc điện thoại.");
            if (string.IsNullOrWhiteSpace(item.RAM)) throw new Exception("Vui lòng chọn dung lượng RAM.");
            if (string.IsNullOrWhiteSpace(item.BoNhoTrong)) throw new Exception("Vui lòng chọn bộ nhớ trong.");
            if (item.GiaNhap < 0) throw new Exception("Giá nhập không được nhỏ hơn 0.");
            if (item.GiaBan <= 0) throw new Exception("Giá bán phải lớn hơn 0.");
            if ((kiemTraSoLuong && item.SoLuong < 0) || item.TonToiThieu < 0 || item.BaoHanhThang < 0)
                throw new Exception("Số lượng ban đầu, tồn tối thiểu và bảo hành không được nhỏ hơn 0.");
        }
    }
}
