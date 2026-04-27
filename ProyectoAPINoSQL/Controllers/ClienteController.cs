using Microsoft.AspNetCore.Mvc;
using ProyectoAPINoSQL.Model;
using ProyectoAPINoSQL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAPINoSQL.Controllers
{   [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : Controller
    {
        private IClienteCollection db = new ClienteCollection();

        [HttpGet]
        public async Task<IActionResult> GetAllCliente()
        {
            return Ok(await db.GetAllCliente());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClienteDetails(string id)
        {
            return Ok(await db.GetClienteById(id));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCliente([FromBody] ClienteModel cliente)
        {
            if(cliente == null)
            {
                return BadRequest();
            }
            if(cliente.Nombre == String.Empty)
            {
                ModelState.AddModelError("Nombre", "Nombre esta vacio");
            }

            await db.InsertCliente(cliente);

            return Created("Created", true);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCliente([FromBody] ClienteModel cliente, string id)
        {
            if (cliente == null)
            {
                return BadRequest();
            }
            if (cliente.Nombre == String.Empty)
            {
                ModelState.AddModelError("Nombre", "Nombre esta vacio");
            }

            cliente.id = id;
            await db.UpdateCliente(cliente);

            return Created("Created", true);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(string id)
        {
            await db.DeleteCliente(id);

            return NoContent();//nada que mostrar, se borro el cliente
        }

    }
}
