using System.ComponentModel.DataAnnotations;

namespace ShopEase.Domain.Entities
{
    public class Shipment
    {
        [Key]
        public int ShipmentId { get; set; }

        public DateTime ShipmentDate { get; set; } = DateTime.Now.AddDays(20);

        [MaxLength(100)]
        public string Address { get; set; }

        [MaxLength(100)]
        public string City { get; set; }

        [MaxLength(50)]
        public string State { get; set; }

        [MaxLength(50)]
        public string Country { get; set; } = "Egypt";

        [MaxLength(10)]
        public string? ZipCode { get; set; }


        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }

}
