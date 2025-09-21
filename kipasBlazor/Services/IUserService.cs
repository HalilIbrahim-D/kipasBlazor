using kipasBlazor.Dtos;

namespace kipasBlazor.Services
{

    public interface IUserService
    {
        Task<UserDetailsDto>  CreateAsync(CreateUserDto dto, CancellationToken ct = default);
        Task<UserDetailsDto?> GetAsync(int id, CancellationToken ct = default);
        Task<UserDetailsDto?> UpdateAsync(UpdateUserDto dto, CancellationToken ct = default);
        Task<bool>            DeleteAsync(int id, CancellationToken ct = default);

        Task<List<EmployeeList>> ListAsync(CancellationToken ct = default);
    }

}
