using CargoTrack.DTO.DTOs.UserDTOs;
using CargoTrack.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Users
{
    public class UserService(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) : IUserService
    {
        public async Task<List<ResultUserDto>> GetAllAsync()
        {
            var users = await userManager.Users.ToListAsync();
            var mappingUsers = users.Adapt<List<ResultUserDto>>();
            return mappingUsers;
        }
        public async Task<List<RoleAssignDto>> GetRoleAssignListAsync(Guid id)
        {
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user is null)
            {
                throw new ValidationException("Kullanıcı bulunamadı");
            }
            var roles = await roleManager.Roles.ToListAsync();
            var userRoles = await userManager.GetRolesAsync(user);
            return roles.Select(role => new RoleAssignDto()
            {
                UserId = user.Id,
                RoleId = role.Id,
                RoleName = role.Name,
                RoleExist = userRoles.Contains(role.Name)

            }).ToList();
        }
        public async Task<ResultUserDto> GetByIdAsync(Guid id)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
            var mappingUser = user.Adapt<ResultUserDto>();
            return mappingUser;
        }
        public async Task AssignRolesAsync(List<RoleAssignDto> model)
        {
            var userId = model.Select(x => x.UserId).FirstOrDefault();
            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user is null)
            {
                throw new ValidationException("Kullanıcı bulunamadı");
            }
            var currentRoles = await userManager.GetRolesAsync(user);
            var selectedRoles = model.Where(x => x.RoleExist).Select(x => x.RoleName).ToList();
            var rolesToAdd = selectedRoles.Except(currentRoles);
            var rolesToRemove = currentRoles.Except(selectedRoles);
            await userManager.AddToRolesAsync(user, rolesToAdd);
            await userManager.RemoveFromRolesAsync(user, rolesToRemove);
        }
    }
}
