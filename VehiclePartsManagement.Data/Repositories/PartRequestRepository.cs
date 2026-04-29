using VehiclePartsManagement.Data.Entities;

namespace VehiclePartsManagement.Data.Repositories;

public class PartRequestRepository
{
    public void Add(PartRequest partRequest)
    {
        using var context = new ApplicationDbContext();
        context.PartRequests.Add(partRequest);
        context.SaveChanges();
    }
}
