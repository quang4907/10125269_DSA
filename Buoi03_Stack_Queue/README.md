# Buổi 03 – Stack & Queue

Họ tên: Giang Anh Quang · MSV: 10125269

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6

## Cách chạy
~~~
dotnet run --project Buoi03_Stack_Queue
~~~

## Kết quả chạy
~~~
=== Bài 1: Kiểm tra biểu thức dấu ngoặc (Stack) ===
Biểu thức: {[a + b] * (c - d)} -> Hợp lệ
Biểu thức: ((a + b) * [c - d} -> Không hợp lệ
Biểu thức: [(a + b) * c]) -> Không hợp lệ

=== Bài 2: Điều hướng trang web (Stack) ===
Mở trang: google.com
Truy cập: youtube.com
Truy cập: github.com
Nhấn Back -> youtube.com
Nhấn Forward -> github.com

=== Bài 3: Mô phỏng Call Stack (Stack) ===
Gọi hàm: Main()
Gọi hàm: TinhTong(5, 10)
Gọi hàm: KiemTraSo(5)

Bắt đầu trả về từ các hàm:
Thoát khỏi: KiemTraSo(5)
Thoát khỏi: TinhTong(5, 10)
Thoát khỏi: Main()

=== Bài 4: Hàng đợi in ấn Spooler (Queue) ===
Có 3 tài liệu đang chờ in:

Đang in: BaoCao.pdf
Đang in: DeCuong.docx
Đang in: BangDiem.xlsx

Đã in xong toàn bộ tài liệu.

=== Bài 5: Truyền gói tin mạng (Queue) ===
Đã truyền thành công: [Gói 1: Xin chào]
Đã truyền thành công: [Gói 2: Dữ liệu ảnh]
Đã truyền thành công: [Gói 3: Xác nhận]

=== Bài 6: Hàng đợi giao dịch ngân hàng (Queue) ===
Hiện có 3 khách đang chờ.

Mời khách hàng: Số 1 - Nguyễn Văn An (Mở tài khoản)
Số khách còn lại: 2

Mời khách hàng: Số 2 - Trần Thị Bình (Nộp tiền)
Số khách còn lại: 1

Mời khách hàng: Số 3 - Lê Hoàng Nam (Làm lại thẻ)
Số khách còn lại: 0

Đã phục vụ hết khách hàng.
~~~
