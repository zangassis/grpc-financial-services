using DiscountService;
using Microsoft.AspNetCore.Mvc;
using OrdersApi.Models;

namespace OrdersApi.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly DiscountEngine.DiscountEngineClient _client;

    public OrdersController(
        DiscountEngine.DiscountEngineClient client)
    {
        _client = client;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var grpcRequest = new DiscountRequest
        {
            ItemCount = request.ItemCount,
            IsFirstTimeCustomer = request.IsFirstTimeCustomer,
            LoyaltyTier = request.LoyaltyTier,
            BasePriceCents = request.BasePriceCents
        };

        var discountResponse = await _client.CalculateDiscountAsync(grpcRequest, cancellationToken: cancellationToken);

        return Ok(new
        {
            OriginalPriceCents = request.BasePriceCents,
            DiscountPercentage = discountResponse.DiscountBasisPoints / 100m,
            FinalPriceCents = discountResponse.FinalPriceCents,
            AppliedRules = discountResponse.AppliedRules
        });
    }
}