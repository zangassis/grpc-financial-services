namespace OrdersApi.Models;

public record CreateOrderRequest(
    int ItemCount,
    bool IsFirstTimeCustomer,
    string LoyaltyTier,
    long BasePriceCents);