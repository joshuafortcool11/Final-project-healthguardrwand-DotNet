using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthGuardRwanda.Web.Core.Models;

[Table("citizen")]
public class Citizen
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Required]
    [Column("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [Column("last_name")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{16}$", ErrorMessage = "National ID must be 16 digits.")]
    [Column("national_id")]
    public string NationalId { get; set; } = string.Empty;

    [Required]
    [Phone]
    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [Column("village")]
    public string Village { get; set; } = string.Empty;
}

