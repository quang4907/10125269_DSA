using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi03_Stack_Queue
{
    class Bai1
    {
        private Stack<char> brackets = new Stack<char>();

        private bool IsMatchingPair(char open, char close)
        {
            return (open == '(' && close == ')') ||
                   (open == '[' && close == ']') ||
                   (open == '{' && close == '}');
        }

        public bool IsValidExpression(string expression)
        {
            brackets.Clear();

            foreach (char ch in expression)
            {
                if (ch == '(' || ch == '[' || ch == '{')
                {
                    brackets.Push(ch);
                }
                else if (ch == ')' || ch == ']' || ch == '}')
                {
                    if (brackets.Count == 0)
                    {
                        return false;
                    }

                    char top = brackets.Pop();
                    if (!IsMatchingPair(top, ch))
                    {
                        return false;
                    }
                }
            }

            return brackets.Count == 0;
        }

        public static void Run()
        {
            Console.WriteLine("--- Bài 1: Kiểm tra biểu thức dấu ngoặc (Stack) ---");
            Bai1 checker = new Bai1();

            string[] expressions =
            {
                "{[a + b] * (c - d)}",
                "((a + b) * [c - d}",
                "[(a + b) * c])"
            };

            foreach (string exp in expressions)
            {
                bool isValid = checker.IsValidExpression(exp);
                Console.WriteLine($"Biểu thức: {exp} -> {(isValid ? "Hợp lệ" : "Không hợp lệ")}");
            }
        }
    }

    class Bai2
    {
        public static void Run()
        {
            Console.WriteLine("--- Bài 2: Điều hướng trang web (Stack) ---");
            Stack<string> back = new Stack<string>();
            Stack<string> forward = new Stack<string>();
            string trangHienTai = "google.com";

            Console.WriteLine("Mở trang: " + trangHienTai);

            back.Push(trangHienTai);
            trangHienTai = "youtube.com";
            forward.Clear();
            Console.WriteLine("Truy cập: " + trangHienTai);

            back.Push(trangHienTai);
            trangHienTai = "github.com";
            forward.Clear();
            Console.WriteLine("Truy cập: " + trangHienTai);

            if (back.Count > 0)
            {
                forward.Push(trangHienTai);
                trangHienTai = back.Pop();
                Console.WriteLine("Nhấn Back -> " + trangHienTai);
            }

            if (forward.Count > 0)
            {
                back.Push(trangHienTai);
                trangHienTai = forward.Pop();
                Console.WriteLine("Nhấn Forward -> " + trangHienTai);
            }
        }
    }

    class Bai3
    {
        public static void Run()
        {
            Console.WriteLine("--- Bài 3: Mô phỏng Call Stack (Stack) ---");
            Stack<string> callStack = new Stack<string>();

            callStack.Push("Main()");
            Console.WriteLine("Gọi hàm: " + callStack.Peek());

            callStack.Push("TinhTong(5, 10)");
            Console.WriteLine("Gọi hàm: " + callStack.Peek());

            callStack.Push("KiemTraSo(5)");
            Console.WriteLine("Gọi hàm: " + callStack.Peek());

            Console.WriteLine("\nBắt đầu trả về từ các hàm:");
            while (callStack.Count > 0)
            {
                string hamKetThuc = callStack.Pop();
                Console.WriteLine("Thoát khỏi: " + hamKetThuc);
            }
        }
    }

    class Bai4
    {
        public static void Run()
        {
            Console.WriteLine("--- Bài 4: Hàng đợi in ấn Spooler (Queue) ---");
            Queue<string> hangDoiIn = new Queue<string>();

            hangDoiIn.Enqueue("BaoCao.pdf");
            hangDoiIn.Enqueue("DeCuong.docx");
            hangDoiIn.Enqueue("BangDiem.xlsx");

            Console.WriteLine($"Có {hangDoiIn.Count} tài liệu đang chờ in:\n");

            while (hangDoiIn.Count > 0)
            {
                string taiLieu = hangDoiIn.Dequeue();
                Console.WriteLine("Đang in: " + taiLieu);
            }

            Console.WriteLine("\nĐã in xong toàn bộ tài liệu.");
        }
    }

    class Bai5
    {
        public static void Run()
        {
            Console.WriteLine("--- Bài 5: Truyền gói tin mạng (Queue) ---");
            Queue<string> duongTruyen = new Queue<string>();
            Random rnd = new Random();

            duongTruyen.Enqueue("Gói 1: Xin chào");
            duongTruyen.Enqueue("Gói 2: Dữ liệu ảnh");
            duongTruyen.Enqueue("Gói 3: Xác nhận");

            while (duongTruyen.Count > 0)
            {
                string goiTin = duongTruyen.Dequeue();
                bool biLoi = rnd.Next(1, 5) == 1;

                if (biLoi)
                {
                    Console.WriteLine($"Lỗi mạng khi gửi [{goiTin}] -> Đưa lại vào hàng đợi.");
                    duongTruyen.Enqueue(goiTin);
                }
                else
                {
                    Console.WriteLine($"Đã truyền thành công: [{goiTin}]");
                }
            }
        }
    }

    class Bai6
    {
        public static void Run()
        {
            Console.WriteLine("--- Bài 6: Hàng đợi giao dịch ngân hàng (Queue) ---");
            Queue<string> hangDoi = new Queue<string>();

            hangDoi.Enqueue("Số 1 - Nguyễn Văn An (Mở tài khoản)");
            hangDoi.Enqueue("Số 2 - Trần Thị Bình (Nộp tiền)");
            hangDoi.Enqueue("Số 3 - Lê Hoàng Nam (Làm lại thẻ)");

            Console.WriteLine($"Hiện có {hangDoi.Count} khách đang chờ.\n");

            while (hangDoi.Count > 0)
            {
                string khach = hangDoi.Dequeue();
                Console.WriteLine("Mời khách hàng: " + khach);
                Console.WriteLine($"Số khách còn lại: {hangDoi.Count}\n");
            }

            Console.WriteLine("Đã phục vụ hết khách hàng.");
        }
    }

    class Program
    {
        public static void ChayTatCa()
        {
            Bai1.Run();
            Console.WriteLine();
            Bai2.Run();
            Console.WriteLine();
            Bai3.Run();
            Console.WriteLine();
            Bai4.Run();
            Console.WriteLine();
            Bai5.Run();
            Console.WriteLine();
            Bai6.Run();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("\n================ Buổi 03: Stack & Queue ================");
                Console.WriteLine("   1. Bài 1 : Kiểm tra biểu thức dấu ngoặc (Stack)");
                Console.WriteLine("   2. Bài 2 : Điều hướng trang web Back/Forward (Stack)");
                Console.WriteLine("   3. Bài 3 : Mô phỏng Call Stack khi gọi hàm (Stack)");
                Console.WriteLine("   4. Bài 4 : Mô phỏng hàng đợi in ấn Spooler (Queue)");
                Console.WriteLine("   5. Bài 5 : Mô phỏng truyền gói tin mạng (Queue)");
                Console.WriteLine("   6. Bài 6 : Hàng đợi giao dịch ngân hàng (Queue)");
                Console.WriteLine("   7. Chạy tất cả các bài");
                Console.WriteLine("   0. Thoát");
                Console.Write("Chọn số thứ tự bài muốn chạy: ");

                string? chon = Console.ReadLine();
                if (chon == null || chon.Trim() == "" || chon.Trim() == "7")
                {
                    Console.WriteLine("\n--- Chạy tất cả các bài ---");
                    ChayTatCa();
                    if (chon == null || chon.Trim() == "") break;
                }
                else if (chon.Trim() == "1") { Console.WriteLine(); Bai1.Run(); }
                else if (chon.Trim() == "2") { Console.WriteLine(); Bai2.Run(); }
                else if (chon.Trim() == "3") { Console.WriteLine(); Bai3.Run(); }
                else if (chon.Trim() == "4") { Console.WriteLine(); Bai4.Run(); }
                else if (chon.Trim() == "5") { Console.WriteLine(); Bai5.Run(); }
                else if (chon.Trim() == "6") { Console.WriteLine(); Bai6.Run(); }
                else if (chon.Trim() == "0") return;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
    }
}
