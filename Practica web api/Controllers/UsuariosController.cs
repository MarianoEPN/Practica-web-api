
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Practica_web_api.Models;
using Practica_web_api.DTOs;
using Practica_web_api.Services;

namespace Practica_web_api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuariosController(IUsuarioService service)
        {
            _service = service;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> ObtenerUsuarios()
        {
            var usuarios = await _service.ObtenerUsuariosAsync();

            return Ok(usuarios);
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> ObtenerPorId(int id)
        {
            var usuario = await _service.ObtenerPorIdAsync(id);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            return Ok(usuario);
        }

        // POST: api/Usuarios
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Agregar(
            [FromBody] UsuarioUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = await _service.AgregarUsuarioAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = usuario.Id },
                usuario
            );
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Eliminar(int id)
        {
            bool eliminado = await _service.EliminarUsuarioAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            return NoContent();
        }

        // PUT: api/Usuarios/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Actualizar(
            int id,
            [FromBody] UsuarioUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool actualizado = await _service.ActualizarUsuarioAsync(id, dto);

            if (!actualizado)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            return NoContent();
        }
    }
}