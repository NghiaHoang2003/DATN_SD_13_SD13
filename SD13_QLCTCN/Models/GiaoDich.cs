using System.ComponentModel.DataAnnotations;

namespace SD13_QLCTCN.Models
{
    public class GiaoDich
    {
        public int GiaoDichID { get; set; }
        public int NguoiDungID { get; set; }
        public int ViTienID { get; set; }
        public int DanhMucID { get; set; }


        [Required]
        public decimal SoTien { get; set; }


        public byte Loai { get; set; } // 0: Chi, 1:Thu (or adapted)
        public DateTime NgayGiaoDich { get; set; }
        public string GhiChu { get; set; }
        public string HinhAnhHoaDon { get; set; }
        public bool DinhKy { get; set; }
    }
}
