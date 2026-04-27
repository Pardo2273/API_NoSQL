using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoAPINoSQL.Model
{
    public class OpinionModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string id { get; set; }
        public string NumeroVuelo { get; set; }
        public string Fecha { get; set; }
        public string Puntaje { get; set; }
        public string Comentario { get; set; }
    }
}
