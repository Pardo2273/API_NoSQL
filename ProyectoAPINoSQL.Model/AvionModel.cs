using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoAPINoSQL.Model
{
    public class AvionModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]//me indica que mongo es el responsable de hacerme la conversion... ya que en postman mandabamos directamente el id.. aqui con el front no..
        public string id { get; set; }
        public string Matricula { get; set; }
        public string Capacidad { get; set; }
        public string TipoAvion { get; set; }
    }
}
