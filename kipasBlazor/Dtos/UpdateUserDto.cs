using kipasBlazor.Models;
using System.ComponentModel.DataAnnotations;

namespace kipasBlazor.Dtos
{
    public sealed class UpdateUserDto
    {
        [Required] public int Id { get; set; }

        [Required] public Title Title { get; set; } = Title.Bilinmiyor;

        [Required, MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string LastName { get; set; } = string.Empty;

        [Required] public DateTime? BirthDate { get; set; }

        [Required, MaxLength(100)] public string Position { get; set; } = string.Empty;

        [Required] public DateTime? HireDate { get; set; }

        [Required] public StateEnum State { get; set; } = StateEnum.Seciniz;

        [MaxLength(2000)] public string? Notes { get; set; }
        [MaxLength(250)] public string? Address { get; set; }
    }
}
