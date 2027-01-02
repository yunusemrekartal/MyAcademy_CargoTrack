using CargoTrack.Business.Services.Abouts;
using CargoTrack.DTO.DTOs.AboutDTOs;
using CargoTrack.Entity.Const;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    [Area(AreasConst.Admin)]
    public class AboutController(IAboutService _aboutService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var about = await _aboutService.GetAllAsync();
            return View(about);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateAboutDto createAboutDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createAboutDto);
            }
            await _aboutService.CreateAsync(createAboutDto);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(Guid id)
        {
            var about = await _aboutService.GetByIdAsync(id);
            return View(about);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateAboutDto updateAboutDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateAboutDto);
            }
            await _aboutService.UpdateAsync(updateAboutDto);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(Guid id)
        {
            await _aboutService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
