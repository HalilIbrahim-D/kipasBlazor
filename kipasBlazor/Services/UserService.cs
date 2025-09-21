using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using kipasBlazor.Data;
using kipasBlazor.Dtos;
using kipasBlazor.Models;
using Microsoft.EntityFrameworkCore;
using kipasBlazor.Services;


namespace kipasBlazor.Services
{
    public sealed class UserService : IUserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) => _db = db;

        // CREATE
        public async Task<UserDetailsDto> CreateAsync(CreateUserDto dto, CancellationToken ct = default)
        {
            
            if (dto.BirthDate is null) throw new ArgumentException("BirthDate is required.");
            if (dto.HireDate is null) throw new ArgumentException("HireDate is required.");

            var entity = new Employee
            {
                Title = dto.Title,
                FirstName = dto.FirstName?.Trim() ?? string.Empty,
                LastName = dto.LastName?.Trim() ?? string.Empty,
                BirthDate = DateOnly.FromDateTime(dto.BirthDate.Value.Date),
                Position = dto.Position?.Trim() ?? string.Empty,
                HireDate = DateOnly.FromDateTime(dto.HireDate.Value.Date),
                State = dto.State,
                Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
                Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim()
            };

            _db.Employees.Add(entity);
            await _db.SaveChangesAsync(ct);

            return MapToDetail(entity);
        }

        // READ (Detail)
        public async Task<UserDetailsDto?> GetAsync(int id, CancellationToken ct = default)
        {
            var e = await _db.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
            return e is null ? null : MapToDetail(e);
        }

        // UPDATE
        public async Task<UserDetailsDto?> UpdateAsync(UpdateUserDto dto, CancellationToken ct = default)
        {
            var e = await _db.Employees.FirstOrDefaultAsync(x => x.Id == dto.Id, ct);
            if (e is null) return null;

            if (dto.BirthDate is null) throw new ArgumentException("BirthDate is required.");
            if (dto.HireDate is null) throw new ArgumentException("HireDate is required.");

            e.Title = dto.Title;
            e.FirstName = dto.FirstName?.Trim() ?? string.Empty;
            e.LastName = dto.LastName?.Trim() ?? string.Empty;
            e.BirthDate = DateOnly.FromDateTime(dto.BirthDate.Value.Date);
            e.Position = dto.Position?.Trim() ?? string.Empty;
            e.HireDate = DateOnly.FromDateTime(dto.HireDate.Value.Date);
            e.State = dto.State;
            e.Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim();
            e.Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();

            await _db.SaveChangesAsync(ct);

            
            return MapToDetail(e);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var e = await _db.Employees.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (e is null) return false;

            _db.Employees.Remove(e);
            await _db.SaveChangesAsync(ct);
            return true;
        }


        // LIST
        public async Task<List<EmployeeList>> ListAsync(CancellationToken ct = default)
        {
            return await _db.Employees
                .AsNoTracking()
                .OrderBy(p => p.Id).ThenBy(x => x.CreatedAtUtc).ThenBy(x => x.FirstName)
                .Select(x => new EmployeeList
                {
                    Id = x.Id,
                    Title = x.Title,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    BirthDate = new DateTime(x.BirthDate.Year, x.BirthDate.Month, x.BirthDate.Day),
                    Position = x.Position,
                    HireDate = new DateTime(x.HireDate.Year, x.HireDate.Month, x.HireDate.Day),
                    State = x.State
                })
                .ToListAsync(ct);
        }

        // DTO > Entity
        private static UserDetailsDto MapToDetail(Employee e) => new()
        {
            Id = e.Id,
            Title = e.Title,
            FirstName = e.FirstName,
            LastName = e.LastName,
            BirthDate = new DateTime(e.BirthDate.Year, e.BirthDate.Month, e.BirthDate.Day),
            Position = e.Position,
            HireDate = new DateTime(e.HireDate.Year, e.HireDate.Month, e.HireDate.Day),
            State = e.State,
            Notes = e.Notes,
            Address = e.Address,
            CreatedAtUtc = e.CreatedAtUtc
        };
    }
}