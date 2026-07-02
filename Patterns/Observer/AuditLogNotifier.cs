using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;

namespace HotelReservationSystem.Patterns.Observer;

public class AuditLogNotifier : IReservationObserver
{
    public void Update(Reservation reservation, ReservationStatus previousStatus, ReservationStatus newStatus)
    {
        Console.WriteLine($"[Audit] {DateTime.Now:yyyy-MM-dd HH:mm:ss} | Reserva {reservation.Id} | Estado anterior: {previousStatus} | Nuevo estado: {newStatus}.");
    }
}