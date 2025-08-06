using QuanLySinhVien; // Đừng quên using namespace chứa lớp Student
using System;
using System.Collections.Generic;

class Program
{
    // Khai báo danh sách sinh viên ở cấp độ lớp (class level)
    // Dùng 'static' để danh sách này có thể được truy cập bởi các phương thức 'static' khác
    // mà không cần tạo đối tượng của lớp Program.
    // Danh sách này sẽ tồn tại trong suốt thời gian chương trình chạy.
    static List<Student> danhSachSinhVien = new List<Student>();

    // Main là phương thức chính, "người quản lý" của chúng ta.
    static void Main(string[] args)
    {
        // Vòng lặp vô tận để hiển thị menu liên tục.
        while (true)
        {
            Console.WriteLine("\n--- CHUONG TRINH QUAN LY SINH VIEN ---");
            Console.WriteLine("1. Them sinh vien moi");
            Console.WriteLine("2. Hien thi danh sach sinh vien");
            Console.WriteLine("3. Tim sinh vien theo ten");
            Console.WriteLine("4. Xoa sinh vien theo ma");
            Console.WriteLine("5. Tinh diem trung binh cua tat ca sinh vien");
            Console.WriteLine("0. Thoat chuong trinh");
            Console.Write("Moi ban chon chuc nang: ");

            // Đọc lựa chọn của người dùng và chuyển sang kiểu số nguyên
            // int.TryParse là cách an toàn để chuyển đổi, tránh lỗi nếu người dùng nhập chữ
            int luaChon;
            if (int.TryParse(Console.ReadLine(), out luaChon))
            {
                // Sử dụng switch-case để gọi phương thức tương ứng
                switch (luaChon)
                {
                    case 1:
                        ThemSinhVien(); // Gọi phương thức chuyên xử lý việc thêm
                        break;
                    case 2:
                        HienThiDanhSach(); // Gọi phương thức chuyên xử lý việc hiển thị
                        break;
                    case 3:
                        TimSinhVien();
                        break;
                    case 4:
                        XoaSinhVien();
                        break;
                    case 5:
                        TinhDiemTrungBinh();
                        break;
                    case 0:
                        // Thoát khỏi phương thức Main(), kết thúc chương trình.
                        Console.WriteLine("Da thoat chuong trinh.");
                        return;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Du lieu nhap vao khong phai la so. Vui long nhap lai.");
            }
        }
    }

    // Dưới đây là các "chuyên viên" (phương thức).
    // Hiện tại chúng chỉ là các khung sườn, chúng ta sẽ viết code cho chúng ở các phần sau.

    static void ThemSinhVien()
    {
        Console.WriteLine("\n--- 1. Them sinh vien moi ---");
        Student sv = new Student();

        // --- Bắt đầu khối xác thực ID ---
        Console.WriteLine("Nhap Ma sinh vien:");
        while (true) // Vòng lặp vô tận để xác thực ID
        {
            // Cố gắng chuyển đổi input sang số
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                // Nếu là số, kiểm tra xem ID đã tồn tại chưa
                // .Any() là một phương thức của LINQ, trả về true nếu có bất kỳ phần tử nào thỏa mãn điều kiện
                if (danhSachSinhVien.Any(x => x.Id == id))
                {
                    Console.WriteLine($"Loi: Ma sinh vien '{id}' da ton tai. Vui long nhap ma khac.");
                    Console.Write("Nhap lai Ma sinh vien: ");
                }
                else
                {
                    // Nếu ID hợp lệ và không trùng, gán và thoát khỏi vòng lặp
                    sv.Id = id;
                    break;
                }
            }
            else
            {
                Console.WriteLine("Loi: Ma sinh vien phai la mot so. Vui long nhap lai.");
                Console.Write("Nhap lai Ma sinh vien: ");
            }
        }
        // --- Kết thúc khối xác thực ID ---

        Console.Write("Nhap Ho va ten: ");
        sv.Name = Console.ReadLine()!;

        // --- Bắt đầu khối xác thực Giới tính ---
        Console.Write("Nhap Gioi tinh (Nam/Nu): ");
        while (true)
        {
            string genderInput = Console.ReadLine() ?? ""; // Lấy input, nếu là null thì gán chuỗi rỗng
                                                           // .Equals với StringComparison.OrdinalIgnoreCase để so sánh không phân biệt hoa thường
            if (genderInput.Equals("Nam", StringComparison.OrdinalIgnoreCase) ||
                genderInput.Equals("Nu", StringComparison.OrdinalIgnoreCase))
            {
                // Nếu hợp lệ, chuẩn hóa lại dữ liệu và thoát vòng lặp
                sv.Gender = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(genderInput.ToLower());
                break;
            }
            else
            {
                Console.WriteLine("Loi: Gioi tinh chi duoc phep la 'Nam' hoac 'Nu'.");
                Console.Write("Vui long nhap lai Gioi tinh (Nam/Nu): ");
            }
        }
        // --- Kết thúc khối xác thực Giới tính ---

        // Các phần còn lại giữ nguyên
        DateTime dob;
        Console.Write("Nhap Ngay sinh (dinh dang dd/MM/yyyy): ");
        while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dob))
        {
            Console.WriteLine("Dinh dang ngay sinh khong hop le. Vui long nhap lai theo dinh dang dd/MM/yyyy!");
            Console.Write("Nhap Ngay sinh (dinh dang dd/MM/yyyy): ");
        }
        sv.DateOfBirth = dob;

        double score;
        Console.Write("Nhap Diem trung binh: ");
        while (!double.TryParse(Console.ReadLine(), out score))
        {
            Console.WriteLine("Diem phai la mot so. Vui long nhap lai!");
            Console.Write("Nhap Diem trung binh: ");
        }
        sv.AverageScore = score;

        danhSachSinhVien.Add(sv);
        Console.WriteLine("=> Them sinh vien thanh cong!");
    }

    static void HienThiDanhSach()
    {
        Console.WriteLine("\n--- 2. Hien thi danh sach sinh vien ---");

        // Kiểm tra xem danh sách có rỗng không
        if (danhSachSinhVien.Count == 0)
        {
            Console.WriteLine("Chua co sinh vien nao trong danh sach.");
            return; // Thoát khỏi phương thức nếu danh sách rỗng
        }

        // In tiêu đề cho các cột, sử dụng kỹ thuật định dạng cột
        Console.WriteLine($"{"Ma SV",-10} | {"Ho Ten",-25} | {"Gioi Tinh",-10} | {"Ngay Sinh",-15} | {"Diem TB",-10}");
        Console.WriteLine(new string('-', 80)); // In một dòng kẻ ngang

        // Dùng foreach để duyệt qua từng sinh viên trong danh sách
        foreach (Student sv in danhSachSinhVien)
        {
            // In thông tin của từng sinh viên theo đúng định dạng cột
            // DateOfBirth.ToString("dd/MM/yyyy") để ngày sinh hiển thị theo định dạng quen thuộc
            Console.WriteLine($"{sv.Id,-10} | {sv.Name,-25} | {sv.Gender,-10} | {sv.DateOfBirth.ToString("dd/MM/yyyy"),-15} | {sv.AverageScore,-10}");
        }
    }

    static void TimSinhVien()
    {
        Console.WriteLine("\n--- 3. Tim sinh vien theo ten ---");
        if (danhSachSinhVien.Count == 0)
        {
            Console.WriteLine("Danh sach rong, khong the tim kiem.");
            return;
        }

        Console.Write("Nhap ten sinh vien can tim: ");
        string keyword = Console.ReadLine()!;

        // Tạo một danh sách tạm thời để lưu kết quả tìm được
        List<Student> ketQuaTimKiem = new List<Student>();

        // Duyệt qua toàn bộ danh sách sinh viên
        foreach (Student sv in danhSachSinhVien)
        {
            // sv.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
            // - IndexOf: Tìm vị trí của chuỗi 'keyword' bên trong chuỗi 'sv.Name'
            // - StringComparison.OrdinalIgnoreCase: Tùy chọn để tìm kiếm không phân biệt hoa/thường
            // - Nếu tìm thấy, kết quả >= 0. Nếu không tìm thấy, kết quả là -1.
            if (sv.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ketQuaTimKiem.Add(sv); // Thêm sinh viên tìm thấy vào danh sách kết quả
            }
        }

        // Sau khi duyệt xong, kiểm tra danh sách kết quả
        if (ketQuaTimKiem.Count == 0)
        {
            Console.WriteLine($"Khong tim thay sinh vien nao co ten chua '{keyword}'.");
        }
        else
        {
            Console.WriteLine($"\n--- KET QUA TIM KIEM CHO '{keyword}' ---");
            // Hiển thị kết quả tương tự như hàm HienThiDanhSach
            Console.WriteLine($"{"Ma SV",-10} | {"Ho Ten",-25} | {"Gioi Tinh",-10} | {"Ngay Sinh",-15} | {"Diem TB",-10}");
            Console.WriteLine(new string('-', 80));
            foreach (Student sv in ketQuaTimKiem)
            {
                Console.WriteLine($"{sv.Id,-10} | {sv.Name,-25} | {sv.Gender,-10} | {sv.DateOfBirth.ToString("dd/MM/yyyy"),-15} | {sv.AverageScore,-10}");
            }
        }
    }

    static void XoaSinhVien()
    {
        Console.WriteLine("\n--- 4. Xoa sinh vien theo ma ---");
        if (danhSachSinhVien.Count == 0)
        {
            Console.WriteLine("Danh sach rong, khong the xoa.");
            return;
        }

        Console.Write("Nhap Ma sinh vien can xoa: ");
        if (!int.TryParse(Console.ReadLine(), out int idCanXoa))
        {
            Console.WriteLine("Ma sinh vien phai la mot so.");
            return;
        }

        // Bước 1: Tìm sinh viên cần xóa
        Student? sinhVienCanXoa = null; // Dùng kiểu Student? để cho phép nó có thể là null
        foreach (Student sv in danhSachSinhVien)
        {
            if (sv.Id == idCanXoa)
            {
                sinhVienCanXoa = sv; // Tìm thấy, lưu vào biến tạm và thoát khỏi vòng lặp
                break;
            }
        }

        // Bước 2: Tiến hành xóa sau khi đã tìm xong
        if (sinhVienCanXoa != null)
        {
            danhSachSinhVien.Remove(sinhVienCanXoa); // Phương thức Remove để xóa một đối tượng khỏi List
            Console.WriteLine($"=> Da xoa sinh vien co ma {idCanXoa}.");
        }
        else
        {
            Console.WriteLine($"Khong tim thay sinh vien nao co ma la {idCanXoa}.");
        }
    }

    // Mẹo nhỏ: Có một cách viết ngắn gọn hơn để tìm sinh viên bằng LINQ
    // Student? sinhVienCanXoa = danhSachSinhVien.FirstOrDefault(sv => sv.Id == idCanXoa);

    static void TinhDiemTrungBinh()
    {
        Console.WriteLine("\n--- 5. Tinh diem trung binh cua tat ca sinh vien ---");

        // Bước 1: Kiểm tra điều kiện danh sách rỗng
        if (danhSachSinhVien.Count == 0)
        {
            Console.WriteLine("Chua co sinh vien nao trong danh sach.");
            return; // Thoát khỏi phương thức
        }

        // Bước 2: Khởi tạo biến để lưu tổng điểm, ban đầu bằng 0
        double tongDiem = 0;

        // Bước 3: Dùng vòng lặp để duyệt qua từng sinh viên
        foreach (Student sv in danhSachSinhVien)
        {
            // Bước 4: Cộng điểm của sinh viên hiện tại vào biến tổng
            tongDiem += sv.AverageScore; // toán tử += tương đương tongDiem = tongDiem + sv.AverageScore
        }

        // Bước 5: Tính điểm trung bình chung
        double diemTBChung = tongDiem / danhSachSinhVien.Count;

        // Bước 6: In kết quả ra màn hình
        // :F2 là một chuỗi định dạng để làm tròn số thập phân đến 2 chữ số
        Console.WriteLine($"=> Diem trung binh chung cua ca lop la: {diemTBChung:F2}");
    }
}