using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Domain.Entities.Products
{
    public class CustomerBasket
        {
            public string Id { get; set; }
            public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
        }

        public class BasketItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string PictureUrl { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }
    
}
