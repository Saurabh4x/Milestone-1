using VehiclePartsManagement.Data.Entities;
using VehiclePartsManagement.Data.Repositories;

namespace VehiclePartsManagement.Business.Services;

public class CustomerService
{
    private readonly CustomerRepository _customerRepository = new();

    public void RegisterCustomer(string name, string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Customer name is required.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException("Customer phone is required.");
        }

        var customer = new Customer
        {
            Name = name.Trim(),
            Phone = phone.Trim(),
            Email = email.Trim()
        };

        _customerRepository.Add(customer);
    }
}
