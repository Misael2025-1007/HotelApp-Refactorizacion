using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApp.BL.Domain;
using HotelApp.BL.Abstractions.Persistence;

namespace HotelApp.BL.Abstractions.Persistence
{
    public interface IPisoRepository : IBaseRepository<Piso>
    {
        Task<List<Piso>> GetAllConDetalleAsync();
        Task<bool> ExisteNumeroActivoAsync(int hotelId, int numero, int? excluirId = null);
    }
}
