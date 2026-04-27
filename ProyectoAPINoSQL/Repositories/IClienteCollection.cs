using ProyectoAPINoSQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAPINoSQL.Repositories
{
    public interface IClienteCollection
    {
        Task InsertCliente(ClienteModel cliente);
        Task UpdateCliente(ClienteModel cliente);
        Task DeleteCliente(string id);

        Task<List<ClienteModel>> GetAllCliente();
        Task<ClienteModel> GetClienteById(string id);
    }
}
