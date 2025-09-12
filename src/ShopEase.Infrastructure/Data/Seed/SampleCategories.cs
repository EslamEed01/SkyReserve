using ShopEase.Domain.Entities;

namespace ShopEase.Infrastructure.Data.Seed
{
    public class SampleCategories

    {
        public static List<Category> Get()
        {
            return new List<Category>
        {
              new Category { CategoryId = 1, CategoryName = "Electronics", Description = "Devices and gadgets" },
                new Category { CategoryId = 2, CategoryName = "Computers", Description = "Laptops, desktops, and accessories" },
                new Category { CategoryId = 3, CategoryName = "Smartphones", Description = "Mobile phones and accessories" },
                new Category { CategoryId = 4, CategoryName = "Wearables", Description = "Smartwatches, fitness bands" },
                new Category { CategoryId = 5, CategoryName = "Home Appliances", Description = "TVs, air conditioners, and kitchen gadgets" },
                new Category { CategoryId = 6, CategoryName = "Audio", Description = "Speakers, headphones, soundbars" },
                new Category { CategoryId = 7, CategoryName = "Gaming", Description = "Consoles, controllers, and accessories" },
                new Category { CategoryId = 8, CategoryName = "Office Equipment", Description = "Printers, scanners, routers" },
                new Category { CategoryId = 9, CategoryName = "Photography", Description = "Cameras, tripods, and lenses" },
                new Category { CategoryId = 10, CategoryName = "Software", Description = "Operating systems and apps" }
        };
        }
    }
}
