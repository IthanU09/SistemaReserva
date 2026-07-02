using HotelReservationSystem.Interfaces;

namespace HotelReservationSystem.Patterns.Strategy;

public class LowSeasonPricing : IPricingStrategy
{
    private const decimal DiscountFactor = 0.8m;

    public decimal Calculate(decimal basePrice, int nights)
    {
        decimal totalPrice = basePrice * DiscountFactor * nights;
        Console.WriteLine($"[Estrategia Temporada Baja] Base ${basePrice:F2} x {DiscountFactor} x {nights} noches = ${totalPrice:F2}.");
        return totalPrice;
    }
}