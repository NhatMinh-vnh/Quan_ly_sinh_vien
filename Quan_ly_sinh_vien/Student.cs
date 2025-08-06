using System; // Dòng này cần thiết để sử dụng kiểu DateTime

// Định nghĩa một không gian tên cho dự án của chúng ta.
// Visual Studio tự động tạo ra nó dựa trên tên project.
namespace QuanLySinhVien
{
    // Đây là nơi chúng ta định nghĩa "bản thiết kế" cho Sinh viên.
    // 'public' nghĩa là lớp này có thể được truy cập từ bất kỳ đâu trong dự án.
    public class Student
    {
        // Thuộc tính 'Id' kiểu số nguyên (int).
        // { get; set; } là một cú pháp viết tắt của C# để tạo một thuộc tính.
        // 'get' cho phép đọc giá trị.
        // 'set' cho phép gán giá trị mới.
        public int Id { get; set; }

        // Thuộc tính 'Name' kiểu chuỗi ký tự (string).
        public string Name { get; set; }

        // Thuộc tính 'Gender' kiểu chuỗi ký tự (string).
        public string Gender { get; set; }

        // Thuộc tính 'DateOfBirth' kiểu ngày-tháng-năm (DateTime).
        public DateTime DateOfBirth { get; set; }

        // Thuộc tính 'AverageScore' kiểu số thực (double).
        public double AverageScore { get; set; }
    }
}
