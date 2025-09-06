using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tool
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- Phần 1: Khai báo các biến cần thiết ---
            string hoTen; // Biến để lưu trữ tên người dùng
            int namSinh;  // Biến để lưu trữ năm sinh
            int tuoi;     // Biến để lưu trữ tuổi sau khi tính toán

            // --- Phần 2: Lấy thông tin từ người dùng ---
            Console.OutputEncoding = Encoding.UTF8; // Hỗ trợ hiển thị tiếng Việt có dấu

            Console.WriteLine("CHƯƠNG TRÌNH TÍNH TUỔI CƠ BẢN");
            Console.WriteLine("-----------------------------");

            // Hỏi tên và đọc dữ liệu người dùng nhập vào
            Console.Write("Vui lòng nhập tên của bạn: ");
            hoTen = Console.ReadLine();

            // Hỏi năm sinh và đọc dữ liệu người dùng nhập vào
            Console.Write("Vui lòng nhập năm sinh của bạn: ");
            // Chuyển đổi chuỗi người dùng nhập (string) thành một số nguyên (int)
            namSinh = Convert.ToInt32(Console.ReadLine());

            // --- Phần 3: Xử lý và tính toán ---
            // Lấy năm hiện tại từ hệ thống
            int namHienTai = DateTime.Now.Year;

            // Tính tuổi
            tuoi = namHienTai - namSinh;

            // --- Phần 4: Hiển thị kết quả ra màn hình ---
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Chào bạn {hoTen}!"); // Sử dụng $"" để chèn biến vào chuỗi
            Console.WriteLine($"Năm nay bạn {tuoi} tuổi.");
            Console.WriteLine("-----------------------------");

            // Dòng lệnh này giúp màn hình console không bị tắt ngay lập tức
            // để chúng ta có thể xem kết quả.
            Console.WriteLine("Nhấn phím bất kỳ để kết thúc.");
            Console.ReadKey();
        }
    }
}