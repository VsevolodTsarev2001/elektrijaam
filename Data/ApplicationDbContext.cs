using elektrijaam.Models;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Consumer> Consumers => Set<Consumer>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<PaymentStatus> PaymentStatuses => Set<PaymentStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relationships
        modelBuilder.Entity<Consumer>()
            .HasOne(c => c.ContactInfo)
            .WithMany()
            .HasForeignKey(c => c.ContactInfoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Consumer>()
            .HasOne(c => c.Location)
            .WithMany()
            .HasForeignKey(c => c.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Invoice>()
            .HasOne(i => i.Consumer)
            .WithMany()
            .HasForeignKey(i => i.ConsumerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Invoice>()
            .HasOne(i => i.PaymentStatus)
            .WithMany()
            .HasForeignKey(i => i.PaymentStatusId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
