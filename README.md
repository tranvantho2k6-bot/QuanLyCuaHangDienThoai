# QuanLyCuaHangDienThoai
XÂY DỰNG PHẦN MỀM QUẢN LÝ CỬA HÀNG ĐIỆN THOẠI
PHẦN 1. THÔNG TIN SINH VIÊN – ĐỀ TÀI ĐỒ ÁN
Sinh viên thực hiện
Họ và tên	Mã sinh viên
Trần Văn Thọ	24810310451
Trần Tuấn Kiệt	24810310435


Đề tài
Xây dựng phần mềm quản lý cửa hàng điện thoại
Giới thiệu tổng quan
Đề tài xây dựng ứng dụng quản lý cửa hàng điện thoại bằng C# Windows Forms, sử dụng SQL Server để lưu trữ dữ liệu. Chương trình hỗ trợ quản lý điện thoại theo từng cấu hình, khách hàng, bán hàng, lịch sử mua hàng và các hoạt động nhập – xuất – tồn kho.

Sơ đồ Luồng xử lý

<img width="750" height="373" alt="image" src="https://github.com/user-attachments/assets/054082f9-eae7-456d-964c-bf79f0a8bd20" />

Các phần chính của chương trình:
1. Giao diện: gồm 10 tab chức năng: Điện thoại, Khách hàng, Bán hàng, Lịch sử mua hàng, Nhà cung cấp, Vật tư, Nhập kho, Xuất kho, Kho hàng và Tài khoản.
2. Cấu trúc chương trình: chia thành 4 project theo mô hình DTO, DAL, BLL và GUI.
3. Cơ sở dữ liệu: sử dụng Microsoft SQL Server, có các bảng quản lý điện thoại, khách hàng, hóa đơn, nhà cung cấp, vật tư, phiếu nhập, phiếu xuất và chi tiết phiếu.
PHẦN 2. HƯỚNG DẪN CHẠY VÀ ẢNH GIAO DIỆN
1. Công nghệ sử dụng
- Ngôn ngữ lập trình: C#.
- Giao diện: Windows Forms.
- Nền tảng: .NET Framework
- Cơ sở dữ liệu: Microsoft SQL Server / SQL Server Express.
- Kết nối dữ liệu: ADO.NET (System.Data.SqlClient).
- IDE: Visual Studio 2019 hoặc Visual Studio 2022.
2. Cấu trúc thư mục
QuanLyCuaHangDienThoai/
│
├── QuanLyCuaHangDienThoai.sln
├── README.md
│
├── Database/
│   ├── QuanLyCuaHangDienThoai.sql
│   ├── ERD_QuanLyCuaHangDienThoai.dot
│   ├── ERD_QuanLyCuaHangDienThoai.png
│   └── ERD_QuanLyCuaHangDienThoai.svg
│
├── AnhSanPham/
│   └── Các ảnh điện thoại mẫu
│
├── Screenshots/
│   └── Ảnh xem trước các màn hình
│
└── src/
    ├── QuanLyDienThoai.DTO/
    ├── QuanLyDienThoai.DAL/
    ├── QuanLyDienThoai.BLL/
    └── QuanLyDienThoai.GUI/
