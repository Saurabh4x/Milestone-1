using VehiclePartsManagement.Data.Entities;
using VehiclePartsManagement.Data.Repositories;

namespace VehiclePartsManagement.Business.Services;

public class PartRequestService
{
    private readonly PartRequestRepository _partRequestRepository = new();

    public void SubmitRequest(string customerName, string partName, string description)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("Customer name is required.");
        }

        if (string.IsNullOrWhiteSpace(partName))
        {
            throw new ArgumentException("Part name is required.");
        }

        var request = new PartRequest
        {
            CustomerName = customerName.Trim(),
            PartName = partName.Trim(),
            Description = description.Trim()
        };

        _partRequestRepository.Add(request);
    }
}
