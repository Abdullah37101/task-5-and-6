namespace Tasks5And6.Models;

[Index(nameof(Name), IsUnique = true)]
public class Student
{
    public required int Id { get; init; }
    public byte Age { get; set; } = 18;
    [Required]
    [MaxLength(20)]
    public required string Mobile { get; set; }
    [Required]
    [MaxLength(50)]
    public required string Name { get; set; }
}
