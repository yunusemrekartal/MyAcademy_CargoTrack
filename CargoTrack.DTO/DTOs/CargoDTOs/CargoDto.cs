using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CargoTrack.Entity.Entities.Enums;


namespace CargoTrack.DTO.DTOs.CargoDTOs
{
    public class CargoDto
    {
        public Guid Id { get; set; }
        public string TrackCode { get; set; }                   // Takip Kodu
        public DateTime ShipmentDate { get; set; }              // Gönderim Tarihi
        public DateTime EstimatedArrivalDate { get; set; }      // Tahmini Varış Tarihi
        public double Weight { get; set; }                      // Ağırlık
        public CargoType CargoType { get; set; }
        public CargoStatus CargoStatus { get; set; }

        // Foreign Keys
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public Guid OriginBranchId { get; set; }           // Çıkış Şube Id
        public Guid DestinationBranchId { get; set; }      // Varış Şube Id
    }
}
