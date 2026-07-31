using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Application.Contracts
{
    
    using E_Commerece_Domain.Entities.Products;
    
        public interface IBasketRepository
        {
            Task<CustomerBasket?> GetBasketAsync(string basketId);
            Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket);
            Task<bool> DeleteBasketAsync(string basketId);
        }
    
}
