using CargoTrack.Entity.Entities.Common;

namespace CargoTrack.Entity.Entities
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; }

        // Foreign Keys
        public Guid CityId { get; set; }
        public IList<Cargo> OriginCargos { get; set; }      // Bu şubeden çıkışı yapılan kargolar
        public IList<Cargo> DestinationCargos { get; set; } // Varış şubesi bu şube olan kargolar
        public City City { get; set; }
    }
}
