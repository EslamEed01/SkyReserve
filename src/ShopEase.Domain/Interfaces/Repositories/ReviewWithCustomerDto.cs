namespace ShopEase.Application.DTOs.ReviewDTOs
{
    public class ReviewWithCustomerDto
    {
        public int ReviewId { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
    }
}