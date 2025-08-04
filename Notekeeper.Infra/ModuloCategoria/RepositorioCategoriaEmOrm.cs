using Microsoft.EntityFrameworkCore;
using Notekeeper.Dominio.Compartilhado;
using Notekeeper.Dominio.ModuloCategoria;
using Notekeeper.Infra.Compartilhado;

namespace Notekeeper.Infra.ModuloCategoria;

public class RepositorioCategoriaEmOrm : RepositorioBase<Categoria>, IRepositorioCategoria
{
    public RepositorioCategoriaEmOrm(IContextoPersistencia context) : base(context)
    {
    }

    public override Categoria SelecionarPorId(Guid id)
    {
        return _dbSet.Include(c => c.Notas).SingleOrDefault(x => x.Id == id)!;
    }

    public override async Task<Categoria> SelecionarPorIdAsync(Guid id)
    {
        return await _dbSet.Include(c => c.Notas).SingleOrDefaultAsync(x => x.Id == id);
    }
}