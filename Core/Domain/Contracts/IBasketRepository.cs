using Domain.Entities.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IBasketRepository
    {
        //Get basket by id
        Task<CustomerBasket?> GetBasketAsync(string Id);
        //Create or update basket
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeTolive = null);
        //Delete basket by id
        Task<bool> DeleteBasketAsync(string Id);

    }
}
