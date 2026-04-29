using VehiclePartsManagement.Data.Entities;
using VehiclePartsManagement.Data.Repositories;

namespace VehiclePartsManagement.Business.Services;

public class VendorService
{
    private readonly VendorRepository _vendorRepository = new();

    public List<Vendor> GetVendors()
    {
        return _vendorRepository.GetAll();
    }

    public void AddVendor(string name, string phone, string address)
    {
        Validate(name, phone);
        var vendor = new Vendor
        {
            Name = name.Trim(),
            Phone = phone.Trim(),
            Address = address.Trim()
        };

        _vendorRepository.Add(vendor);
    }

    public void UpdateVendor(int vendorId, string name, string phone, string address)
    {
        Validate(name, phone);
        var vendor = new Vendor
        {
            VendorID = vendorId,
            Name = name.Trim(),
            Phone = phone.Trim(),
            Address = address.Trim()
        };

        _vendorRepository.Update(vendor);
    }

    public void DeleteVendor(int vendorId)
    {
        _vendorRepository.Delete(vendorId);
    }

    private static void Validate(string name, string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Vendor name is required.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException("Vendor phone is required.");
        }
    }
}
