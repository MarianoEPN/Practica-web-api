
using Practica_web_api.DTOs;
using Practica_web_api.Models;
using Practica_web_api.Repositories;

namespace Practica_web_api.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;

        public UsuarioService(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        // Obtener todos los usuarios
        public async Task<List<Usuario>> ObtenerUsuariosAsync()
        {
            return await _repo.GetUsuarios();
        }

        // Obtener usuario por ID
        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repo.GetUsuarioAsync(id);
        }

        // Agregar usuario
        public async Task<Usuario> AgregarUsuarioAsync(UsuarioUpdateDTO dto)
        {
            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                Contra = dto.Contra
            };

            await _repo.AgregarUsuarioAsync(usuario);

            return usuario;
        }

        // Eliminar usuario
        public async Task<bool> EliminarUsuarioAsync(int id)
        {
            if (id <= 0)
                return false;

            return await _repo.EliminarUsuarioPorIdAsync(id);
        }

        // Actualizar usuario
        public async Task<bool> ActualizarUsuarioAsync(
            int id,
            UsuarioUpdateDTO dto)
        {
            if (id <= 0)
                return false;

            var usuarioExistente = await _repo.GetUsuarioAsync(id);

            if (usuarioExistente == null)
                return false;

            usuarioExistente.Nombre = dto.Nombre;
            usuarioExistente.Email = dto.Email;
            usuarioExistente.Contra = dto.Contra;

            return await _repo.UpdateUsuarioAsync(usuarioExistente);
        }
    }
}
