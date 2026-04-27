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
    public class AvionService : IAvionService
    {
        private readonly HttpClient _hhtpClient;//por medio de esta clase se realizan los http request que se hacen al api
        public AvionService(HttpClient httpClient)//en el contructor asignamos el valor para poder utilizarlo.
        {
            _hhtpClient = httpClient;
            //esto agiliza el proceso con los metodos que ofrece la clase
        }

        public async Task DeleteAvion(string id)
        {
            await _hhtpClient.DeleteAsync($"api/Avion/{id}");
        }

        public async Task<IEnumerable<AvionModel>> GetAllAviones()
        {
            //deserializamos la respuesta del get en una lista de Aviones...
            return await JsonSerializer.DeserializeAsync<IEnumerable<AvionModel>>
            (await _hhtpClient.GetStreamAsync($"api/Avion"),
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
        }

        public async Task<AvionModel> GetAvionDetails(string id)
        {
            //solo cambia la URL, es muy parecido al metodo de arriba
            return await JsonSerializer.DeserializeAsync<AvionModel>
            (await _hhtpClient.GetStreamAsync($"api/Avion/{id}"),
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
        }

        public async Task SaveAvion(AvionModel avion)
        {
            //aqui hay que serializar el objeto asi por decirlo debido a que debo de enviarlo en formato JSON
            var AvionJson = new StringContent(JsonSerializer.Serialize(avion),
                Encoding.UTF8, "application/json");

            if (string.IsNullOrEmpty(avion.id))//esto lo que hace es ponerme la condicion para saber si es un create o un update, si el id esta vacio es un create y sino es un update
            {
                await _hhtpClient.PostAsync("api/Avion", AvionJson);
            }
            else
            {
                await _hhtpClient.PutAsync($"api/Avion/{avion.id}", AvionJson);
            }
               
        }
    }
}
