using kipasBlazor.Models;
using System.ComponentModel.DataAnnotations;

namespace kipasBlazor.Models { 
public sealed class Employee
{
    public int Id { get; set; }

    [Required] public Title Title { get; set; } = Title.Bilinmiyor;

    [Required, MaxLength(100)] public string FirstName { get; set; } = default!;
    [Required, MaxLength(100)] public string LastName { get; set; } = default!;

    [Required] public DateOnly BirthDate { get; set; }

    [Required, MaxLength(100)] public string Position { get; set; } = default!;

    [Required] public DateOnly HireDate { get; set; }

    [Required] public StateEnum State { get; set; } = StateEnum.Seciniz;

    [MaxLength(2000)] public string? Notes { get; set; }
    [MaxLength(250)] public string? Address { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
}
