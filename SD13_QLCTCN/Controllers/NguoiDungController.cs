using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD13_QLCTCN.Data;
using SD13_QLCTCN.Models;
using System.Security.Cryptography;
using System.Text;

namespace SD13_QLCTCN.Controllers
{
    public class NguoiDungController : Controller
    {
        private readonly QLChiTieuDbContext _context;
        public NguoiDungController(QLChiTieuDbContext context) { _context = context; }


        // ===== HASH PASSWORD =====
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        // ============================================================
        // =============== ĐĂNG KÝ ====================================
        // ============================================================

        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(NguoiDung model, string passwordConfirm)
        {
            if (model.MatKhau != passwordConfirm)
            {
                ModelState.AddModelError("", "Mật khẩu nhập lại không chính xác!");
                return View(model);
            }

            if (await _context.NguoiDung.AnyAsync(x => x.Email == model.Email))
            {
                ModelState.AddModelError("", "Email đã tồn tại!");
                return View(model);
            }

            model.MatKhau = HashPassword(model.MatKhau);
            model.NgayTao = DateTime.Now;
            model.TrangThai = 1;
            model.VaiTro = 0; // luôn là User khi đăng ký

            _context.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // ============================================================
        // ================== ĐĂNG NHẬP ===============================
        // ============================================================

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            string hash = HashPassword(password);

            var user = await _context.NguoiDung
                .FirstOrDefaultAsync(x => x.Email == email && x.MatKhau == hash && x.TrangThai == 1);

            if (user == null)
            {
                ModelState.AddModelError("", "Sai email hoặc mật khẩu, hoặc tài khoản đã bị khóa.");
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.NguoiDungID);
            HttpContext.Session.SetString("Role", user.VaiTro.ToString());

            return RedirectToAction("Profile");
        }

        // ============================================================
        // ====================== ĐĂNG XUẤT ============================
        // ============================================================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ============================================================
        // =================== HỒ SƠ NGƯỜI DÙNG =======================
        // ============================================================

        public async Task<IActionResult> Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var user = await _context.NguoiDung.FindAsync(userId);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(NguoiDung model)
        {
            var user = await _context.NguoiDung.FindAsync(model.NguoiDungID);

            if (user == null) return NotFound();

            user.HoTen = model.HoTen;
            user.Email = model.Email;
            user.NgaySinh = model.NgaySinh;
            user.GioiTinh = model.GioiTinh;

            await _context.SaveChangesAsync();

            return RedirectToAction("Profile");
        }

        // ============================================================
        // ===================== QUÊN MẬT KHẨU =========================
        // ============================================================

        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var user = await _context.NguoiDung.FirstOrDefaultAsync(x => x.Email == email);

            if (user == null)
            {
                ModelState.AddModelError("", "Email không tồn tại!");
                return View();
            }

            string otp = new Random().Next(100000, 999999).ToString();

            user.ResetCode = otp;

            await _context.SaveChangesAsync();

            ViewBag.OTP = otp; // tạm thời show ra để test

            return RedirectToAction("ResetPassword", new { email });
        }

        public IActionResult ResetPassword(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string email, string code, string newPassword)
        {
            var user = await _context.NguoiDung.FirstOrDefaultAsync(x => x.Email == email);

            if (user == null || user.ResetCode != code)
            {
                ModelState.AddModelError("", "Mã xác nhận không đúng!");
                return View();
            }

            user.MatKhau = HashPassword(newPassword);
            user.ResetCode = null;

            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }
     }
}
