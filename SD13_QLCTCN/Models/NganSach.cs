namespace SD13_QLCTCN.Models
{
    public class NganSach
    {
        public int NganSachID { get; set; }
        public int NguoiDungID { get; set; }
        public int DanhMucID { get; set; }
        public decimal SoTienToiDa { get; set; }
        public byte Thang { get; set; }
        public int Nam { get; set; }
        public DateTime NgayTao { get; set; }
        public byte TrangThai { get; set; }
    }
}
