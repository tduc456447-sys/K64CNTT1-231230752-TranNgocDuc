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

    public virtual DbSet<BaoHanh> BaoHanhs { get; set; }

    public virtual DbSet<BinhLuan> BinhLuans { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DiaChi> DiaChis { get; set; }

    public virtual DbSet<DiaChiBaoHanh> DiaChiBaoHanhs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<FlashSale> FlashSales { get; set; }

    public virtual DbSet<FlashSaleSanPham> FlashSaleSanPhams { get; set; }

    public virtual DbSet<GiaoHang> GiaoHangs { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<GioiThieu> GioiThieus { get; set; }

    public virtual DbSet<HangSanXuat> HangSanXuats { get; set; }

    public virtual DbSet<LichSuTrangThaiDonHang> LichSuTrangThaiDonHangs { get; set; }

    public virtual DbSet<LichSuXem> LichSuXems { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

    public virtual DbSet<ThongKeNgay> ThongKeNgays { get; set; }

    public virtual DbSet<TinTuc> TinTucs { get; set; }

    public virtual DbSet<TrungTamBaoHanh> TrungTamBaoHanhs { get; set; }

    public virtual DbSet<TuyenDung> TuyenDungs { get; set; }

    public virtual DbSet<Voucher> Vouchers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MSMG96R\\MSSQL__SERVER;Database=N04banDienThoai;Trusted_Connection=True;TrustServerCertificate=True");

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

        modelBuilder.Entity<BaoHanh>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BaoHanh__3214EC07104E9FEC");

            entity.ToTable("BaoHanh");

            entity.Property(e => e.DoiTuong).HasMaxLength(200);
            entity.Property(e => e.HinhAnh).HasMaxLength(250);
            entity.Property(e => e.TenGoi).HasMaxLength(250);
            entity.Property(e => e.ThoiGian).HasMaxLength(100);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.IdDiaChiBaoHanhNavigation).WithMany(p => p.BaoHanhs)
                .HasForeignKey(d => d.IdDiaChiBaoHanh)
                .HasConstraintName("FK_BaoHanh_DiaChi");
        });

        modelBuilder.Entity<BinhLuan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BinhLuan__3214EC0724BA2D51");

            entity.ToTable("BinhLuan");

            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgayBinhLuan)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Rating).HasDefaultValue(5);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.SanPham).WithMany(p => p.BinhLuans)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BinhLuan_SanPham");
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietD__3214EC071075E6D6");

            entity.ToTable("ChiTietDonHang", tb =>
                {
                    tb.HasTrigger("trg_CapNhatTongTienDonHang");
                    tb.HasTrigger("trg_KiemTraHangTon");
                });

            entity.HasIndex(e => e.DonHangId, "idx_ctdh_donhang");

            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.DonHangId)
                .HasConstraintName("FK__ChiTietDo__DonHa__4D94879B");

            entity.HasOne(d => d.SanPham).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__ChiTietDo__SanPh__4E88ABD4");
        });

        modelBuilder.Entity<DiaChi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DiaChi__3214EC07FAF4273A");

            entity.ToTable("DiaChi");

            entity.Property(e => e.DiaChi1)
                .HasMaxLength(255)
                .HasColumnName("DiaChi");
            entity.Property(e => e.IsDefault).HasDefaultValue(false);

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.DiaChis)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__DiaChi__NguoiDun__797309D9");
        });

        modelBuilder.Entity<DiaChiBaoHanh>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DiaChiBa__3214EC074E93BC12");

            entity.ToTable("DiaChiBaoHanh");

            entity.Property(e => e.DiaChi).HasMaxLength(500);
            entity.Property(e => e.SoDienThoai).HasMaxLength(20);
            entity.Property(e => e.TenCuaHang).HasMaxLength(250);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DonHang__3214EC078F3A37F7");

            entity.ToTable("DonHang", tb =>
                {
                    tb.HasTrigger("trg_GiamHangTonKho");
                    tb.HasTrigger("trg_LuuTrangThaiDonHang");
                    tb.HasTrigger("trg_UpdateThongKe");
                });

            entity.HasIndex(e => e.NguoiDungId, "idx_donhang_user");

            entity.Property(e => e.DiaChiNhan).HasMaxLength(255);
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasColumnName("isDelete");
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiNhan).HasMaxLength(100);
            entity.Property(e => e.Sdtnhan)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDTNhan");
            entity.Property(e => e.SoTienGiam)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai).HasDefaultValue(0);
            entity.Property(e => e.TrangThaiText)
                .HasMaxLength(50)
                .HasDefaultValue("Cho xu ly");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__DonHang__NguoiDu__48CFD27E");

            entity.HasOne(d => d.Voucher).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.VoucherId)
                .HasConstraintName("FK__DonHang__Voucher__30C33EC3");
        });

        modelBuilder.Entity<FlashSale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FlashSal__3214EC0784992A19");

            entity.ToTable("FlashSale");

            entity.Property(e => e.Ten).HasMaxLength(100);
            entity.Property(e => e.ThoiGianBatDau).HasColumnType("datetime");
            entity.Property(e => e.ThoiGianKetThuc).HasColumnType("datetime");
        });

        modelBuilder.Entity<FlashSaleSanPham>(entity =>
        {
            entity.HasKey(e => new { e.FlashSaleId, e.SanPhamId }).HasName("PK__FlashSal__86522299D9878D54");

            entity.ToTable("FlashSale_SanPham");

            entity.Property(e => e.GiaGiam).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SoLuongSale).HasDefaultValue(0);

            entity.HasOne(d => d.FlashSale).WithMany(p => p.FlashSaleSanPhams)
                .HasForeignKey(d => d.FlashSaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FlashSale__Flash__0F624AF8");

            entity.HasOne(d => d.SanPham).WithMany(p => p.FlashSaleSanPhams)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FlashSale__SanPh__10566F31");
        });

        modelBuilder.Entity<GiaoHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GiaoHang__3214EC07F8BF11FE");

            entity.ToTable("GiaoHang");

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.NgayGiaoDuKien).HasColumnType("datetime");
            entity.Property(e => e.NgayGiaoThucTe).HasColumnType("datetime");
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TenNguoiNhan).HasMaxLength(100);
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.DonHang).WithMany(p => p.GiaoHangs)
                .HasForeignKey(d => d.DonHangId)
                .HasConstraintName("FK__GiaoHang__DonHan__01142BA1");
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

        modelBuilder.Entity<GioiThieu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GioiThie__3214EC073A20501D");

            entity.ToTable("GioiThieu");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TieuDe).HasMaxLength(255);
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

        modelBuilder.Entity<LichSuTrangThaiDonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LichSuTr__3214EC078350B717");

            entity.ToTable("LichSuTrangThaiDonHang");

            entity.Property(e => e.ThoiGian)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<LichSuXem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LichSuXe__3214EC07D3F91E7A");

            entity.ToTable("LichSuXem");

            entity.Property(e => e.ThoiGian)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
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
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MatKhauHash)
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

            entity.HasOne(d => d.Role).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_User_Role");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Review__3214EC078F198612");

            entity.ToTable("Review");

            entity.HasIndex(e => e.SanPhamId, "idx_review_sp");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.NoiDung).HasMaxLength(1000);

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.NguoiDungId)
                .HasConstraintName("FK__Review__NguoiDun__06CD04F7");

            entity.HasOne(d => d.SanPham).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__Review__SanPhamI__07C12930");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Role__3214EC076BC1778B");

            entity.ToTable("Role");

            entity.HasIndex(e => e.TenRole, "UQ__Role__37A723F31B0D7FEA").IsUnique();

            entity.Property(e => e.TenRole).HasMaxLength(50);
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPham__3214EC07084E61F0");

            entity.ToTable("SanPham");

            entity.HasIndex(e => e.HangSanXuatId, "idx_sanpham_hang");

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
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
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

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ThanhToa__3214EC074D102944");

            entity.ToTable("ThanhToan");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MaGiaoDich).HasMaxLength(100);
            entity.Property(e => e.PhuongThuc).HasMaxLength(50);
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.DonHang).WithMany(p => p.ThanhToans)
                .HasForeignKey(d => d.DonHangId)
                .HasConstraintName("FK__ThanhToan__DonHa__7D439ABD");
        });

        modelBuilder.Entity<ThongKeNgay>(entity =>
        {
            entity.HasKey(e => e.Ngay).HasName("PK__ThongKeN__6BCCE7B22CEF1F9D");

            entity.ToTable("ThongKeNgay");

            entity.HasIndex(e => e.Ngay, "idx_thongke_ngay");

            entity.Property(e => e.DoanhThu)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SoDon).HasDefaultValue(0);
            entity.Property(e => e.SoSanPhamBan).HasDefaultValue(0);
        });

        modelBuilder.Entity<TinTuc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TinTuc__3214EC07CFBCD559");

            entity.ToTable("TinTuc");

            entity.Property(e => e.HinhAnh)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.MoTaNgan).HasMaxLength(500);
            entity.Property(e => e.NgayDang)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TieuDe).HasMaxLength(255);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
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

        modelBuilder.Entity<TuyenDung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TuyenDun__3214EC071BAE1211");

            entity.ToTable("TuyenDung");

            entity.Property(e => e.DiaDiem).HasMaxLength(200);
            entity.Property(e => e.HanNop).HasColumnType("datetime");
            entity.Property(e => e.HinhAnh).HasMaxLength(250);
            entity.Property(e => e.MoTaNgan).HasMaxLength(500);
            entity.Property(e => e.MucLuong).HasMaxLength(50);
            entity.Property(e => e.TieuDe).HasMaxLength(250);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
            entity.Property(e => e.ViTri).HasMaxLength(100);
        });

        modelBuilder.Entity<Voucher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Voucher__3214EC07604A64AD");

            entity.ToTable("Voucher");

            entity.HasIndex(e => e.MaVoucher, "UQ__Voucher__0AAC5B10C213FB8F").IsUnique();

            entity.Property(e => e.GiaTriDonHangToiThieu)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.GiaTriGiam).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.LoaiGiam).HasDefaultValue(false);
            entity.Property(e => e.MaVoucher)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
            entity.Property(e => e.SoLuong).HasDefaultValue(0);
            entity.Property(e => e.TenVoucher).HasMaxLength(100);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
