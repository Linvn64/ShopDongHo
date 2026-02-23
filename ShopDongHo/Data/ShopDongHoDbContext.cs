using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ShopDongHo.Data;

public partial class ShopDongHoDbContext : DbContext
{
    public ShopDongHoDbContext()
    {
    }

    public ShopDongHoDbContext(DbContextOptions<ShopDongHoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }

    public virtual DbSet<DanhGia> DanhGia { get; set; }

    public virtual DbSet<DanhMucSanPham> DanhMucSanPhams { get; set; }

    public virtual DbSet<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<Faq> Faqs { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<Kho> Khos { get; set; }

    public virtual DbSet<LichSuDonHang> LichSuDonHangs { get; set; }

    public virtual DbSet<LichSuTuVanAi> LichSuTuVanAis { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => new { e.MaDonHang, e.MaSp }).HasName("PK__ChiTietD__30BF1FBC2F7CADB6");

            entity.ToTable("ChiTietDonHang");

            entity.Property(e => e.MaDonHang).HasColumnName("maDonHang");
            entity.Property(e => e.MaSp).HasColumnName("maSp");
            entity.Property(e => e.DonGiaTaiThoiDiem)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("donGiaTaiThoiDiem");
            entity.Property(e => e.SoLuong).HasColumnName("soLuong");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDo__maDon__571DF1D5");

            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDon__maSp__5812160E");
        });

        modelBuilder.Entity<ChiTietGioHang>(entity =>
        {
            entity.HasKey(e => new { e.MaGioHang, e.MaSp }).HasName("PK__ChiTietG__9BD4F5A624857C6B");

            entity.ToTable("ChiTietGioHang");

            entity.Property(e => e.MaGioHang).HasColumnName("maGioHang");
            entity.Property(e => e.MaSp).HasColumnName("maSp");
            entity.Property(e => e.SoLuong).HasColumnName("soLuong");

            entity.HasOne(d => d.MaGioHangNavigation).WithMany(p => p.ChiTietGioHangs)
                .HasForeignKey(d => d.MaGioHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietGi__maGio__4E88ABD4");

            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.ChiTietGioHangs)
                .HasForeignKey(d => d.MaSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietGio__maSp__4F7CD00D");
        });

        modelBuilder.Entity<DanhGia>(entity =>
        {
            entity.HasKey(e => e.MaDanhGia).HasName("PK__DanhGia__6B15DD9AA2F07E84");

            entity.Property(e => e.MaDanhGia).HasColumnName("maDanhGia");
            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.MaSp).HasColumnName("maSp");
            entity.Property(e => e.NgayDanhGia)
                .HasColumnType("datetime")
                .HasColumnName("ngayDanhGia");
            entity.Property(e => e.NoiDung)
                .HasMaxLength(500)
                .HasColumnName("noiDung");
            entity.Property(e => e.SoSao).HasColumnName("soSao");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DanhGia__maNguoi__60A75C0F");

            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.MaSp)
                .HasConstraintName("FK__DanhGia__maSp__619B8048");
        });

        modelBuilder.Entity<DanhMucSanPham>(entity =>
        {
            entity.HasKey(e => e.IdDanhMuc).HasName("PK__DanhMucS__927F187845A05676");

            entity.ToTable("DanhMucSanPham");

            entity.Property(e => e.IdDanhMuc).HasColumnName("idDanhMuc");
            entity.Property(e => e.MoTa)
                .HasMaxLength(255)
                .HasColumnName("moTa");
            entity.Property(e => e.TenDanhMuc)
                .HasMaxLength(100)
                .HasColumnName("tenDanhMuc");
        });

        modelBuilder.Entity<DiaChiGiaoHang>(entity =>
        {
            entity.HasKey(e => e.MaDiaChi).HasName("PK__DiaChiGi__0A7DF6206168ECC4");

            entity.ToTable("DiaChiGiaoHang");

            entity.Property(e => e.MaDiaChi).HasColumnName("maDiaChi");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(255)
                .HasColumnName("diaChi");
            entity.Property(e => e.GhiChu)
                .HasMaxLength(255)
                .HasColumnName("ghiChu");
            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.SdtNhanHang)
                .HasMaxLength(15)
                .HasColumnName("sdtNhanHang");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DiaChiGiaoHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DiaChiGia__maNgu__3F466844");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang).HasName("PK__DonHang__871D3819C6342F59");

            entity.ToTable("DonHang");

            entity.Property(e => e.MaDonHang).HasColumnName("maDonHang");
            entity.Property(e => e.MaDiaChi).HasColumnName("maDiaChi");
            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngayDat");
            entity.Property(e => e.TongTien)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tongTien");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasColumnName("trangThai");

            entity.HasOne(d => d.MaDiaChiNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaDiaChi)
                .HasConstraintName("FK__DonHang__maDiaCh__5441852A");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DonHang__maNguoi__534D60F1");
        });

        modelBuilder.Entity<Faq>(entity =>
        {
            entity.HasKey(e => e.IdFaq).HasName("PK__FAQ__39CD51D0536D2E16");

            entity.ToTable("FAQ");

            entity.Property(e => e.IdFaq).HasColumnName("idFAQ");
            entity.Property(e => e.CauHoi).HasColumnName("cauHoi");
            entity.Property(e => e.CauTraLoi).HasColumnName("cauTraLoi");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasColumnName("trangThai");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.MaGioHang).HasName("PK__GioHang__2C76D20380AECFAC");

            entity.ToTable("GioHang");

            entity.Property(e => e.MaGioHang).HasColumnName("maGioHang");
            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngayTao");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__GioHang__maNguoi__4316F928");
        });

        modelBuilder.Entity<Kho>(entity =>
        {
            entity.HasKey(e => e.IdKho).HasName("PK__Kho__3FBE9E30FCD4CF2E");

            entity.ToTable("Kho");

            entity.Property(e => e.IdKho).HasColumnName("idKho");
            entity.Property(e => e.MaSp).HasColumnName("maSp");
            entity.Property(e => e.SoLuongTon).HasColumnName("soLuongTon");

            entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.Khos)
                .HasForeignKey(d => d.MaSp)
                .HasConstraintName("FK__Kho__maSp__4BAC3F29");
        });

        modelBuilder.Entity<LichSuDonHang>(entity =>
        {
            entity.HasKey(e => e.IdLichSu).HasName("PK__LichSuDo__C6FF3816682F5566");

            entity.ToTable("LichSuDonHang");

            entity.Property(e => e.IdLichSu).HasColumnName("idLichSu");
            entity.Property(e => e.MaDonHang).HasColumnName("maDonHang");
            entity.Property(e => e.NguoiCapNhat)
                .HasMaxLength(100)
                .HasColumnName("nguoiCapNhat");
            entity.Property(e => e.ThoiGianCapNhat)
                .HasColumnType("datetime")
                .HasColumnName("thoiGianCapNhat");
            entity.Property(e => e.TrangThaiCu)
                .HasMaxLength(50)
                .HasColumnName("trangThaiCu");
            entity.Property(e => e.TrangThaiMoi)
                .HasMaxLength(50)
                .HasColumnName("trangThaiMoi");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.LichSuDonHangs)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK__LichSuDon__maDon__5DCAEF64");
        });

        modelBuilder.Entity<LichSuTuVanAi>(entity =>
        {
            entity.HasKey(e => e.MaTuVan).HasName("PK__LichSuTu__E93A68B55EDA6D82");

            entity.ToTable("LichSuTuVanAI");

            entity.Property(e => e.MaTuVan).HasColumnName("maTuVan");
            entity.Property(e => e.CauHoi).HasColumnName("cauHoi");
            entity.Property(e => e.CauTraLoi).HasColumnName("cauTraLoi");
            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.ThoiGian)
                .HasColumnType("datetime")
                .HasColumnName("thoiGian");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.LichSuTuVanAis)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__LichSuTuV__maNgu__6477ECF3");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDung).HasName("PK__NguoiDun__446439EAEEF9A0F7");

            entity.ToTable("NguoiDung");

            entity.HasIndex(e => e.Email, "UQ__NguoiDun__AB6E6164B9B2CB3C").IsUnique();

            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(10)
                .HasColumnName("gioiTinh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("hoTen");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngayTao");
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .HasColumnName("sdt");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSp).HasName("PK__SanPham__7A227A5A307B3B14");

            entity.ToTable("SanPham");

            entity.Property(e => e.MaSp).HasColumnName("maSp");
            entity.Property(e => e.ChatLieuDay)
                .HasMaxLength(100)
                .HasColumnName("chatLieuDay");
            entity.Property(e => e.DonGia)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("donGia");
            entity.Property(e => e.DuongKinhMat).HasColumnName("duongKinhMat");
            entity.Property(e => e.IdDanhMuc).HasColumnName("idDanhMuc");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngayTao");
            entity.Property(e => e.TenSanPham)
                .HasMaxLength(255)
                .HasColumnName("tenSanPham");

            entity.HasOne(d => d.IdDanhMucNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdDanhMuc)
                .HasConstraintName("FK__SanPham__idDanhM__48CFD27E");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaTaiKhoan).HasName("PK__TaiKhoan__8FFF6A9DD8D8FAA5");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ__TaiKhoan__59267D4A8EEF1B0B").IsUnique();

            entity.Property(e => e.MaTaiKhoan).HasColumnName("maTaiKhoan");
            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .HasColumnName("matKhau");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(50)
                .HasColumnName("tenDangNhap");
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .HasColumnName("vaiTro");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.MaNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TaiKhoan__maNguo__3C69FB99");
        });

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasKey(e => e.IdThanhToan).HasName("PK__ThanhToa__2DE12A6666BFD8BE");

            entity.ToTable("ThanhToan");

            entity.Property(e => e.IdThanhToan).HasColumnName("idThanhToan");
            entity.Property(e => e.MaDonHang).HasColumnName("maDonHang");
            entity.Property(e => e.PhuongThuc)
                .HasMaxLength(50)
                .HasColumnName("phuongThuc");
            entity.Property(e => e.ThoiGianThanhToan)
                .HasColumnType("datetime")
                .HasColumnName("thoiGianThanhToan");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasColumnName("trangThai");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ThanhToans)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK__ThanhToan__maDon__5AEE82B9");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
