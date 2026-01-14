using Microsoft.EntityFrameworkCore;
using PicoDoHorizonte.Business.Usuario.Interfaces;
using PicoDoHorizonte.Business.Usuario.Models;
using PicoDoHorizonte.Data.Context;
using PicoDoHorizonte.Data.Repository;

namespace PicoDoHorizonte.Data.Usuario.Repository;

public class UsuarioRepository : Repository<UsuarioModel>, IUsuarioRepository
{
    public UsuarioRepository(PicoDoHorizonteDbContext context) : base(context) { }

    public async Task<UsuarioModel> ObterPorEmail(string email)
    {
        return await DbSet.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
    }
}