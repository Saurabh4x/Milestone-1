using System.ComponentModel.DataAnnotations;

namespace VehiclePartsManagement.Data.Entities;

public class PartRequest
{
    [Key]
    public int RequestID { get; set; }

    [Required]
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PartName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
}
