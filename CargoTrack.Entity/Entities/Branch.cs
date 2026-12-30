using CargoTrack.Entity.Entities.Common;

namespace CargoTrack.Entity.Entities
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; }

        // Foreign Keys
        public Guid CityId { get; set; }
        //Navigation Property
        public virtual IList<Cargo> OriginCargos { get; set; }      // Bu şubeden çıkışı yapılan kargolar
        public virtual IList<Cargo> DestinationCargos { get; set; } // Varış şubesi bu şube olan kargolar
        public virtual City City { get; set; }
    }
}
