using VehiclePartsManagement.Data.Entities;

namespace VehiclePartsManagement.Data.Repositories;

public class CustomerRepository
{
    public void Add(Customer customer)
    {
        using var context = new ApplicationDbContext();
        context.Customers.Add(customer);
        context.SaveChanges();
    }
}
