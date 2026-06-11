namespace SchoolApi.Domain.Entities;

public partial class OfficeAssignment
{
    public int InstructorId { get; set; }

    public string Location { get; set; } = null!;

    public byte[] Timestamp { get; set; } = Array.Empty<byte>();

    public virtual Person Instructor { get; set; } = null!;
}
