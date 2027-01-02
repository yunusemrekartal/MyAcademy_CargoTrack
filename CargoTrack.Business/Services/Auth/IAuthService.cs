using CargoTrack.DTO.DTOs.UserDTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Auth
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegisterUserDto registerUserDto);
    }
}
