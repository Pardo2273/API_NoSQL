using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAPINoSQL.Repositories
{
    public class MongoDB
    {
        public MongoClient client;

        public IMongoDatabase db;

        public MongoDB()
        {
            client = new MongoClient("string conection MongoDB");
            db = client.GetDatabase("name DB");
        }
    }
}
