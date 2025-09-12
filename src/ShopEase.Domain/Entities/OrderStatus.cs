using System.ComponentModel.DataAnnotations;

namespace ShopEase.Domain.Entities
{
    public class OrderStatus
    {

        [Key]
        public int StatusId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(255)]
        public string Description { get; set; }


        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }

}
