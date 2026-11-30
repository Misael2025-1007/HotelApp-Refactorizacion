using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotelApp.BL.Domain;
using HotelApp.BL.Abstractions.Persistence;

namespace HotelApp.BL.Abstractions.Persistence
{
    public interface IHabitacionRepository : IBaseRepository<Habitacion>
    {
        Task<List<Habitacion>> GetAllConDetalleAsync();
        Task<bool> ExisteNumeroEnHotelAsync(int hotelId, string numero, int? excluirId = null);
    }
}