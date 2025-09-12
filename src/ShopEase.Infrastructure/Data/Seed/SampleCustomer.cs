using ShopEase.Domain.Entities;

namespace ShopEase.Infrastructure.Data.Seed
{
    public class SampleCustomer
    {

        public static List<Customer> Get()
        {
            return new List<Customer>
        {
            new Customer { CustomerId = 1, FirstName = "Ahmed", LastName = "Ali", Address = "123 Nile St, Cairo", PhoneNumber = "01010000001", UserId = "966b3efb-037c-4060-867b-446565c142c6" },
            new Customer { CustomerId = 2, FirstName = "Sara", LastName = "Hassan", Address = "456 Tahrir Sq, Cairo", PhoneNumber = "01010000002", UserId = "2aa27199-3e77-4028-8e58-34da426f76ed" },
            new Customer { CustomerId = 3, FirstName = "Mohamed", LastName = "Youssef", Address = "789 Zamalek, Giza", PhoneNumber = "01010000003", UserId = "450e3711-ccd3-4229-8cdc-d33f77503f32" },
            new Customer { CustomerId = 4, FirstName = "Laila", LastName = "Mostafa", Address = "321 Maadi, Cairo", PhoneNumber = "01010000004", UserId = "b1c27574-8943-415c-a0b9-0489e77840cf" },
            new Customer { CustomerId = 5, FirstName = "Omar", LastName = "Fathy", Address = "654 Heliopolis, Cairo", PhoneNumber = "01010000005", UserId = "2c354c20-ede9-444a-95bf-40ea7bffc680" },
            new Customer { CustomerId = 6, FirstName = "Mona", LastName = "Said", Address = "987 Nasr City, Cairo", PhoneNumber = "01010000006", UserId = "a8ad00fa-af0b-4f9b-a109-2aad1461d30a" },
            new Customer { CustomerId = 7, FirstName = "Nour", LastName = "Adel", Address = "753 New Cairo, Cairo", PhoneNumber = "01010000008", UserId = "d953419f-543d-4629-ac13-5066e25fd98b" },
            new Customer { CustomerId = 8, FirstName = "Kareem", LastName = "Ibrahim", Address = "852 Mokattam, Cairo", PhoneNumber = "01010000009", UserId = "cfd67e5c-d75b-4e37-979a-3a48bc95cba2" },

        };
        }
    }
}
