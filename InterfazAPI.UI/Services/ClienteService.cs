using ProyectoAPINoSQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InterfazAPI.UI.Services
{
    public class ClienteService : IClienteService
    {
        private readonly HttpClient _hhtpClient;
        public ClienteService(HttpClient httpClient)
        {
            _hhtpClient = httpClient;
        }
        public async Task DeleteCliente(string id)
        {
            await _hhtpClient.DeleteAsync($"api/Cliente/{id}");
        }

        public async Task<IEnumerable<ClienteModel>> GetAllClientes()
        {
            return await JsonSerializer.DeserializeAsync<IEnumerable<ClienteModel>>
            (await _hhtpClient.GetStreamAsync($"api/Cliente"),
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
        }

        public async Task<ClienteModel> GetClienteDetails(string id)
        {
            return await JsonSerializer.DeserializeAsync<ClienteModel>
            (await _hhtpClient.GetStreamAsync($"api/Cliente/{id}"),
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
        }

        public async Task SaveCliente(ClienteModel cliente)
        {
            var ClienteJson = new StringContent(JsonSerializer.Serialize(cliente),
                Encoding.UTF8, "application/json");

            if (string.IsNullOrEmpty(cliente.id))
            {
                await _hhtpClient.PostAsync("api/Cliente", ClienteJson);
            }
            else
            {
                await _hhtpClient.PutAsync($"api/Cliente/{cliente.id}", ClienteJson);
            }
        }
    }
}
