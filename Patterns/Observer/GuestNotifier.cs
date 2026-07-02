using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;

namespace HotelReservationSystem.Patterns.Observer;

public class GuestNotifier : IReservationObserver
{
    public void Update(Reservation reservation, ReservationStatus previousStatus, ReservationStatus newStatus)
    {
        Console.WriteLine($"[Huesped] Estimada(o) {reservation.GuestName}, su reserva {reservation.Id} cambio de {previousStatus} a {newStatus}.");
    }
}