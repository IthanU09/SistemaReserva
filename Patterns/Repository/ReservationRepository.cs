using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;

namespace HotelReservationSystem.Patterns.Repository;

public class ReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _reservations = new List<Reservation>();

    public void Save(Reservation reservation)
    {
        _reservations.Add(reservation);
        Console.WriteLine($"[Repositorio] Reserva {reservation.Id} guardada en memoria.");
    }

    public Reservation? GetById(string id)
    {
        return _reservations.FirstOrDefault(reservation => reservation.Id == id);
    }

    public List<Reservation> GetAll()
    {
        return _reservations.ToList();
    }

    public bool UpdateStatus(string id, ReservationStatus newStatus)
    {
        Reservation? reservation = GetById(id);
        if (reservation == null)
        {
            Console.WriteLine($"[Repositorio] No se encontro la reserva {id}.");
            return false;
        }
        ReservationStatus previousStatus = reservation.Status;
        reservation.Status = newStatus;
        Console.WriteLine($"[Repositorio] Reserva {id} actualizada de {previousStatus} a {newStatus}.");
        return true;
    }
}