3. Chức năng chính
Quản lý điện thoại
- Thêm, sửa, xóa và tìm kiếm điện thoại.
- Lưu từng phiên bản theo tên máy, màu sắc, RAM và bộ nhớ trong.
- Chọn ảnh sản phẩm và lưu đường dẫn ảnh.
- Theo dõi giá nhập, giá bán, số lượng tồn, tồn tối thiểu và bảo hành.
Quản lý khách hàng
- Thêm, sửa, xóa và tìm kiếm khách hàng.
- Kiểm tra số điện thoại trùng trước khi thêm hoặc sửa.
Bán hàng và lịch sử mua hàng
- Chọn khách hàng và điện thoại cần bán.
- Danh sách bán hàng mặc định hiển thị các phiên bản còn hàng.
- Có thể lọc theo màu sắc, RAM và bộ nhớ trong; các bộ lọc có thể kết hợp với nhau.
- Thêm sản phẩm vào giỏ hàng, tính tổng tiền và lập hóa đơn.
- Sau khi lập hóa đơn, tồn kho của đúng phiên bản điện thoại được cập nhật.
- Xem lịch sử mua hàng và nhấn đúp vào hóa đơn để xem chi tiết sản phẩm.
Quản lý kho
- Quản lý nhà cung cấp và vật tư/phụ kiện.
- Lập phiếu nhập điện thoại hoặc phụ kiện theo nhà cung cấp.
- Lập phiếu xuất kho và kiểm tra số lượng tồn trước khi lưu.
- Tab Kho hàng hiển thị điện thoại và phụ kiện trong cùng danh sách.
- Theo dõi tồn đầu, tổng nhập, tổng xuất, tồn hiện tại, tồn tối thiểu và tình trạng hàng.
- Xem lịch sử nhập hàng từ nhà cung cấp và chi tiết phiếu nhập.
Quy tắc cáp sạc tặng kèm
- Theo dõi số lượng cáp sạc USB-C so với tổng số điện thoại còn trong kho.
- Khi không đủ cáp, chương trình hiển thị cảnh báo.
- Khi bán điện thoại mà không đủ cáp tặng kèm, chương trình hỏi người bán có tiếp tục lập hóa đơn hay không.
- Khi đủ cáp, chương trình xuất cáp tặng kèm theo số lượng điện thoại bán ra.
- Không cho xuất cáp thủ công nếu việc xuất làm số cáp còn lại thấp hơn số điện thoại còn trong kho.
4. Hình ảnh giao diện
Màn hình quản lý điện thoại
Màn hình cho phép nhập thông tin điện thoại, chọn màu sắc, RAM, bộ nhớ trong, giá nhập, giá bán, số lượng tồn, tồn tối thiểu, bảo hành và ảnh sản phẩm. Danh sách bên dưới hiển thị các phiên bản điện thoại hiện có.
Màn hình quản lý khách hàng
<img width="1600" height="980" alt="01-quan-ly-dien-thoai" src="https://github.com/user-attachments/assets/5873f904-7311-47bd-92ba-e08beb88b216" />
Màn hình dùng để thêm, sửa, xóa và tìm kiếm thông tin khách hàng.
<img width="1600" height="980" alt="02-quan-ly-khach-hang" src="https://github.com/user-attachments/assets/cb4db6d6-23a9-4444-b4ec-c1a52db5afa6" />
Màn hình bán hàng
<img width="1600" height="980" alt="03-ban-hang" src="https://github.com/user-attachments/assets/de0e6150-2bbb-425b-94e6-f22501f50d03" />
Người bán chọn khách hàng, có thể lọc điện thoại theo màu sắc, RAM hoặc bộ nhớ trong. Danh sách sản phẩm chỉ lấy các phiên bản đang còn hàng. Các sản phẩm đã chọn được đưa vào giỏ hàng trước khi tạo hóa đơn.
Màn hình kho hàng
<img width="1600" height="980" alt="04-kho-hang" src="https://github.com/user-attachments/assets/6076dc25-5c9f-4e4e-a41d-11a3a867cb86" />
Màn hình hiển thị chung điện thoại và phụ kiện. Có thể lọc theo loại hàng và theo dõi số lượng tồn, tồn tối thiểu, tổng nhập, tổng xuất và tình trạng hàng. Phần thông tin phía trên hiển thị số lượng điện thoại, phụ kiện và cảnh báo cáp sạc.
Màn hình lịch sử mua hàng
<img width="1600" height="980" alt="05-lich-su-mua-hang" src="https://github.com/user-attachments/assets/ac1fc8b2-e12f-47de-9cc9-68606f552505" />

Màn hình hiển thị mã hóa đơn, ngày mua, khách hàng, số điện thoại và tổng tiền. Nhấn đúp vào hóa đơn để xem các điện thoại đã mua.
Màn hình nhập kho
<img width="1600" height="980" alt="06-nhap-kho" src="https://github.com/user-attachments/assets/b815e2fa-b083-4c45-8358-95fb40cfdca1" />

5. Hướng dẫn cài đặt và chạy chương trình
Yêu cầu
1. Windows 10 hoặc Windows 11.
2. SQL Server Express hoặc SQL Server.
3. SQL Server Management Studio (SSMS).
4. Visual Studio 2019/2022 với workload .NET desktop development.
5. .NET Framework 4.8 Developer Pack/Targeting Pack.
Tạo cơ sở dữ liệu
1. Mở SQL Server Management Studio và kết nối đến SQL Server instance.
2. Mở file Database/QuanLyCuaHangDienThoai.sql.
3. Nhấn F5 hoặc chọn Execute.
4. Kiểm tra database QuanLyCuaHangDienThoai đã được tạo.
Lưu ý: Script SQL cài đặt sẽ xóa database QuanLyCuaHangDienThoai hiện có rồi tạo lại từ đầu. Tất cả dữ liệu đang có trong database này sẽ bị mất. Hãy sao lưu trước khi chạy nếu cần giữ dữ liệu.

