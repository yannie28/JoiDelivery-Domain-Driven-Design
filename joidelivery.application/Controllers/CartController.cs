using JoiDelivery.Dtos;
using JoiDelivery.Interfaces;
using JoiDelivery.Models;
using JoiDelivery.Services;
using Microsoft.AspNetCore.Mvc;

namespace JoiDelivery.Controllers;

[ApiController]
[Route("[controller]")]
public class CartController(CartService cartService, IGroceryCartService groceryCartService) : ControllerBase
{
    [HttpPost("product")]
    public ActionResult<CartProductInfo> AddProductToCart([FromBody] AddProductRequest addProductRequest)
    {
        var result = cartService.AddProductToCartForUser(addProductRequest);
        
        return Ok(result);
    }

    [HttpPost("product_v2")]
    public async Task<ActionResult> AddProductToCart_v2()
    {
        // await the async service call and return an appropriate response
        await groceryCartService.AddToCartAsync(Guid.Parse("55555555-5555-5555-5555-555555555555"), Guid.Parse("33333333-3333-3333-3333-333333333333"), 2);

        return NoContent();
    }

    [HttpGet("view")]
    public ActionResult<Cart> ViewCart([FromQuery(Name = "userId")] string userId)
    {
        var cart = cartService.GetCartForUser(userId);
        
        return Ok(cart);
    }
}
