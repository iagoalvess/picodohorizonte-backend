using PicoDoHorizonte.Business.Interfaces;
using PicoDoHorizonte.Business.Usuario.Models;

namespace PicoDoHorizonte.Business.Usuario.Interfaces;

public interface IUsuarioRepository : IRepository<UsuarioModel>
{
    Task<UsuarioModel> ObterPorEmail(string email);
}