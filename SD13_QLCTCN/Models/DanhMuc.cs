using System.ComponentModel.DataAnnotations;

namespace SD13_QLCTCN.Models
{
    public class DanhMuc
    {
        public int DanhMucID { get; set; }
        public int NguoiDungID { get; set; }


        [Required]
        [StringLength(100)]
        public string TenDanhMuc { get; set; }


        public byte Loai { get; set; }
        public string BieuTuong { get; set; }
        public string MoTa { get; set; }
        public string MauSac { get; set; }
    }
}
