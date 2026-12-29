using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    public class Cargo : BaseEntity
    {
        public string TrackCode { get; set; }                   // Takip Kodu
        public DateTime ShipmentDate { get; set; }              // Gönderim Tarihi
        public DateTime EstimatedArrivalDate { get; set; }      // Tahmini Varış Tarihi
        public double Weight { get; set; }                      // Ağırlık
        public CargoType CargoType { get; set; }
        public CargoStatus CargoStatus { get; set; }

        // Foreign Keys
        public Guid SenderId{ get; set; }
        public Guid ReceiverId { get; set; }
        public Guid OriginBranchId { get; set; }           // Çıkış Şube Id
        public Guid DestinationBranchId { get; set; }      // Varış Şube Id

        // Navigation Properties
        public AppUser Sender { get; set; }
        public AppUser Receiver { get; set; }
        public Branch OriginBranch { get; set; }         // Çıkış Şube
        public Branch DestinationBranch { get; set; }    // Varış Şube

    }
}
