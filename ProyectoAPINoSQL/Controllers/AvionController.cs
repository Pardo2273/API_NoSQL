using Microsoft.AspNetCore.Mvc;
using ProyectoAPINoSQL.Model;
using ProyectoAPINoSQL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAPINoSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvionController : Controller
    {
        private IAvionCollection db = new AvionCollection();

        [HttpGet]
        public async Task<IActionResult> GetAllAvion()
        {
            return Ok(await db.GetAllAvion());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAvionDetails(string id)
        {
            return Ok(await db.GetAvionById(id));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAvion([FromBody] AvionModel avion)
        {
            if (avion == null)
            {
                return BadRequest();
            }
            if (avion.Capacidad == String.Empty)
            {
                ModelState.AddModelError("Capacidad", "Capacidad esta vacio");
            }

            await db.InsertAvion(avion);

            return Created("Created", true);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAvion([FromBody] AvionModel avion, string id)
        {
            if (avion == null)
            {
                return BadRequest();
            }
            if (avion.Capacidad == String.Empty)
            {
                ModelState.AddModelError("Capacidad", "Capacidad esta vacio");
            }

            avion.id =id;//new MongoDB.Bson.ObjectId(id); con postman era necesario hacer esta conversion pero debido a que el api tendra frontend sera necesario este cambio
            await db.UpdateAvion(avion);

            return Created("Created", true);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAvion(string id)
        {
            await db.DeleteAvion(id);

            return NoContent();
        }
    }
}
