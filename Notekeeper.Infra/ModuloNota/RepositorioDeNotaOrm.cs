using Microsoft.EntityFrameworkCore;
using Notekeeper.Dominio.Compartilhado;
using Notekeeper.Domínio.ModuloNota;
using Notekeeper.Infra.Compartilhado;

namespace Notekeeper.Infra.ModuloNota;

public class RepositorioDeNotaOrm : RepositorioBase<Nota>, IRepositorioNota
{
    public RepositorioDeNotaOrm(IContextoPersistencia context) : base(context)
    {
    }

    public override async Task<Nota> SelecionarPorIdAsync(Guid id)
    {
        return await _dbSet.Include(n => n.Categoria).SingleOrDefaultAsync(x => x.Id == id);
    }

    public override Nota SelecionarPorId(Guid id)
    {
        return _dbSet.Include(n => n.Categoria).SingleOrDefault(x => x.Id == id)!;
    }

    public async Task<List<Nota>> Filtrar(Func<Nota, bool> predicate)
    {
        var notas = await _dbSet.Include(n => n.Categoria).ToListAsync();

        return notas.Where(predicate).ToList();
    }
}