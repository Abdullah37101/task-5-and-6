namespace Tasks5And6.Requests.Student;

public class UpdateStudentRequest
{
    [Required]
    [MaxLength(50)]
    public required string Name { get; init; }
    [Range(1, 120)]
    public byte Age { get; init; } = 18;
    [Required]
    [MaxLength(20)]
    public required string Mobile { get; init; }
}
