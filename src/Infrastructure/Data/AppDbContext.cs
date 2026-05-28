using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Vet> Vets { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<Pet> Pets { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<MedicalRecord> MedicalRecords { get; set; }
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Cấu hình khóa chính hợp nhất cho các bảng trung gian
        modelBuilder.Entity<PrescriptionItem>()
            .HasKey(pi => new { pi.PrescriptionId, pi.MedicineId });

        modelBuilder.Entity<InvoiceItem>()
            .HasKey(ii => new { ii.InvoiceId, ii.MedicineId });

        // 2. Đảm bảo Email của User là duy nhất để bảo mật đăng nhập
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // 3. Cấu hình quan hệ 1-N giữa Owner và Pet
        modelBuilder.Entity<Pet>()
            .HasOne(p => p.Owner)
            .WithMany(o => o.Pets)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        // 4. Cấu hình quan hệ Prescription -> PrescriptionItems
        modelBuilder.Entity<PrescriptionItem>()
            .HasOne(pi => pi.Prescription)
            .WithMany(p => p.PrescriptionItems)
            .HasForeignKey(pi => pi.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        // 5. Cấu hình quan hệ Invoice -> InvoiceItems
        modelBuilder.Entity<InvoiceItem>()
            .HasOne(ii => ii.Invoice)
            .WithMany(i => i.Items)
            .HasForeignKey(ii => ii.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // 6. Cấu hình quan hệ 1-1 giữa Invoice và Payment (Thanh toán hóa đơn)
        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Invoice)
            .WithOne(i => i.Payment)
            .HasForeignKey<Payment>(p => p.InvoiceId);

        // 7. Cấu hình độ chính xác cho các cột tiền tệ (Xóa cảnh báo màu vàng)
        modelBuilder.Entity<InvoiceItem>()
            .Property(ii => ii.UnitPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Medicine>()
            .Property(m => m.UnitPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Service>()
            .Property(s => s.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Invoice>()
            .Property(i => i.TotalAmount)
            .HasColumnType("decimal(18,2)");

        
    }
}