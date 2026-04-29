using Microsoft.EntityFrameworkCore;
using VehiclePartsManagement.Data.Entities;

namespace VehiclePartsManagement.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<PartRequest> PartRequests => Set<PartRequest>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=VehiclePartsManagementDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
