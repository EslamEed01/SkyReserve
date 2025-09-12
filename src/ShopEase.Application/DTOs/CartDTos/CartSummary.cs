using System.ComponentModel.DataAnnotations.Schema;

namespace ShopEase.Application.DTOs.CartDTos
{
    public class CartSummary
    {
        public int TotalItems { get; set; }
        public int UniqueItems { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal SubTotal { get; set; }

        public bool IsEmpty { get; set; }
    }
}
