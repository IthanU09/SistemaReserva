using HotelReservationSystem.Models;

namespace HotelReservationSystem.Interfaces;

public interface IReservationObserver
{
    void Update(Reservation reservation, ReservationStatus previousStatus, ReservationStatus newStatus);
}