using ProyectoAPINoSQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAPINoSQL.Repositories
{
    interface IOpinionCollection
    {
        Task InsertOpinion(OpinionModel cliente);
        Task UpdateOpinion(OpinionModel cliente);
        Task DeleteOpinion(string id);

        Task<List<OpinionModel>> GetAllOpinion();
        Task<OpinionModel> GetOpinionById(string id);
    }
}
