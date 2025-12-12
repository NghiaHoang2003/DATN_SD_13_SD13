namespace SD13_QLCTCN.Models
{
    public class ThongBao
    {
        public int ThongBaoID { get; set; }
        public int NguoiDungID { get; set; }
        public string NoiDung { get; set; }
        public byte LoaiThongBao { get; set; }
        public DateTime NgayGui { get; set; }
        public bool DaDoc { get; set; }
    }
}
