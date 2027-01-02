using CargoTrack.Business.Services.Users;
using CargoTrack.DTO.DTOs.UserDTOs;
using CargoTrack.Entity.Const;
using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    [Area(AreasConst.Admin)]
    public class RoleAssignController(IUserService userService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View(await userService.GetAllAsync());
        }
        [HttpGet]
        public async Task<IActionResult> AssignRole(Guid id)
        {
            ViewBag.FullName = (await userService.GetByIdAsync(id)).FullName;
            return View(await userService.GetRoleAssignListAsync(id));
        }
        [HttpPost]
        public async Task<IActionResult> AssignRole(List<RoleAssignDto> model)
        {
            try
            {
                await userService.AssignRolesAsync(model);
                return RedirectToAction("Index");
            }
            catch (ValidationException ex)
            {
                TempData["Error"] = ex.Message;   // "Kullanıcı bulunamadı"
                return RedirectToAction("Index");
            }
        }
    }
}
