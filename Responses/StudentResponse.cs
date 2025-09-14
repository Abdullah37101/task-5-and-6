namespace Tasks5And6.Responses;

public class StudentResponse
{
    public required int Id { get; init; }
    [MaxLength(50)]
    public required string Name { get; init; }
    [Range(1, 120)]
    public required byte Age { get; init; }
    [MaxLength(20)]
    public required string Mobile { get; init; }
}
