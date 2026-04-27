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
    public class OpinionService : IOpinionService
    {
        private readonly HttpClient _hhtpClient;
        public OpinionService(HttpClient httpClient)
        {
            _hhtpClient = httpClient;
        }
        public async Task DeleteOpinion(string id)
        {
            await _hhtpClient.DeleteAsync($"api/Opinion/{id}");
        }

        public async Task<IEnumerable<OpinionModel>> GetAllOpiniones()
        {
            return await JsonSerializer.DeserializeAsync<IEnumerable<OpinionModel>>
            (await _hhtpClient.GetStreamAsync($"api/Opinion"),
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
        }

        public async Task<OpinionModel> GetOpinionDetails(string id)
        {
            return await JsonSerializer.DeserializeAsync<OpinionModel>
            (await _hhtpClient.GetStreamAsync($"api/Opinion/{id}"),
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
        }

        public async Task SaveOpinion(OpinionModel opinion)
        {
            var OpinionJson = new StringContent(JsonSerializer.Serialize(opinion),
                Encoding.UTF8, "application/json");

            if (string.IsNullOrEmpty(opinion.id))
            {
                await _hhtpClient.PostAsync("api/Opinion", OpinionJson);
            }
            else
            {
                await _hhtpClient.PutAsync($"api/Opinion/{opinion.id}", OpinionJson);
            }
        }
    }
}
