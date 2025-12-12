using System.ComponentModel.DataAnnotations;

namespace SD13_QLCTCN.Models
{
    public class ViTien
    {
        public int ViTienID { get; set; }
        public int NguoiDungID { get; set; }


        [Required]
        [StringLength(100)]
        public string TenVi { get; set; }


        public decimal SoDu { get; set; }
        public byte LoaiVi { get; set; }
        public string MaTienID { get; set; }
        public byte VaiTro { get; set; }
    }
}
