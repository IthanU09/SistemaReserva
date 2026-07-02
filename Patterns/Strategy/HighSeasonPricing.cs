using HotelReservationSystem.Interfaces;

namespace HotelReservationSystem.Patterns.Strategy;

public class HighSeasonPricing : IPricingStrategy
{
    private const decimal SurchargeFactor = 1.5m;

    public decimal Calculate(decimal basePrice, int nights)
    {
        decimal totalPrice = basePrice * SurchargeFactor * nights;
        Console.WriteLine($"[Estrategia Temporada Alta] Base ${basePrice:F2} x {SurchargeFactor} x {nights} noches = ${totalPrice:F2}.");
        return totalPrice;
    }
}