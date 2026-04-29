using Microsoft.EntityFrameworkCore;
using VehiclePartsManagement.Data.Entities;

namespace VehiclePartsManagement.Data.Repositories;

public class VendorRepository
{
    public List<Vendor> GetAll()
    {
        using var context = new ApplicationDbContext();
        return context.Vendors
            .OrderBy(v => v.Name)
            .ToList();
    }

    public void Add(Vendor vendor)
    {
        using var context = new ApplicationDbContext();
        context.Vendors.Add(vendor);
        context.SaveChanges();
    }

    public void Update(Vendor vendor)
    {
        using var context = new ApplicationDbContext();
        context.Entry(vendor).State = EntityState.Modified;
        context.SaveChanges();
    }

    public void Delete(int vendorId)
    {
        using var context = new ApplicationDbContext();
        var vendor = context.Vendors.Find(vendorId);
        if (vendor is null)
        {
            return;
        }

        context.Vendors.Remove(vendor);
        context.SaveChanges();
    }
}
