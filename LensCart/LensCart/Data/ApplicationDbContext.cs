using LensCart.Models;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using Microsoft.EntityFrameworkCore;
using System.Collections;
namespace LensCart.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<ThuongHieu> ThuongHieus { get; set; }
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<YeuThich> YeuThiches { get; set; }
        public DbSet<ThanhToan> ThanhToans { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình quan hệ 1-N
            modelBuilder.Entity<SanPham>()
            .HasOne(p => p.DanhMuc)
            .WithMany(c => c.SanPhams)
            .HasForeignKey(p => p.maDanhMuc);

            modelBuilder.Entity<SanPham>()
           .HasOne(p => p.ThuongHieu)
           .WithMany(c => c.SanPhams)
           .HasForeignKey(p => p.maThuongHieu);

            modelBuilder.Entity<NguoiDung>()
           .HasOne(p => p.VaiTro)
           .WithMany(c => c.NguoiDungs)
           .HasForeignKey(p => p.maVaiTro);

            modelBuilder.Entity<DanhGia>()
           .HasOne(p => p.NguoiDung)
           .WithMany(c => c.DanhGias)
           .HasForeignKey(p => p.maNguoiDung);

            modelBuilder.Entity<DanhGia>()
         .HasOne(p => p.SanPham)
         .WithMany(c => c.DanhGias)
         .HasForeignKey(p => p.maSanPham);

            modelBuilder.Entity<YeuThich>()
           .HasOne(p => p.NguoiDung)
           .WithMany(c => c.YeuThiches)
           .HasForeignKey(p => p.maNguoiDung);

            modelBuilder.Entity<YeuThich>()
           .HasOne(p => p.SanPham)
           .WithMany(c => c.YeuThiches)
           .HasForeignKey(p => p.maSanPham);

            modelBuilder.Entity<ChiTietGioHang>()
         .HasOne(p => p.GioHang)
         .WithMany(c => c.ChiTietGioHangs)
         .HasForeignKey(p => p.maGioHang);

            modelBuilder.Entity<ChiTietGioHang>()
         .HasOne(p => p.SanPham)
         .WithMany(c => c.ChiTietGioHangs)
         .HasForeignKey(p => p.maSanPham);

            modelBuilder.Entity<ChiTietDonHang>()
      .HasOne(p => p.SanPham)
      .WithMany(c => c.ChiTietDonHangs)
      .HasForeignKey(p => p.maSanPham);

            modelBuilder.Entity<ChiTietDonHang>()
     .HasOne(p => p.DonHang)
     .WithMany(c => c.ChiTietDonHangs)
     .HasForeignKey(p => p.maDonHang);
            // Cấu hình quan hệ 1 - 1 
            modelBuilder.Entity<NguoiDung>()
                .HasOne(nd => nd.GioHang)              // NguoiDung có một GioHang
                .WithOne(gh => gh.NguoiDung)           // GioHang có một NguoiDung
                .HasForeignKey<GioHang>(gh => gh.maNguoiDung); // FK nằm ở GioHang

            modelBuilder.Entity<DonHang>()
    .HasOne(nd => nd.ThanhToan)              // NguoiDung có một GioHang
    .WithOne(gh => gh.DonHang)           // GioHang có một NguoiDung
    .HasForeignKey<ThanhToan>(gh => gh.maDonHang); // FK nằm ở GioHang

            modelBuilder.Entity<DonHang>()
          .HasOne(p => p.NguoiDung)
          .WithMany(c => c.DonHangs)
          .HasForeignKey(p => p.maNguoiDung);


            // Định dạng decimal(18,2) cho các thuộc tính tiền tệ
            modelBuilder.Entity<SanPham>().Property(s => s.gia).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ChiTietDonHang>().Property(c => c.donGia).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ChiTietDonHang>().Property(c => c.thanhTien).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ChiTietGioHang>().Property(c => c.donGia).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ChiTietGioHang>().Property(c => c.thanhTien).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<DonHang>().Property(d => d.tongTien).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ThanhToan>().Property(t => t.soTien).HasColumnType("decimal(18,2)");


        }
    }
}
