
using Practica_web_api.DTOs;
using Practica_web_api.Models;

namespace Practica_web_api.Services
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> ObtenerUsuariosAsync();

        Task<Usuario?> ObtenerPorIdAsync(int id);

        Task<Usuario> AgregarUsuarioAsync(UsuarioUpdateDTO dto);

        Task<bool> EliminarUsuarioAsync(int id);

        Task<bool> ActualizarUsuarioAsync(int id, UsuarioUpdateDTO dto);
    }
}
