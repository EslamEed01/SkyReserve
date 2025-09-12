namespace ShopEase.Application.DTOs.ReviewDTos
{
    public class ReviewDto
    {
        public int ReviewId { get; set; }

        public int Rating { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int ProductId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;
    }
}
