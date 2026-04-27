using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoAPINoSQL.Model
{
    public class ClienteModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string id { get; set; }
        public string Nombre { get; set; }
        public string Edad { get; set; }
        public string EstadoCivil { get; set; }
        public string Genero { get; set; }
    }
}
