using ShopEase.Domain.Entities;

namespace ShopEase.Infrastructure.Data.SeedData
{
    public static class SampleProducts
    {
        public static List<Product> Get()
        {
            return new List<Product>
            {
 new Product { Name = "Smartphone A1", Description = "Basic smartphone", Price = 299.99M, SKU = "PROD001", CategoryId = 1 },
    new Product { Name = "Smartphone B2", Description = "Mid-range smartphone", Price = 499.99M, SKU = "PROD002", CategoryId = 1 },
    new Product { Name = "Laptop X10", Description = "High performance laptop", Price = 1099.00M, SKU = "PROD003", CategoryId = 1 },
    new Product { Name = "Wireless Earbuds", Description = "Compact and wireless", Price = 149.99M, SKU = "PROD004", CategoryId = 1 },
    new Product { Name = "Smartwatch Pro", Description = "Fitness and notifications", Price = 199.99M, SKU = "PROD005", CategoryId = 1 },

    new Product { Name = "Men's T-Shirt", Description = "Cotton casual wear", Price = 29.99M, SKU = "PROD006", CategoryId = 2 },
    new Product { Name = "Women's Jacket", Description = "Winter collection", Price = 89.99M, SKU = "PROD007", CategoryId = 2 },
    new Product { Name = "Sneakers Classic", Description = "Unisex running shoes", Price = 69.99M, SKU = "PROD008", CategoryId = 2 },
    new Product { Name = "Baseball Cap", Description = "Adjustable size", Price = 19.99M, SKU = "PROD009", CategoryId = 2 },
    new Product { Name = "Leather Belt", Description = "Genuine leather", Price = 24.99M, SKU = "PROD010", CategoryId = 2 },

    new Product { Name = "Blender 500W", Description = "Multi-speed kitchen blender", Price = 59.99M, SKU = "PROD011", CategoryId = 3 },
    new Product { Name = "Air Fryer", Description = "Healthy oil-free cooking", Price = 129.99M, SKU = "PROD012", CategoryId = 3 },
    new Product { Name = "Microwave Oven", Description = "Compact size", Price = 199.99M, SKU = "PROD013", CategoryId = 3 },
    new Product { Name = "Electric Kettle", Description = "Stainless steel", Price = 39.99M, SKU = "PROD014", CategoryId = 3 },
    new Product { Name = "Dinnerware Set", Description = "16-piece ceramic set", Price = 79.99M, SKU = "PROD015", CategoryId = 3 },

    new Product { Name = "Gaming Mouse", Description = "High precision gaming mouse", Price = 59.99M, SKU = "PROD016", CategoryId = 1 },
    new Product { Name = "Mechanical Keyboard", Description = "Tactile keys", Price = 89.99M, SKU = "PROD017", CategoryId = 1 },
    new Product { Name = "VR Headset", Description = "Immersive virtual reality", Price = 399.99M, SKU = "PROD018", CategoryId = 1 },

    new Product { Name = "Men's Hoodie", Description = "Warm and stylish", Price = 49.99M, SKU = "PROD019", CategoryId = 2 },
    new Product { Name = "Curtain Set", Description = "Blackout curtains 2 panels", Price = 69.99M, SKU = "PROD020", CategoryId = 3 }

            };
        }
    }
}
