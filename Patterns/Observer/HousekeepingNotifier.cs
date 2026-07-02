using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;

namespace HotelReservationSystem.Patterns.Observer;

public class HousekeepingNotifier : IReservationObserver
{
    public void Update(Reservation reservation, ReservationStatus previousStatus, ReservationStatus newStatus)
    {
        Console.WriteLine($"[Housekeeping] Habitacion {reservation.RoomNumber} de la reserva {reservation.Id} paso de {previousStatus} a {newStatus}.");
    }
}