using System.ComponentModel.DataAnnotations;

namespace VehiclePartsManagement.Data.Entities;

public class Vendor
{
    [Key]
    public int VendorID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;
}
