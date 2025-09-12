using ShopEase.Domain.Entities;

namespace ShopEase.Infrastructure.Data.Seed
{
    public static class SampleOrderStatuses
    {
        public static List<OrderStatus> Get()
        {
            return new List<OrderStatus>
            {
                new OrderStatus
                {
                    StatusId = 1,
                    Name = "Pending",
                    Description = "Order has been placed and is awaiting processing"
                },
                new OrderStatus
                {
                    StatusId = 2,
                    Name = "Processing",
                    Description = "Order is being prepared"
                },
                new OrderStatus
                {
                    StatusId = 3,
                    Name = "Shipped",
                    Description = "Order has been shipped"
                },
                new OrderStatus
                {
                    StatusId = 4,
                    Name = "Delivered",
                    Description = "Order has been delivered to customer"
                },
                new OrderStatus
                {
                    StatusId = 5,
                    Name = "Canceled",
                    Description = "Order has been canceled"
                },
                new OrderStatus
                {
                    StatusId = 6,
                    Name = "Refunded",
                    Description = "Order has been refunded"
                }
            };
        }
    }
}