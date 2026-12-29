using CargoTrack.DTO.DTOs.CargoDTOs;
using CargoTrack.DTO.DTOs.CityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DTO.DTOs.BranchDTOs
{
    public class ResultBranchDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid CityId { get; set; }
        public CityDto City { get; set; }
        public IList<CargoDto> OriginCargos { get; set; }      // Bu şubeden çıkışı yapılan kargolar
        public IList<CargoDto> DestinationCargos { get; set; } // Varış şubesi bu şube olan kargolar
    }
}
