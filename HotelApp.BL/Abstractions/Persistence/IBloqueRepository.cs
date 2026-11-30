using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApp.BL.Domain;
using HotelApp.BL.Abstractions.Persistence;

namespace HotelApp.BL.Abstractions.Persistence
{
    public interface IBloqueRepository : IBaseRepository<Bloque>
    {
        Task<List<Bloque>> GetAllConHotelAsync();
        Task<bool> ExisteNombreEnHotelAsync(int hotelId, string nombre, int? excluirId = null);
    }
}