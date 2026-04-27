using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using ProyectoAPINoSQL.Model;

namespace ProyectoAPINoSQL.Repositories
{
    public class AvionCollection: IAvionCollection
    {
        internal MongoDB _repository = new MongoDB();
        private IMongoCollection<AvionModel> Collection;

        public AvionCollection()
        {
            Collection = _repository.db.GetCollection<AvionModel>("Avion");
        }

        public async Task DeleteAvion(string id)
        {
            var filtro = Builders<AvionModel>.Filter.Eq(s => s.id, id);//new ObjectId(id) esto antes le haciamos la conversion.. ya no es necesario debido a que el servidor se ocupara de esa conversion
            await Collection.DeleteOneAsync(filtro);
        }

        public async Task<List<AvionModel>> GetAllAvion()
        {
            return await Collection.FindAsync(new BsonDocument()).Result.ToListAsync();
        }

        public async Task<AvionModel> GetAvionById(string id)
        {
            return await Collection.FindAsync(new BsonDocument { { "_id", new ObjectId(id) } }).Result.FirstAsync();
        }

        public async Task InsertAvion(AvionModel avion)
        {
            await Collection.InsertOneAsync(avion);
        }

        public async Task UpdateAvion(AvionModel avion)
        {
            var filtro = Builders<AvionModel>.Filter.Eq(s => s.id, avion.id);
            await Collection.ReplaceOneAsync(filtro, avion);
        }

    }
}
