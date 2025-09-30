using ProxyAPI_MiniProje.Models;

namespace ProxyAPI_MiniProje.Interfaces
{
    public interface IAircraftRepository
    {
        IEnumerable<Aircraft> GetAll();
        Aircraft? GetById(int id);
        Aircraft Add(Aircraft aircraft);
        Aircraft? Update(int id, Aircraft aircraft);
        bool Delete(int id);
    }
}
