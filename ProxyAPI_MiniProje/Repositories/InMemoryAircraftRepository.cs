using ProxyAPI_MiniProje.Interfaces;
using ProxyAPI_MiniProje.Models;

namespace ProxyAPI_MiniProje.Repositories
{
    public class InMemoryAircraftRepository : IAircraftRepository
    {
        // Demo için bellek içi liste
        private readonly List<Aircraft> _db = new()
    {
        new() { Id = 1, Model = "Airbus A320", Capacity = 180, Airline = "THY" },
        new() { Id = 2, Model = "Boeing 737",  Capacity = 160, Airline = "Pegasus" },
        new() { Id = 3, Model = "Boeing 777",  Capacity = 396, Airline = "Emirates" }
    };

        public IEnumerable<Aircraft> GetAll() => _db;

        public Aircraft? GetById(int id) => _db.FirstOrDefault(x => x.Id == id);

        public Aircraft Add(Aircraft aircraft)
        {
            aircraft.Id = (_db.Count == 0 ? 1 : _db.Max(x => x.Id) + 1);
            _db.Add(aircraft);
            return aircraft;
        }

        public Aircraft? Update(int id, Aircraft aircraft)
        {
            var current = GetById(id);
            if (current is null) return null;

            current.Model = aircraft.Model;
            current.Capacity = aircraft.Capacity;
            current.Airline = aircraft.Airline;
            return current;
        }

        public bool Delete(int id)
        {
            var a = GetById(id);
            if (a is null) return false;
            _db.Remove(a);
            return true;
        }

    }
}
