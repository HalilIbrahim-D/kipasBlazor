using kipasBlazor.Models;

namespace kipasBlazor.Dtos
{
    public sealed class UserDetailsDto
    {
        public int Id { get; set; }

        public Title Title { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; }

        public string Position { get; set; } = string.Empty;

        public DateTime? HireDate { get; set; }

        public StateEnum State { get; set; }

        public string? Notes { get; set; }
        public string? Address { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}
