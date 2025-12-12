using System.ComponentModel.DataAnnotations;

namespace SD13_QLCTCN.Models
{
    public class NguoiDung
    {
        internal string ResetCode;

        [Key]
        public int NguoiDungID { get; set; }

        // Họ tên người dùng
        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100)]
        public string HoTen { get; set; }

        // Email đăng nhập (Unique)
        [Required(ErrorMessage = "Email không được để trống")]
        [StringLength(255)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        // Mật khẩu (đã được hash SHA256)
        [Required]
        public string MatKhau { get; set; }

        // Link ảnh đại diện
        public string? AnhDaiDien { get; set; }

        // Thông tin cá nhân
        public DateTime? NgaySinh { get; set; }

        // 0 = Nữ, 1 = Nam, 2 = Khác
        public byte? GioiTinh { get; set; }

        // Ngày tạo tài khoản
        public DateTime NgayTao { get; set; }

        // 0 = Khoá, 1 = Hoạt động
        public byte TrangThai { get; set; }

        // 0 = User, 1 = Admin
        public byte VaiTro { get; set; }
    }
}
