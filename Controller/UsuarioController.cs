using Microsoft.AspNetCore.Mvc;
using UsuarioApi.Service;
using UsuarioApi.Models;

namespace UsuarioApi.Controller {

   [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase {
        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service) {
            _service = service;
        }

        // GET
        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> Get() {
            return await _service.GetAsync();
        }

        // GET - email
        [HttpGet("{email}")]
        public async Task<ActionResult<Usuario>> GetByEmail(string email) {
            var usuario = await _service.GetByEmailAsync(email);
            if (usuario == null) return NotFound();
            return usuario;
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario) {
            await _service.CreateAsync(usuario);
            return CreatedAtAction(nameof(GetByEmail), new { email = usuario.Email }, usuario);
        }

        // PUT
        [HttpPut("{email}")]
        public async Task<IActionResult> Update(string email, Usuario usuario) {
            var existente = await _service.GetByEmailAsync(email);
            if (existente == null) return NotFound();

            await _service.UpdateAsync(email, usuario);
            return NoContent();
        }

        // DELETE
        [HttpDelete("{email}")]
        public async Task<IActionResult> Delete(string email) {
            var existente = await _service.GetByEmailAsync(email);
            if (existente == null) return NotFound();

            await _service.DeleteAsync(email);
            return NoContent();
        }
    } 
}

