using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProyectoAPINoSQL.Repositories;
using ProyectoAPINoSQL.Model;

namespace ProyectoAPINoSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpinionController : Controller
    {
        private IOpinionCollection db = new OpinionCollection();
        [HttpGet]
        public async Task<IActionResult> GetAllOpinion()
        {
            return Ok(await db.GetAllOpinion());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOpinioneDetails(string id)
        {
            return Ok(await db.GetOpinionById(id));
        }

        [HttpPost]
        public async Task<IActionResult> CreateOpinion([FromBody] OpinionModel opinion)
        {
            if (opinion == null)
            {
                return BadRequest();
            }
            if (opinion.Comentario == String.Empty)
            {
                ModelState.AddModelError("Comentario", "Comentario esta vacio");
            }

            await db.InsertOpinion(opinion);

            return Created("Created", true);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOpinion([FromBody] OpinionModel opinion, string id)
        {
            if (opinion == null)
            {
                return BadRequest();
            }
            if (opinion.Comentario == String.Empty)
            {
                ModelState.AddModelError("Comentario", "Comentario esta vacio");
            }

            opinion.id = id;
            await db.UpdateOpinion(opinion);

            return Created("Created", true);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOpinion(string id)
        {
            await db.DeleteOpinion(id);

            return NoContent();
        }
    }
}
