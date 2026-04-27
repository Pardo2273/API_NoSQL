using ProyectoAPINoSQL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InterfazAPI.UI.Services
{
    public interface IOpinionService
    {
        Task<IEnumerable<OpinionModel>> GetAllOpiniones();
        Task<OpinionModel> GetOpinionDetails(string id);
        Task SaveOpinion(OpinionModel opinion);
        Task DeleteOpinion(string id);
    }
}
