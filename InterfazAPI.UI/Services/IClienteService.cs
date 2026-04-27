using ProyectoAPINoSQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InterfazAPI.UI.Services
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteModel>> GetAllClientes();
        Task<ClienteModel> GetClienteDetails(string id);
        Task SaveCliente(ClienteModel cliente);
        Task DeleteCliente(string id);
    }
}
