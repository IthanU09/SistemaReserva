using HotelReservationSystem.Models;

namespace HotelReservationSystem.Interfaces;

public interface IReservationRepository
{
    void Save(Reservation reservation);
    Reservation? GetById(string id);
    List<Reservation> GetAll();
    bool UpdateStatus(string id, ReservationStatus newStatus);
}