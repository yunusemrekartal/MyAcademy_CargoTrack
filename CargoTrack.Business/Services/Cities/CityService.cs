using CargoTrack.DataAccess.Repositories.Cities;
using CargoTrack.DTO.DTOs.CityDTOs;
using CargoTrack.Entity.Entities;
using Mapster;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Cities
{
    public class CityService(ICityRepository cityRepository) : ICityService
    {
        public async Task CreateAsync(CreateCityDto createCityDto)
        {
            var createCity = createCityDto.Adapt<City>();
            await cityRepository.CreateAsync(createCity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var deleteCity = await cityRepository.GetByIdAsync(id);
            if (deleteCity is null)
            {
                throw new ValidationException("City Not Found");
            }
            await cityRepository.DeleteAsync(deleteCity); 
        }

        public async Task<List<ResultCityDto>> GetAllAsync()
        {
            var cities = await cityRepository.GetAllAsync();
            return cities.Adapt<List<ResultCityDto>>();
        }

        public async Task<UpdateCityDto> GetByIdAsync(Guid id)
        {
            var byIdCity = await cityRepository.GetByIdAsync(id);
            if (byIdCity is null)
            {
                throw new ValidationException("City Not Found");
            }
            return byIdCity.Adapt<UpdateCityDto>();
        }

        public async Task UpdateAsync(UpdateCityDto updateCityDto)
        {
            var updateCity = updateCityDto.Adapt<City>();
            await cityRepository.UpdateAsync(updateCity);
        }
    }
}
