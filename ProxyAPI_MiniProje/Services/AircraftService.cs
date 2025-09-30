using ProxyAPI_MiniProje.DTOs;
using ProxyAPI_MiniProje.Interfaces;
using ProxyAPI_MiniProje.Models;

namespace ProxyAPI_MiniProje.Services
{
    public class AircraftService : IAircraftService
    {
        private readonly IAircraftRepository _repo;

        public AircraftService(IAircraftRepository repo) => _repo = repo;

        public IEnumerable<Aircraft> GetAll() => _repo.GetAll();

        public Aircraft? GetById(int id) => _repo.GetById(id);

        public Aircraft Add(AircraftCreateDto dto)
        {
            var entity = new Aircraft
            {
                Model = dto.Model.Trim(),
                Capacity = dto.Capacity,
                Airline = dto.Airline.Trim()
            };
            return _repo.Add(entity);
        }

        public Aircraft? Update(int id, AircraftUpdateDto dto)
        {
            var entity = new Aircraft
            {
                Id = id,
                Model = dto.Model.Trim(),
                Capacity = dto.Capacity,
                Airline = dto.Airline.Trim()
            };
            return _repo.Update(id, entity);
        }

        public bool Delete(int id) => _repo.Delete(id);
    }
}

