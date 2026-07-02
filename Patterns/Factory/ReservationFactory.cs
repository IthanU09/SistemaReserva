using HotelReservationSystem.Models;

namespace HotelReservationSystem.Patterns.Factory;

public static class ReservationFactory
{
    public static Reservation CreateRoom(string type, string id, string guestName, int roomNumber, int nights)
    {
        string normalizedType = type.Trim().ToLowerInvariant();
        decimal basePrice = normalizedType switch
        {
            "simple" => 50m,
            "double" => 90m,
            "suite" => 200m,
            _ => throw new ArgumentException("Tipo de habitación inválido")
        };
        string roomType = normalizedType switch
        {
            "simple" => "Simple",
            "double" => "Double",
            "suite" => "Suite",
            _ => throw new ArgumentException("Tipo de habitación inválido")
        };
        string servicesIncluded = normalizedType switch
        {
            "simple" => "Sin servicios adicionales",
            "double" => "Desayuno incluido",
            "suite" => "Desayuno, spa y minibar incluidos",
            _ => throw new ArgumentException("Tipo de habitación inválido")
        };
        Reservation reservation = new Reservation
        {
            Id = id,
            GuestName = guestName,
            RoomType = roomType,
            RoomNumber = roomNumber,
            BasePrice = basePrice,
            Nights = nights,
            ServicesIncluded = servicesIncluded
        };
        Console.WriteLine($"[Fabrica] Se creo la habitacion {roomType.ToLowerInvariant()} para {guestName} con tarifa base de ${basePrice:F2} por noche.");
        return reservation;
    }
}