using ProyectoAPINoSQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InterfazAPI.UI.Services
{
    public interface IAvionService
    {
        Task<IEnumerable<AvionModel>> GetAllAviones();
        Task<AvionModel> GetAvionDetails(string id);
        Task SaveAvion(AvionModel avion);
        Task DeleteAvion(string id);
    }
}
