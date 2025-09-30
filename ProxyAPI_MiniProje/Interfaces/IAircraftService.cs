using ProxyAPI_MiniProje.DTOs;
using ProxyAPI_MiniProje.Models;

namespace ProxyAPI_MiniProje.Interfaces
{
    public interface IAircraftService
    {
        IEnumerable<Aircraft> GetAll();
        Aircraft? GetById(int id);
        Aircraft Add(AircraftCreateDto dto);
        Aircraft? Update(int id, AircraftUpdateDto dto);
        bool Delete(int id);
    }
}

