using System.ComponentModel.DataAnnotations;

namespace SD13_QLCTCN.Models
{
    public class TienTe
    {
        [Key]
        [StringLength(3)]
        public string MaTienID { get; set; }
        public string TenTienTe { get; set; }
        public string KyHieu { get; set; }
    }
}
