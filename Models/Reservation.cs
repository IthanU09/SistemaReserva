namespace HotelReservationSystem.Models;

public enum ReservationStatus
{
    Pending,
    Confirmed,
    CheckedIn,
    CheckedOut,
    Cancelled
}

public class Reservation
{
    public string Id { get; set; }
    public string GuestName { get; set; }
    public string RoomType { get; set; }
    public int RoomNumber { get; set; }
    public decimal BasePrice { get; set; }
    public int Nights { get; set; }
    public string Season { get; set; }
    public string ServicesIncluded { get; set; }
    public decimal TotalPrice { get; set; }
    public ReservationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public Reservation()
    {
        Id = string.Empty;
        GuestName = string.Empty;
        RoomType = string.Empty;
        Season = string.Empty;
        ServicesIncluded = string.Empty;
        Status = ReservationStatus.Pending;
        CreatedAt = DateTime.Now;
    }
}