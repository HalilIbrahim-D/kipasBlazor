using System.ComponentModel.DataAnnotations;

namespace kipasBlazor.Dtos
{
    public sealed class DeleteUserDto
    {
        [Required] public int Id { get; set; }
    }
}
