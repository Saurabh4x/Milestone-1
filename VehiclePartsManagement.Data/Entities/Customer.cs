using System.ComponentModel.DataAnnotations;

namespace VehiclePartsManagement.Data.Entities;

public class Customer
{
    [Key]
    public int CustomerID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
}
