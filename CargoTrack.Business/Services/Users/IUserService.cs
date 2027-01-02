using CargoTrack.DTO.DTOs.UserDTOs;

namespace CargoTrack.Business.Services.Users
{
    public interface IUserService
    {
        Task<List<ResultUserDto>> GetAllAsync();
        Task<List<RoleAssignDto>> GetRoleAssignListAsync(Guid id);
        Task<ResultUserDto> GetByIdAsync(Guid id);
        Task AssignRolesAsync(List<RoleAssignDto> model);
    }
}
