using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class DienMayDbContext : DbContext
    {
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<PhieuNhapKho> PhieuNhapKhos { get; set; }
        public DbSet<ThietBi> ThietBis { get; set; }
        public DbSet<PhieuBaoHanh> PhieuBaoHanhs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }

        // Cấu hình chuỗi kết nối tới SQL
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=DienMayDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Cấu hình khóa chính
            modelBuilder.Entity<NguoiDung>().HasKey(x => x.maND);
            modelBuilder.Entity<KhachHang>().HasKey(x => x.maKH);
            modelBuilder.Entity<TaiKhoan>().HasKey(x => x.maTaiKhoan);
            modelBuilder.Entity<HoaDon>().HasKey(x => x.maHD);
            modelBuilder.Entity<PhieuNhapKho>().HasKey(x => x.maPN);
            modelBuilder.Entity<ThietBi>().HasKey(x => x.maIMEI);
            modelBuilder.Entity<PhieuBaoHanh>().HasKey(x => x.maPBH);
            modelBuilder.Entity<SanPham>().HasKey(x => x.maSP);
            modelBuilder.Entity<NhaCungCap>().HasKey(x => x.maNCC);

            // Cấu hình tiền
            modelBuilder.Entity<HoaDon>().Property(h => h.tongTien).HasColumnType("decimal(18,0)");
            modelBuilder.Entity<PhieuNhapKho>().Property(p => p.tongTien).HasColumnType("decimal(18,0)");
            modelBuilder.Entity<SanPham>().Property(s => s.giaBan).HasColumnType("decimal(18,0)");
            modelBuilder.Entity<ThietBi>().Property(t => t.giaNhap).HasColumnType("decimal(18,0)");

            // Cấu hình khóa ngoại
            // Quan hệ 1-1 (NguoiDung - TaiKhoan)
            modelBuilder.Entity<NguoiDung>()
                .HasOne(nd => nd.taiKhoan)
                .WithOne(tk => tk.nguoiDung)
                .HasForeignKey<TaiKhoan>(tk => tk.maND);

            // Bảng Hóa Đơn (Khóa ngoại: maKH, maND)
            modelBuilder.Entity<HoaDon>()
                .HasOne(hd => hd.khachHang).WithMany(kh => kh.hoaDons).HasForeignKey(hd => hd.maKH);
            modelBuilder.Entity<HoaDon>()
                .HasOne(hd => hd.nguoiDung).WithMany().HasForeignKey(hd => hd.maND);

            // Bảng Phiếu Nhập Kho (Khóa ngoại: maNCC, maND)
            modelBuilder.Entity<PhieuNhapKho>()
                .HasOne(pn => pn.nhaCungCap).WithMany(ncc => ncc.phieuNhapKhos).HasForeignKey(pn => pn.maNCC);
            modelBuilder.Entity<PhieuNhapKho>()
                .HasOne(pn => pn.nguoiDung).WithMany().HasForeignKey(pn => pn.maND);
            modelBuilder.Entity<PhieuNhapKho>()
                .HasOne(pn => pn.sanPham).WithMany().HasForeignKey(pn => pn.maSP);

            // Bảng Thiết Bị (Khóa ngoại: maSP, maHD, maPN)
            modelBuilder.Entity<ThietBi>()
                .HasOne(tb => tb.sanPham).WithMany(sp => sp.thietBis).HasForeignKey(tb => tb.maSP);
            modelBuilder.Entity<ThietBi>()
                .HasOne(tb => tb.hoaDon).WithMany(hd => hd.thietBis).HasForeignKey(tb => tb.maHD);
            modelBuilder.Entity<ThietBi>()
                .HasOne(tb => tb.phieuNhapKho).WithMany(pn => pn.thietBis).HasForeignKey(tb => tb.maPN);

            // Bảng Phiếu Bảo Hành (Khóa ngoại: maIMEI, maND)
            modelBuilder.Entity<PhieuBaoHanh>()
                .HasOne(pbh => pbh.thietBi).WithMany(tb => tb.phieuBaoHanhs).HasForeignKey(pbh => pbh.maIMEI);
            modelBuilder.Entity<PhieuBaoHanh>()
                .HasOne(pbh => pbh.nguoiDung).WithMany().HasForeignKey(pbh => pbh.maND);

            modelBuilder.Entity<SanPham>()
                .HasOne(sp => sp.nhaCungCap)
                .WithMany()
                .HasForeignKey(sp => sp.maNCC);
        }
    }
}
