using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using ProyectoAPINoSQL.Model;

namespace ProyectoAPINoSQL.Repositories
{
    public class OpinionCollection : IOpinionCollection
    {

        internal MongoDB _repository = new MongoDB();
        private IMongoCollection<OpinionModel> Collection;

        public OpinionCollection()
        {
            Collection = _repository.db.GetCollection<OpinionModel>("Opinion");
        }

        public async Task DeleteOpinion(string id)
        {
            var filtro = Builders<OpinionModel>.Filter.Eq(s => s.id, id);
            await Collection.DeleteOneAsync(filtro);
        }

        public async Task<List<OpinionModel>> GetAllOpinion()
        {
            return await Collection.FindAsync(new BsonDocument()).Result.ToListAsync();
        }

        public async Task<OpinionModel> GetOpinionById(string id)
        {
            return await Collection.FindAsync(new BsonDocument { { "_id", new ObjectId(id) } }).Result.FirstAsync();
        }

        public async Task InsertOpinion(OpinionModel opinion)
        {
            await Collection.InsertOneAsync(opinion);
        }

        public async Task UpdateOpinion(OpinionModel opinion)
        {
            var filtro = Builders<OpinionModel>.Filter.Eq(s => s.id, opinion.id);
            await Collection.ReplaceOneAsync(filtro, opinion);
        }
    }
}