Cấu hình kết nối

Mở file src/QuanLyDienThoai.GUI/App.config. Chuỗi kết nối mặc định:
<add name="QuanLyDienThoai"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyCuaHangDienThoai;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />

Chạy chương trình
1. Giải nén source code.
2. Mở QuanLyCuaHangDienThoai.sln bằng Visual Studio.
3. Trong Solution Explorer, nhấn chuột phải QuanLyDienThoai.GUI.
4. Chọn Set as Startup Project.
5. Chọn Build → Build Solution.
6. Khi build thành công, nhấn F5 để chạy.
6. Dữ liệu mẫu
Ngoài ra, database có dữ liệu mẫu điện thoại, nhà cung cấp, nhân viên kho, phụ kiện, phiếu nhập, phiếu xuất và hóa đơn để kiểm tra các màn hình.
Tài khoản quản lý kho mẫu:
Tên đăng nhập	Họ tên	Vai trò
tho.kho	Trần Văn Thọ	Quản lý kho
Các mã điện thoại, khách hàng, hóa đơn, nhà cung cấp, vật tư, phiếu nhập và phiếu xuất bắt đầu từ 1000000; khi hiển thị, mã được định dạng đủ 8 chữ số, ví dụ 01000000, 01000001.
7. Mô hình cơ sở dữ liệu
Sơ đồ mô hình quan hệ cơ sở dữ liệu (ERD) mô tả các bảng, khóa chính, khóa ngoại và quan hệ giữa các bảng.

8. Cấu trúc các project
Project	Chức năng
QuanLyDienThoai.DTO	Khai báo các lớp dữ liệu điện thoại, khách hàng, hóa đơn, nhà cung cấp, vật tư và các dòng phiếu kho.
QuanLyDienThoai.DAL	Kết nối SQL Server, truy vấn và cập nhật dữ liệu.
QuanLyDienThoai.BLL	Kiểm tra dữ liệu và xử lý nghiệp vụ trước khi gọi DAL.
QuanLyDienThoai.GUI	Xây dựng các màn hình và xử lý thao tác của người dùng.


PHẦN 3. TỔNG KẾT
Đề tài đã xây dựng ứng dụng quản lý cửa hàng điện thoại với các chức năng quản lý điện thoại, khách hàng, bán hàng, lịch sử mua hàng và quản lý kho. Chương trình sử dụng mô hình DTO, DAL, BLL và GUI để phân chia phần dữ liệu, truy vấn, xử lý nghiệp vụ và giao diện.

Trong quá trình thực hiện, nhóm vận dụng kiến thức C#, Windows Forms và SQL Server để xây dựng chương trình, thiết kế cơ sở dữ liệu và xử lý các nghiệp vụ nhập, xuất, bán hàng và theo dõi tồn kho.

Sinh viên thực hiện:
- Trần Văn Thọ – 24810310451
- Trần Tuấn Kiệt – 24810310435

# Phân công công việc
Đề tài: **Xây dựng phần mềm quản lý cửa hàng điện thoại**
| Thành viên | Mã sinh viên | Phần phụ trách chính |
| Trần Văn Thọ | 24810310451 | DTO và GUI |
| Trần Tuấn Kiệt | 24810310435 | BLL và DAL |
## Trần Văn Thọ – DTO và GUI
- Xây dựng các lớp dữ liệu DTO dùng để truyền thông tin giữa các tầng.
- Xây dựng giao diện Windows Forms và xử lý thao tác người dùng.
- Tích hợp các màn hình quản lý điện thoại, khách hàng, bán hàng và kho với các tầng nghiệp vụ.
## Trần Tuấn Kiệt – BLL và DAL
- Xây dựng lớp BLL để kiểm tra dữ liệu và xử lý quy tắc nghiệp vụ.
- Xây dựng lớp DAL để kết nối SQL Server và thực hiện truy vấn dữ liệu.
- Xử lý giao dịch bán hàng, nhập kho, xuất kho và cập nhật tồn kho bằng transaction khi cần.
## Công việc chung
- Thống nhất thiết kế cơ sở dữ liệu, khóa chính, khóa ngoại và sơ đồ ERD.
- Tích hợp bốn project DTO, DAL, BLL, GUI.
- Kiểm tra chương trình, sửa lỗi và hoàn thiện README trước khi nộp.


