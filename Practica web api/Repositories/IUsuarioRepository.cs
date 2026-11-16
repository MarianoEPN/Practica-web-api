using Practica_web_api.Models;

namespace Practica_web_api.Repositories
{
    public interface IUsuarioRepository
    {
        Task<List<Usuario>> GetUsuarios();
        Task<Usuario?> GetUsuarioAsync(int id);
        Task<Usuario> AgregarUsuarioAsync(Usuario usuario);
        Task<bool> UpdateUsuarioAsync(Usuario usuario);
        Task<bool> EliminarUsuarioPorIdAsync(int id);

    }
}
