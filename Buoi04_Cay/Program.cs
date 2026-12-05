using System;
using System.Text;

namespace Buoi04_Cay
{
    class Node
    {
        public int Data;
        public Node? Left, Right;
        public Node(int data) { Data = data; Left = Right = null; }

        public static Node TaoCayMau()
        {
            Node root = new Node(1);
            root.Left = new Node(2);
            root.Right = new Node(3);
            root.Left.Left = new Node(4);
            root.Left.Right = new Node(5);
            return root;
        }
    }

    class Bai1
    {
        static int DemSoNut(Node? root)
        {
            if (root == null) return 0;
            return 1 + DemSoNut(root.Left) + DemSoNut(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 1: Đếm số nút trên cây ===");
            Node root = Node.TaoCayMau();
            Console.WriteLine("Tổng số nút trên cây: " + DemSoNut(root));
        }
    }

    class Bai2
    {
        static int TinhTongGiaTri(Node? root)
        {
            if (root == null) return 0;
            return root.Data + TinhTongGiaTri(root.Left) + TinhTongGiaTri(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 2: Tính tổng giá trị các nút ===");
            Node root = Node.TaoCayMau();
            Console.WriteLine("Tổng giá trị các nút: " + TinhTongGiaTri(root));
        }
    }

    class Bai3
    {
        static void HienThiNut(Node? root)
        {
            if (root == null) return;
            Console.Write(root.Data + " ");
            HienThiNut(root.Left);
            HienThiNut(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 3: Hiển thị giá trị các nút trên cây ===");
            Node root = Node.TaoCayMau();
            Console.Write("Giá trị các nút trên cây: ");
            HienThiNut(root);
            Console.WriteLine();
        }
    }

    class Bai4
    {
        static void HienThiNutChan(Node? root)
        {
            if (root == null) return;
            if (root.Data % 2 == 0)
            {
                Console.Write(root.Data + " ");
            }
            HienThiNutChan(root.Left);
            HienThiNutChan(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 4: Hiển thị các nút có giá trị chẵn ===");
            Node root = Node.TaoCayMau();
            Console.Write("Các nút có giá trị chẵn: ");
            HienThiNutChan(root);
            Console.WriteLine();
        }
    }

    class Bai5
    {
        static int DemNutChan(Node? root)
        {
            if (root == null) return 0;
            int dem = 0;
            if (root.Data % 2 == 0)
            {
                dem = 1;
            }
            return dem + DemNutChan(root.Left) + DemNutChan(root.Right);
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 5: Đếm số lượng nút có giá trị chẵn ===");
            Node root = Node.TaoCayMau();
            Console.WriteLine("Số lượng nút có giá trị chẵn: " + DemNutChan(root));
        }
    }

    class Bai6
    {
        static int DemSoCon(Node? node)
        {
            if (node == null) return 0;
            int soCon = 0;
            if (node.Left != null) soCon++;
            if (node.Right != null) soCon++;
            return soCon;
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 6: Đếm số con của một nút ===");
            Node root = Node.TaoCayMau();
            Console.WriteLine("Số con của nút 1: " + DemSoCon(root));
            Console.WriteLine("Số con của nút 3: " + DemSoCon(root.Right));
        }
    }

    class Bai7
    {
        static void HienThiNut(Node? node)
        {
            if (node == null) return;
            Console.Write(node.Data + " ");
            HienThiNut(node.Left);
            HienThiNut(node.Right);
        }

        static void HienThiCayConTrai(Node? root)
        {
            if (root == null)
            {
                Console.WriteLine("Cây rỗng!");
                return;
            }
            if (root.Left == null)
            {
                Console.WriteLine("Không có cây con trái!");
                return;
            }
            HienThiNut(root.Left);
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 7: Hiển thị các nút trên cây con trái ===");
            Node root = Node.TaoCayMau();
            Console.Write("Các nút trên cây con trái: ");
            HienThiCayConTrai(root);
            Console.WriteLine();
        }
    }

    class Bai8
    {
        static void DuyetTruoc(Node? root)
        {
            if (root == null) return;
            Console.Write(root.Data + " ");
            DuyetTruoc(root.Left);
            DuyetTruoc(root.Right);
        }

        static void DuyetGiua(Node? root)
        {
            if (root == null) return;
            DuyetGiua(root.Left);
            Console.Write(root.Data + " ");
            DuyetGiua(root.Right);
        }

        static void DuyetSau(Node? root)
        {
            if (root == null) return;
            DuyetSau(root.Left);
            DuyetSau(root.Right);
            Console.Write(root.Data + " ");
        }

        public static void Run()
        {
            Console.WriteLine("=== Bài 8: Duyệt cây (Trước, Giữa, Sau) ===");
            Node root = Node.TaoCayMau();

            Console.Write("Duyệt trước: ");
            DuyetTruoc(root);
            Console.WriteLine();

            Console.Write("Duyệt giữa:  ");
            DuyetGiua(root);
            Console.WriteLine();

            Console.Write("Duyệt sau:   ");
            DuyetSau(root);
            Console.WriteLine();
        }
    }

    class Program
    {
        public static void ChayTatCa()
        {
            Bai1.Run();
            Bai2.Run();
            Bai3.Run();
            Bai4.Run();
            Bai5.Run();
            Bai6.Run();
            Bai7.Run();
            Bai8.Run();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("\n================ Buổi 04: Cây nhị phân ================");
                Console.WriteLine("   1. Bài 1 : Đếm số nút trên cây");
                Console.WriteLine("   2. Bài 2 : Tính tổng giá trị các nút");
                Console.WriteLine("   3. Bài 3 : Hiển thị giá trị các nút trên cây");
                Console.WriteLine("   4. Bài 4 : Hiển thị các nút có giá trị chẵn");
                Console.WriteLine("   5. Bài 5 : Đếm số lượng nút có giá trị chẵn");
                Console.WriteLine("   6. Bài 6 : Đếm số con của một nút");
                Console.WriteLine("   7. Bài 7 : Hiển thị các nút trên cây con trái");
                Console.WriteLine("   8. Bài 8 : Duyệt cây (Trước, Giữa, Sau)");
                Console.WriteLine("   9. Chạy tất cả các bài");
                Console.WriteLine("   0. Thoát");
                Console.Write("Chọn số thứ tự bài muốn chạy: ");

                string? chon = Console.ReadLine();
                if (chon == null || chon.Trim() == "" || chon.Trim() == "9")
                {
                    Console.WriteLine();
                    ChayTatCa();
                    if (chon == null || chon.Trim() == "") break;
                }
                else if (chon.Trim() == "1") { Console.WriteLine(); Bai1.Run(); }
                else if (chon.Trim() == "2") { Console.WriteLine(); Bai2.Run(); }
                else if (chon.Trim() == "3") { Console.WriteLine(); Bai3.Run(); }
                else if (chon.Trim() == "4") { Console.WriteLine(); Bai4.Run(); }
                else if (chon.Trim() == "5") { Console.WriteLine(); Bai5.Run(); }
                else if (chon.Trim() == "6") { Console.WriteLine(); Bai6.Run(); }
                else if (chon.Trim() == "7") { Console.WriteLine(); Bai7.Run(); }
                else if (chon.Trim() == "8") { Console.WriteLine(); Bai8.Run(); }
                else if (chon.Trim() == "0") return;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
    }
}
