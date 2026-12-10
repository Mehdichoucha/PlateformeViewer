using System;
using System.IO;
using System.Text;
using AtelierCSharp.Models;
using AtelierCSharp.Services;
using Newtonsoft.Json;

namespace AtelierCSharp
{
    // Partie spécifique à la console : à remplacer par un MonoBehaviour dans Unity
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string path = Path.Combine(AppContext.BaseDirectory, "Data", "mock.json");

            RoomResponse data;
            try
            {
                data = MockLoader.LoadFromFile(path);
            }
            catch (Exception e) when (e is FileNotFoundException || e is JsonException)
            {
                Console.WriteLine("Erreur de lecture du mock : " + e.Message);
                return;
            }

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