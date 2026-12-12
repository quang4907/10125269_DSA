using System;
using System.Text;

class NguoiDung
{
    public string Ten;
    public string SoDienThoai;

    public NguoiDung(string ten, string sdt)
    {
        Ten = ten;
        SoDienThoai = sdt;
    }
}

class Program
{
    static NguoiDung[] danhBa = new NguoiDung[100];
    static int n = 0;

    static void NhapDanhSach()
    {
        Console.Write("Nhập số lượng người dùng cần thêm: ");
        int soLuong = int.Parse(Console.ReadLine());

        for (int i = 0; i < soLuong; i++)
        {
            Console.WriteLine($"\nNgười dùng thứ {n + 1}:");
            Console.Write("Tên: ");
            string ten = Console.ReadLine();
            Console.Write("Số điện thoại: ");
            string sdt = Console.ReadLine();

            danhBa[n] = new NguoiDung(ten, sdt);
            n++;
        }
    }

    static void HienThiDanhSach()
    {
        if (n == 0)
        {
            Console.WriteLine("Danh bạ trống!");
            return;
        }

        Console.WriteLine("\n--- DANH SÁCH DANH BẠ ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{i + 1}. {danhBa[i].Ten} - {danhBa[i].SoDienThoai}");
        }
    }

    // Tìm kiếm tuần tự: duyệt lần lượt từ đầu đến cuối mảng, không cần sắp xếp trước
    static int TimKiemTuanTu(string tuKhoa)
    {
        for (int i = 0; i < n; i++)
        {
            if (danhBa[i].Ten.Equals(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                danhBa[i].SoDienThoai == tuKhoa)
            {
                return i;
            }
        }
        return -1;
    }

    // Sắp xếp chọn (Selection Sort) theo tên tăng dần để đủ điều kiện chạy tìm kiếm nhị phân
    static void SapXepTheoTen()
    {
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (string.Compare(danhBa[j].Ten, danhBa[minIndex].Ten, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                NguoiDung temp = danhBa[i];
                danhBa[i] = danhBa[minIndex];
                danhBa[minIndex] = temp;
            }
        }
    }

    // Tìm kiếm nhị phân: liên tục chia đôi khoảng tìm kiếm trên mảng ĐÃ SẮP XẾP
    static int TimKiemNhiPhanTheoTen(string tenCanTim)
    {
        int left = 0;
        int right = n - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            int soSanh = string.Compare(danhBa[mid].Ten, tenCanTim, StringComparison.OrdinalIgnoreCase);

            if (soSanh == 0)
                return mid;
            else if (soSanh < 0)
                left = mid + 1;  // Tên ở giữa đứng trước tên cần tìm -> dời sang nửa phải
            else
                right = mid - 1; // Tên ở giữa đứng sau tên cần tìm -> dời sang nửa trái
        }

        return -1;
    }

    static void ThemNguoiDung()
    {
        if (n >= danhBa.Length)
        {
            Console.WriteLine("Danh bạ đã đầy!");
            return;
        }

        Console.Write("Nhập tên người dùng mới: ");
        string ten = Console.ReadLine();
        Console.Write("Nhập số điện thoại: ");
        string sdt = Console.ReadLine();

        danhBa[n] = new NguoiDung(ten, sdt);
        n++;
        Console.WriteLine("Đã thêm thành công!");
    }

    static void XoaNguoiDung()
    {
        Console.Write("Nhập tên hoặc số điện thoại cần xóa: ");
        string tuKhoa = Console.ReadLine();

        int viTri = TimKiemTuanTu(tuKhoa);
        if (viTri == -1)
        {
            Console.WriteLine("Không tìm thấy người dùng cần xóa!");
            return;
        }

        // Dịch toàn bộ phần tử phía sau lên 1 bậc để lấp khoảng trống vừa xóa
        for (int i = viTri; i < n - 1; i++)
        {
            danhBa[i] = danhBa[i + 1];
        }
        danhBa[n - 1] = null;
        n--;
        Console.WriteLine("Đã xóa thành công!");
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        while (true)
        {
            Console.WriteLine("\n========= QUẢN LÝ DANH BẠ =========");
            Console.WriteLine("1. Nhập danh sách người dùng");
            Console.WriteLine("2. Hiển thị danh bạ");
            Console.WriteLine("3. Tìm kiếm tuần tự (theo tên hoặc SĐT)");
            Console.WriteLine("4. Sắp xếp danh bạ theo tên");
            Console.WriteLine("5. Tìm kiếm nhị phân theo tên");
            Console.WriteLine("6. Thêm một người dùng");
            Console.WriteLine("7. Xóa một người dùng");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");

            string chon = Console.ReadLine();
            switch (chon)
            {
                case "1":
                    NhapDanhSach();
                    break;
                case "2":
                    HienThiDanhSach();
                    break;
                case "3":
                    Console.Write("Nhập tên hoặc SĐT cần tìm: ");
                    string kw = Console.ReadLine();
                    int idx1 = TimKiemTuanTu(kw);
                    if (idx1 != -1)
                        Console.WriteLine($"Tìm thấy tại vị trí {idx1 + 1}: {danhBa[idx1].Ten} - {danhBa[idx1].SoDienThoai}");
                    else
                        Console.WriteLine("Không tìm thấy!");
                    break;
                case "4":
                    SapXepTheoTen();
                    Console.WriteLine("Đã sắp xếp danh bạ theo tên!");
                    HienThiDanhSach();
                    break;
                case "5":
                    SapXepTheoTen(); 
                    Console.Write("Nhập tên cần tìm: ");
                    string tenTim = Console.ReadLine();
                    int idx2 = TimKiemNhiPhanTheoTen(tenTim);
                    if (idx2 != -1)
                        Console.WriteLine($"Tìm thấy tại vị trí {idx2 + 1}: {danhBa[idx2].Ten} - {danhBa[idx2].SoDienThoai}");
                    else
                        Console.WriteLine("Không tìm thấy!");
                    break;
                case "6":
                    ThemNguoiDung();
                    break;
                case "7":
                    XoaNguoiDung();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }
        }
    }
}