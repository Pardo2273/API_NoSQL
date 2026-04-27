using ProyectoAPINoSQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAPINoSQL.Repositories
{
    public interface IAvionCollection
    {
        Task InsertAvion(AvionModel avion);
        Task UpdateAvion(AvionModel avion);
        Task DeleteAvion(string id);

        Task<List<AvionModel>> GetAllAvion();
        Task<AvionModel> GetAvionById(string id);
    }
}
