namespace HotelReservationSystem.Interfaces;

public interface IPricingStrategy
{
    decimal Calculate(decimal basePrice, int nights);
}