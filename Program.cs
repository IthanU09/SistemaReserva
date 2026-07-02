using HotelReservationSystem.Models;
using HotelReservationSystem.Patterns;
using HotelReservationSystem.Patterns.Observer;
using HotelReservationSystem.Patterns.Repository;

Console.WriteLine("==================================================================");
Console.WriteLine("           SISTEMA DE RESERVAS DEL HOTEL - DEMOSTRACION");
Console.WriteLine("==================================================================");

ReservationRepository repository = new ReservationRepository();
ReservationService service = new ReservationService(repository);
GuestNotifier guestNotifier = new GuestNotifier();
HousekeepingNotifier housekeepingNotifier = new HousekeepingNotifier();
AuditLogNotifier auditLogNotifier = new AuditLogNotifier();

service.Subscribe(guestNotifier);
service.Subscribe(housekeepingNotifier);
service.Subscribe(auditLogNotifier);

Console.WriteLine("\nCREANDO RESERVAS CON LA FABRICA Y LAS ESTRATEGIAS DE PRECIO...\n");
Reservation reservation1 = service.CreateReservation("RES-001", "Laura Gomez", "simple", 101, 3, "baja");
Reservation reservation2 = service.CreateReservation("RES-002", "Pedro Salas", "double", 202, 2, "alta");
Reservation reservation3 = service.CreateReservation("RES-003", "Carmen Ruiz", "suite", 303, 5, "feriado");

Console.WriteLine("\nREALIZANDO CAMBIOS DE ESTADO...\n");
service.UpdateStatus("RES-001", ReservationStatus.Confirmed);
service.UpdateStatus("RES-001", ReservationStatus.CheckedIn);
service.UpdateStatus("RES-002", ReservationStatus.Cancelled);

Console.WriteLine("\nDESUSCRIBIENDO A HOUSEKEEPINGNOTIFIER DEL SISTEMA...\n");
service.Unsubscribe(housekeepingNotifier);

Console.WriteLine("\nCAMBIANDO EL ESTADO DE RES-003 A CONFIRMED PARA VERIFICAR LA DESUSCRIPCION...\n");
service.UpdateStatus("RES-003", ReservationStatus.Confirmed);

Console.WriteLine("\nRESUMEN FINAL DE LAS RESERVAS...\n");
service.PrintAllReservationsSummary();

Console.WriteLine("==================================================================");
Console.WriteLine("                     FIN DE LA DEMOSTRACION");
Console.WriteLine("==================================================================");
