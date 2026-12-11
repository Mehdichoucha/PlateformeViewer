using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using AtelierCSharp.Models;
using AtelierCSharp.Services;

namespace AtelierCSharp
{
    // A remplacer par un MonoBehaviour dans Unity
    public static class Program
    {
        // À remplir quand l'API sera disponible
        private const string ApiUrl = "";

        public static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string mockPath = Path.Combine(AppContext.BaseDirectory, "Data", "mock.json");

            var service = new RoomService(
                new ApiRoomDataSource(ApiUrl),
                new MockRoomDataSource(mockPath));
            service.Log = Console.WriteLine;

            try
            {
                await service.LoadAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine("Impossible de charger les données : " + e.Message);
                return;
            }

            Console.WriteLine($"Source des données : {service.Source} (chargées à {service.LoadedAt:HH:mm:ss})");
            Console.WriteLine();

            PrintRoom(service.Data);
        }

        private static void PrintRoom(RoomResponse data)
        {
            Room room = data.Room;

            Console.WriteLine($"=== {room.Name} ({room.Code}) ===");
            Console.WriteLine($"Type      : {room.Type}");
            Console.WriteLine($"Capacité  : {room.Capacity} places");
            Console.WriteLine($"Statut    : {(room.IsOccupied ? "Occupée" : "Libre")}");
            Console.WriteLine($"Mis à jour: {data.Timestamp.ToLocalTime():dd/MM/yyyy HH:mm}");
            Console.WriteLine();

            PrintEvent("En cours", room.CurrentEvent);
            PrintEvent("Suivant", room.NextEvent);

            Console.WriteLine("Planning du jour :");
            foreach (RoomEvent ev in room.ScheduleToday)
            {
                Console.WriteLine($"  {FormatHours(ev)}  {ev.Title} ({ev.Organizer})");
            }
        }

        private static void PrintEvent(string label, RoomEvent ev)
        {
            if (ev == null)
            {
                Console.WriteLine($"{label} : aucun");
            }
            else
            {
                Console.WriteLine($"{label} : {ev.Title}");
                Console.WriteLine($"  {FormatHours(ev)} — {ev.Organizer}");
            }
            Console.WriteLine();
        }

        private static string FormatHours(RoomEvent ev)
        {
            return $"{ev.Start.ToLocalTime():HH:mm}-{ev.End.ToLocalTime():HH:mm}";
        }
    }
}