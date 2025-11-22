using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class N04banDienThoaiContext : DbContext
{
    public N04banDienThoaiContext()
    {
    }

    public N04banDienThoaiContext(DbContextOptions<N04banDienThoaiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnhSanPham> AnhSanPhams { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<HangSanXuat> HangSanXuats { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TrungTamBaoHanh> TrungTamBaoHanhs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-MSMG96R\\MSSQL__SERVER;Initial Catalog=N04BanDienThoai;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnhSanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AnhSanPh__3214EC074437D9B2");

            entity.ToTable("AnhSanPham");

            entity.Property(e => e.ThuTu).HasDefaultValue(0);
            entity.Property(e => e.UrlAnh)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.SanPham).WithMany(p => p.AnhSanPhams)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__AnhSanPha__SanPh__44FF419A");
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietD__3214EC071075E6D6");

            entity.ToTable("ChiTietDonHang", tb =>
                {
                    tb.HasTrigger("trg_CapNhatTongTienDonHang");
                    tb.HasTrigger("trg_KiemTraHangTon");
                });

            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.DonHangId)
                .HasConstraintName("FK__ChiTietDo__DonHa__4D94879B");

            entity.HasOne(d => d.SanPham).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__ChiTietDo__SanPh__4E88ABD4");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DonHang__3214EC078F3A37F7");

            entity.ToTable("DonHang", tb => tb.HasTrigger("trg_GiamHangTonKho"));

            entity.Property(e => e.DiaChiNhan).HasMaxLength(255);
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiNhan).HasMaxLength(100);
            entity.Property(e => e.Sdtnhan)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDTNhan");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai).HasDefaultValue(0);

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__DonHang__NguoiDu__48CFD27E");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GioHang__3214EC07C34D9DB1");

            entity.ToTable("GioHang");

            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoLuong).HasDefaultValue(1);

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__GioHang__NguoiDu__5165187F");

            entity.HasOne(d => d.SanPham).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__GioHang__SanPham__52593CB8");
        });

        modelBuilder.Entity<HangSanXuat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HangSanX__3214EC077A011DD1");

            entity.ToTable("HangSanXuat");

            entity.Property(e => e.HinhAnh)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TenHang).HasMaxLength(50);
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NguoiDun__3214EC0722517645");

            entity.ToTable("NguoiDung");

            entity.HasIndex(e => e.TaiKhoan, "UQ__NguoiDun__D5B8C7F02A7FE2D7").IsUnique();

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.DienThoai)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GioiTinh).HasDefaultValue(true);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Quyen).HasDefaultValue(0);
            entity.Property(e => e.TaiKhoan)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPham__3214EC07084E61F0");

            entity.ToTable("SanPham");

            entity.Property(e => e.CameraSau).HasMaxLength(100);
            entity.Property(e => e.CameraTruoc).HasMaxLength(100);
            entity.Property(e => e.Cpu)
                .HasMaxLength(100)
                .HasColumnName("CPU");
            entity.Property(e => e.DungLuongPin).HasMaxLength(50);
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GiaGoc).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Hdh)
                .HasMaxLength(50)
                .HasColumnName("HDH");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ManHinh).HasMaxLength(100);
            entity.Property(e => e.MoTa).HasColumnType("ntext");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Ram).HasMaxLength(50);
            entity.Property(e => e.SoLuongTon).HasDefaultValue(100);
            entity.Property(e => e.TenSp)
                .HasMaxLength(200)
                .HasColumnName("TenSP");

            entity.HasOne(d => d.HangSanXuat).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.HangSanXuatId)
                .HasConstraintName("FK__SanPham__HangSan__403A8C7D");
        });

        modelBuilder.Entity<TrungTamBaoHanh>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TrungTam__3214EC075D3DD202");

            entity.ToTable("TrungTamBaoHanh");

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.Sdt)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.ThoiGianLamViec).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
