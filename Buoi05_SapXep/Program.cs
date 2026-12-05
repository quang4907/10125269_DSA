using System;
using System.Text;

namespace Buoi05_SapXep
{
    class SinhVien
    {
        public string MaSV = "";
        public string HoTen = "";
        public double Diem1, Diem2, Diem3;
        public double DiemTB;

        public void TinhDiemTB()
        {
            DiemTB = (Diem1 + Diem2 + Diem3) / 3.0;
        }
    }

    class Bai1
    {
        static void SapXepTheoDiemTB(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int maxIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[j].DiemTB > ds[maxIndex].DiemTB)
                    {
                        maxIndex = j;
                    }
                }

                if (maxIndex != i)
                {
                    SinhVien temp = ds[i];
                    ds[i] = ds[maxIndex];
                    ds[maxIndex] = temp;
                }
            }
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 1: Sắp xếp sinh viên theo ĐTB giảm dần (Selection Sort) ===");
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine()!);
            SinhVien[] ds = new SinhVien[n];

            for (int i = 0; i < n; i++)
            {
                ds[i] = new SinhVien();
                Console.WriteLine($"\nNhập thông tin sinh viên thứ {i + 1}:");
                Console.Write("Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine()!;
                Console.Write("Họ tên: ");
                ds[i].HoTen = Console.ReadLine()!;
                Console.Write("Điểm môn 1: ");
                ds[i].Diem1 = double.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 2: ");
                ds[i].Diem2 = double.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 3: ");
                ds[i].Diem3 = double.Parse(Console.ReadLine()!);

                ds[i].TinhDiemTB();
            }

            SapXepTheoDiemTB(ds);

            Console.WriteLine("\nDanh sách sinh viên sau khi sắp xếp điểm TB từ cao xuống thấp:");
            foreach (SinhVien sv in ds)
            {
                Console.WriteLine($"{sv.MaSV} - {sv.HoTen} - ĐTB: {sv.DiemTB:F2}");
            }
        }
    }

    class Bai2
    {
        static void SapXepTheoHoTen(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 1; i < n; i++)
            {
                SinhVien key = ds[i];
                int j = i - 1;

                while (j >= 0 && ds[j].HoTen.CompareTo(key.HoTen) > 0)
                {
                    ds[j + 1] = ds[j];
                    j--;
                }

                ds[j + 1] = key;
            }
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 2: Sắp xếp sinh viên theo họ tên (Insertion Sort) ===");
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine()!);
            SinhVien[] ds = new SinhVien[n];

            for (int i = 0; i < n; i++)
            {
                ds[i] = new SinhVien();
                Console.WriteLine($"\nNhập thông tin sinh viên thứ {i + 1}:");
                Console.Write("Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine()!;
                Console.Write("Họ tên: ");
                ds[i].HoTen = Console.ReadLine()!;
                Console.Write("Điểm môn 1: ");
                ds[i].Diem1 = double.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 2: ");
                ds[i].Diem2 = double.Parse(Console.ReadLine()!);
                Console.Write("Điểm môn 3: ");
                ds[i].Diem3 = double.Parse(Console.ReadLine()!);
            }

            SapXepTheoHoTen(ds);

            Console.WriteLine("\nDanh sách sinh viên sau khi sắp xếp theo họ tên:");
            foreach (SinhVien sv in ds)
            {
                Console.WriteLine($"{sv.MaSV} - {sv.HoTen} - Điểm: {sv.Diem1}, {sv.Diem2}, {sv.Diem3}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (!Console.IsInputRedirected)
            {
                Console.InputEncoding = Encoding.Unicode;
            }

            while (true)
            {
                Console.WriteLine("\n================ Buổi 05: Sắp xếp ================");
                Console.WriteLine("   1. Bài 1 : Sắp xếp sinh viên theo điểm TB giảm dần (Selection Sort)");
                Console.WriteLine("   2. Bài 2 : Sắp xếp sinh viên theo họ tên (Insertion Sort)");
                Console.WriteLine("   3. Chạy tất cả các bài");
                Console.WriteLine("   0. Thoát");
                Console.Write("Chọn số thứ tự bài muốn chạy: ");

                string? chon = Console.ReadLine();
                if (chon == null || chon.Trim() == "" || chon.Trim() == "3")
                {
                    Console.WriteLine();
                    Bai1.Run();
                    Console.WriteLine();
                    Bai2.Run();
                    if (chon == null || chon.Trim() == "") break;
                }
                else if (chon.Trim() == "1") { Console.WriteLine(); Bai1.Run(); }
                else if (chon.Trim() == "2") { Console.WriteLine(); Bai2.Run(); }
                else if (chon.Trim() == "0") return;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
    }
}
