using System;
using System.Threading.Tasks;
using joidelivery.domain.Interfaces.Repositories;
using joidelivery.domain.DomainModels.Orders;
using joidelivery.domain.Models;
using JoiDelivery.Interfaces;

namespace JoiDelivery.Services.CartAppService
{

    public class GroceryCartService : CartBaseService<GroceryProduct>, IGroceryCartService
    {

        public GroceryCartService(IProductRepository<GroceryProduct> groceryRepo, ICartRepository cartRepository) 
            : base(groceryRepo, cartRepository)
        {
        }

    }
}
