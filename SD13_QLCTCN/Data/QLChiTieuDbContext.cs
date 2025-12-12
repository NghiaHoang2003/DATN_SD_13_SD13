using SD13_QLCTCN.Models;

using Microsoft.EntityFrameworkCore;
namespace SD13_QLCTCN.Data
{
    public class QLChiTieuDbContext: DbContext
    {
        public QLChiTieuDbContext(DbContextOptions<QLChiTieuDbContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {
            optionsBuilder.UseSqlServer(@"Data Source=LAPTOP-B9NKF2E2\SQLEXPRESS;Initial Catalog=QuanLyChiTieu_SD13_Database;Integrated Security=True");



        }
        public DbSet<NguoiDung> NguoiDung { get; set; }
        public DbSet<ViTien> ViTien { get; set; }
        public DbSet<DanhMuc> DanhMuc { get; set; }
        public DbSet<GiaoDich> GiaoDich { get; set; }
        public DbSet<TienTe> TienTe { get; set; }
        public DbSet<NganSach> NganSach { get; set; }
        public DbSet<MucTieuTaiChinh> MucTieuTaiChinh { get; set; }
        public DbSet<ChiTieuDinhKy> ChiTieuDinhKy { get; set; }
        public DbSet<ThuNhapDinhKy> ThuNhapDinhKy { get; set; }
        public DbSet<ThongBao> ThongBao { get; set; }
        public DbSet<CaiDat> CaiDat { get; set; }
        public DbSet<LichSuDangNhap> LichSuDangNhap { get; set; }

       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<TienTe>().HasKey(t => t.MaTienID);
            modelBuilder.Entity<TienTe>().Property(t => t.MaTienID).HasColumnType("char(3)");


            modelBuilder.Entity<CaiDat>().HasKey(c => c.NguoiDungID);


            // Constraint sample: GiaoDich SoTien > 0
            modelBuilder.Entity<GiaoDich>()
            .HasCheckConstraint("CHK_GiaoDich_SoTien", "SoTien > 0");


            // Unique index on NguoiDung.Email
            modelBuilder.Entity<NguoiDung>()
            .HasIndex(u => u.Email).IsUnique();


            // Defaults can be configured here if desired (or use DB defaults)
        }
    }
}
