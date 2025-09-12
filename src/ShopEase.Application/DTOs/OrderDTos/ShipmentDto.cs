namespace ShopEase.Application.DTOs.OrderDTos
{
    public class ShipmentDto
    {

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; } = "Egypt";

        public string? ZipCode { get; set; }
    }
}
