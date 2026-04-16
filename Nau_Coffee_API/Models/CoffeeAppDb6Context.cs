using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Nau_Coffee_API.Models;

public partial class CoffeeAppDb6Context : DbContext
{
    public CoffeeAppDb6Context()
    {
    }

    public CoffeeAppDb6Context(DbContextOptions<CoffeeAppDb6Context> options)
        : base(options)
    {
    }

    public virtual DbSet<BanTin> BanTins { get; set; }

    public virtual DbSet<ChiNhanh> ChiNhanhs { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<ChiTietDonHangTopping> ChiTietDonHangToppings { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<GiamGium> GiamGia { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<GioHangTopping> GioHangToppings { get; set; }

    public virtual DbSet<LuongDuong> LuongDuongs { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<SanPhamChiTiet> SanPhamChiTiets { get; set; }

    public virtual DbSet<Size> Sizes { get; set; }

    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    public virtual DbSet<Topping> Toppings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-EQ0I61SI;Initial Catalog=CoffeeAppDb6;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BanTin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BanTin__3214EC07175329DB");

            entity.ToTable("BanTin");

            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TieuDe).HasMaxLength(255);
        });

        modelBuilder.Entity<ChiNhanh>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiNhanh__3214EC0767582768");

            entity.ToTable("ChiNhanh");

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.TenChiNhanh).HasMaxLength(100);
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietD__3214EC0766ED527D");

            entity.ToTable("ChiTietDonHang");

            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.DonHangId)
                .HasConstraintName("FK__ChiTietDo__DonHa__656C112C");

            entity.HasOne(d => d.SanPhamChiTiet).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.SanPhamChiTietId)
                .HasConstraintName("FK__ChiTietDo__SanPh__66603565");
        });

        modelBuilder.Entity<ChiTietDonHangTopping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietD__3214EC07A847D9AD");

            entity.ToTable("ChiTietDonHangTopping");

            entity.HasOne(d => d.ChiTietDonHang).WithMany(p => p.ChiTietDonHangToppings)
                .HasForeignKey(d => d.ChiTietDonHangId)
                .HasConstraintName("FK__ChiTietDo__ChiTi__693CA210");

            entity.HasOne(d => d.Topping).WithMany(p => p.ChiTietDonHangToppings)
                .HasForeignKey(d => d.ToppingId)
                .HasConstraintName("FK__ChiTietDo__Toppi__6A30C649");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DanhMuc__3214EC077C4E5D43");

            entity.ToTable("DanhMuc");

            entity.Property(e => e.TenDanhMuc).HasMaxLength(100);
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DonHang__3214EC07CCD22CCB");

            entity.ToTable("DonHang");

            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(255);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhuongThucThanhToan).HasMaxLength(100);
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__DonHang__NguoiDu__619B8048");
        });

        modelBuilder.Entity<GiamGium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GiamGium__3214EC07DB89235D");

            entity.ToTable("GiamGium");

            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
            entity.Property(e => e.TenGiamGia).HasMaxLength(100);

            entity.HasOne(d => d.SanPham).WithMany(p => p.GiamGia)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__GiamGium__SanPha__7B5B524B");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GioHang__3214EC078122F007");

            entity.ToTable("GioHang");

            entity.HasOne(d => d.LuongDuong).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.LuongDuongId)
                .HasConstraintName("FK__GioHang__LuongDu__70DDC3D8");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__GioHang__NguoiDu__6D0D32F4");

            entity.HasOne(d => d.SanPhamChiTiet).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.SanPhamChiTietId)
                .HasConstraintName("FK__GioHang__SanPham__6E01572D");

            entity.HasOne(d => d.SanPham).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__GioHang__SanPham__6EF57B66");

            entity.HasOne(d => d.Size).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.SizeId)
                .HasConstraintName("FK__GioHang__SizeId__6FE99F9F");
        });

        modelBuilder.Entity<GioHangTopping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GioHangT__3214EC076E35A8B4");

            entity.ToTable("GioHangTopping");

            entity.HasOne(d => d.GioHang).WithMany(p => p.GioHangToppings)
                .HasForeignKey(d => d.GioHangId)
                .HasConstraintName("FK__GioHangTo__GioHa__73BA3083");

            entity.HasOne(d => d.Topping).WithMany(p => p.GioHangToppings)
                .HasForeignKey(d => d.ToppingId)
                .HasConstraintName("FK__GioHangTo__Toppi__74AE54BC");
        });

        modelBuilder.Entity<LuongDuong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LuongDuo__3214EC07E7EE327C");

            entity.ToTable("LuongDuong");

            entity.Property(e => e.TenLuongDuong).HasMaxLength(50);
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NguoiDun__3214EC07E891CDC2");

            entity.ToTable("NguoiDung");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MatKhau).HasMaxLength(100);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai).HasMaxLength(20);
            entity.Property(e => e.VaiTro).HasMaxLength(50);
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPham__3214EC07CF7E68CA");

            entity.ToTable("SanPham");

            entity.Property(e => e.TenSanPham).HasMaxLength(100);

            entity.HasOne(d => d.DanhMuc).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.DanhMucId)
                .HasConstraintName("FK__SanPham__DanhMuc__5070F446");
        });

        modelBuilder.Entity<SanPhamChiTiet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPhamC__3214EC079AC6135F");

            entity.ToTable("SanPhamChiTiet");

            entity.Property(e => e.Gia).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.LuongDuong).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.LuongDuongId)
                .HasConstraintName("FK__SanPhamCh__Luong__5BE2A6F2");

            entity.HasOne(d => d.SanPham).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__SanPhamCh__SanPh__59063A47");

            entity.HasOne(d => d.Size).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.SizeId)
                .HasConstraintName("FK__SanPhamCh__SizeI__59FA5E80");

            entity.HasOne(d => d.Topping).WithMany(p => p.SanPhamChiTiets)
                .HasForeignKey(d => d.ToppingId)
                .HasConstraintName("FK__SanPhamCh__Toppi__5AEE82B9");
        });

        modelBuilder.Entity<Size>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Size__3214EC07A3C4A79D");

            entity.ToTable("Size");

            entity.Property(e => e.TenSize).HasMaxLength(50);
        });

        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ThongBao__3214EC07243E4A39");

            entity.ToTable("ThongBao");

            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.ThongBaos)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__ThongBao__NguoiD__778AC167");
        });

        modelBuilder.Entity<Topping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Topping__3214EC0712A9F978");

            entity.ToTable("Topping");

            entity.Property(e => e.Gia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenTopping).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
