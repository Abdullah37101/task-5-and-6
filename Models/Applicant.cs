namespace Tasks5And6.Models;

[Index(nameof(Name), IsUnique = true)]
public class Applicant
{
    public int Id { get; init; }
    [Range(1, 120)]
    public byte Age { get; set; } = 18;
    [Required]
    [MaxLength(20)]
    public string? Mobile { get; set; }
    [Required]
    [MaxLength(50)]
    public string? Name { get; set; }
}
