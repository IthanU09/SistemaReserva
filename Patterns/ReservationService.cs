using HotelReservationSystem.Interfaces;
using HotelReservationSystem.Models;
using HotelReservationSystem.Patterns.Factory;
using HotelReservationSystem.Patterns.Strategy;

namespace HotelReservationSystem.Patterns;

public class ReservationService
{
    private readonly IReservationRepository _repository;
    private readonly List<IReservationObserver> _observers;

    public ReservationService(IReservationRepository repository)
    {
        _repository = repository;
        _observers = new List<IReservationObserver>();
    }

    public void Subscribe(IReservationObserver observer)
    {
        if (_observers.Contains(observer))
        {
            Console.WriteLine($"[Servicio] {observer.GetType().Name} ya estaba suscrito.");
            return;
        }
        _observers.Add(observer);
        Console.WriteLine($"[Servicio] Se suscribio {observer.GetType().Name} correctamente.");
    }

    public void Unsubscribe(IReservationObserver observer)
    {
        if (_observers.Remove(observer))
        {
            Console.WriteLine($"[Servicio] Se desuscribio {observer.GetType().Name} correctamente.");
        }
        else
        {
            Console.WriteLine($"[Servicio] {observer.GetType().Name} no estaba suscrito.");
        }
    }

    public Reservation CreateReservation(string id, string guestName, string roomType, int roomNumber, int nights, string season)
    {
        Reservation reservation = ReservationFactory.CreateRoom(roomType, id, guestName, roomNumber, nights);
        reservation.Season = season.Trim();
        IPricingStrategy pricingStrategy = CreatePricingStrategy(season);
        reservation.TotalPrice = pricingStrategy.Calculate(reservation.BasePrice, reservation.Nights);
        _repository.Save(reservation);
        Console.WriteLine($"[Servicio] Reserva {reservation.Id} creada para {reservation.GuestName}.");
        return reservation;
    }

    public bool UpdateStatus(string id, ReservationStatus newStatus)
    {
        Reservation? reservation = _repository.GetById(id);
        if (reservation == null)
        {
            Console.WriteLine($"[Servicio] No se encontro la reserva {id}.");
            return false;
        }
        ReservationStatus previousStatus = reservation.Status;
        bool updated = _repository.UpdateStatus(id, newStatus);
        if (!updated)
        {
            return false;
        }
        NotifyObservers(reservation, previousStatus, newStatus);
        return true;
    }

    public List<Reservation> GetAllReservations()
    {
        return _repository.GetAll();
    }

    public void PrintReservationSummary(Reservation reservation)
    {
        Console.WriteLine($"[Resumen] Reserva {reservation.Id}");
        Console.WriteLine($"Huesped: {reservation.GuestName}");
        Console.WriteLine($"Habitacion: {reservation.RoomType} #{reservation.RoomNumber}");
        Console.WriteLine($"Servicios incluidos: {reservation.ServicesIncluded}");
        Console.WriteLine($"Precio base por noche: ${reservation.BasePrice:F2}");
        Console.WriteLine($"Noches: {reservation.Nights}");
        Console.WriteLine($"Temporada: {reservation.Season}");
        Console.WriteLine($"Precio total: ${reservation.TotalPrice:F2}");
        Console.WriteLine($"Estado actual: {reservation.Status}");
        Console.WriteLine($"Creada el: {reservation.CreatedAt:yyyy-MM-dd HH:mm:ss}");
    }

    public void PrintAllReservationsSummary()
    {
        foreach (Reservation reservation in _repository.GetAll())
        {
            PrintReservationSummary(reservation);
            Console.WriteLine("--------------------------------------------------");
        }
    }

    private static IPricingStrategy CreatePricingStrategy(string season)
    {
        return season.Trim().ToLowerInvariant() switch
        {
            "baja" => new LowSeasonPricing(),
            "alta" => new HighSeasonPricing(),
            "feriado" => new HolidaySeasonPricing(),
            _ => throw new ArgumentException("Temporada no valida")
        };
    }

    private void NotifyObservers(Reservation reservation, ReservationStatus previousStatus, ReservationStatus newStatus)
    {
        foreach (IReservationObserver observer in _observers)
        {
            observer.Update(reservation, previousStatus, newStatus);
        }
    }
}