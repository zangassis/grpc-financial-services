using DiscountService;
using Grpc.Core;

namespace DiscountService.Services;

public class DiscountEngineService: DiscountEngine.DiscountEngineBase
{
    private readonly ILogger<DiscountEngineService> _logger;

    public DiscountEngineService(ILogger<DiscountEngineService> logger)
    {
        _logger = logger;
    }

    public override Task<DiscountResponse> CalculateDiscount(DiscountRequest request, ServerCallContext context)
    {
        var discountBasisPoints = 0;
        var appliedRules = new List<string>();

        if (request.ItemCount >= 10)
        {
            discountBasisPoints += 1500;
            appliedRules.Add("VOLUME_10");
        }

        if (request.IsFirstTimeCustomer)
        {
            discountBasisPoints += 2000;
            appliedRules.Add("FIRST_TIME");
        }

        var loyaltyDiscount = request.LoyaltyTier switch
        {
            "Gold" => 1000,
            "Platinum" => 1500,
            _ => 0
        };

        if (loyaltyDiscount > 0)
        {
            discountBasisPoints += loyaltyDiscount;
            appliedRules.Add($"TIER_{request.LoyaltyTier.ToUpperInvariant()}");
        }

        discountBasisPoints = Math.Min(discountBasisPoints, 5000);

        var finalPriceCents = (long)Math.Round(request.BasePriceCents * (10000 - discountBasisPoints) / 10000m, 
            MidpointRounding.AwayFromZero);

        _logger.LogInformation("Calculated discount of {DiscountBasisPoints} basis points", discountBasisPoints);

        var response = new DiscountResponse
        {
            DiscountBasisPoints = discountBasisPoints,
            FinalPriceCents = finalPriceCents
        };

        response.AppliedRules.AddRange(appliedRules);

        return Task.FromResult(response);
    }
}