namespace SD13_QLCTCN.Models
{
    public class MucTieuTaiChinh
    {
        public int MucTieuID { get; set; }
        public int NguoiDungID { get; set; }
        public string TenMucTieu { get; set; }
        public decimal SoTienMucTieu { get; set; }
        public decimal SoTienDaDat { get; set; }
        public DateTime? HanHoanThanh { get; set; }
        public byte TrangThai { get; set; }
    }
}
