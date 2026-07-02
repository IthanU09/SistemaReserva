using HotelReservationSystem.Interfaces;

namespace HotelReservationSystem.Patterns.Strategy;

public class HolidaySeasonPricing : IPricingStrategy
{
    private const decimal HolidayFactor = 2.0m;
    private const decimal SpecialServicesFee = 30m;

    public decimal Calculate(decimal basePrice, int nights)
    {
        decimal totalPrice = (basePrice * HolidayFactor + SpecialServicesFee) * nights;
        Console.WriteLine($"[Estrategia Feriado] (Base ${basePrice:F2} x {HolidayFactor} + ${SpecialServicesFee:F2}) x {nights} noches = ${totalPrice:F2}.");
        return totalPrice;
    }
}
