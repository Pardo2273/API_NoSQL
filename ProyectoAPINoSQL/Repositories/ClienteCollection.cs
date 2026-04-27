using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProyectoAPINoSQL.Controllers;
using ProyectoAPINoSQL.Model;

namespace ProyectoAPINoSQL.Repositories
{
    public class ClienteCollection : IClienteCollection
    {
        internal MongoDB _repository = new MongoDB();
        private IMongoCollection<ClienteModel> Collection;

        public ClienteCollection()
        {
            Collection = _repository.db.GetCollection<ClienteModel>("Cliente");
        }

        public async Task DeleteCliente(string id)
        {
            var filtro = Builders<ClienteModel>.Filter.Eq(s => s.id, id);
            await Collection.DeleteOneAsync(filtro);
        }

        public async Task<List<ClienteModel>> GetAllCliente()
        {
            return await Collection.FindAsync(new BsonDocument()).Result.ToListAsync();
        }

        public async Task<ClienteModel> GetClienteById(string id)
        {
            return await Collection.FindAsync(new BsonDocument { { "_id", new ObjectId(id) } }).Result.FirstAsync();
        }

        public async Task InsertCliente(ClienteModel cliente)
        {
            await Collection.InsertOneAsync(cliente);
        }

        public async Task UpdateCliente(ClienteModel cliente)
        {
            var filtro = Builders<ClienteModel>.Filter.Eq(s => s.id, cliente.id);
            await Collection.ReplaceOneAsync(filtro, cliente);
        }
    }
}
