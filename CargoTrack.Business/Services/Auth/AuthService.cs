using CargoTrack.DTO.DTOs.UserDTOs;
using CargoTrack.Entity.Const;
using CargoTrack.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;
namespace CargoTrack.Business.Services.Auth
{
    public class AuthService(UserManager<AppUser> userManager) : IAuthService
    {
        public async Task<IdentityResult> RegisterAsync(RegisterUserDto registerUserDto)
        {
            var user = registerUserDto.Adapt<AppUser>();
            var result = await userManager.CreateAsync(user, registerUserDto.Password);
            await userManager.AddToRoleAsync(user, RolesConst.User);
            return result;
        }
    }
}
