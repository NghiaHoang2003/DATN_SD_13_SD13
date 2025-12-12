namespace SD13_QLCTCN.Models
{
    public class ThuNhapDinhKy
    {
        public int ThuNhapID { get; set; }
        public int NguoiDungID { get; set; }
        public int ViTienID { get; set; }
        public int DanhMucID { get; set; }
        public decimal SoTien { get; set; }
        public byte ChuKy { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public byte TrangThai { get; set; }
    }
}
