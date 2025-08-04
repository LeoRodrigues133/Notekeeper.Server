using Microsoft.EntityFrameworkCore;
using Notekeeper.Dominio.Compartilhado;

namespace Notekeeper.Infra.Compartilhado;

public class RepositorioBase<T> where T : EntidadeBase
{
    protected NotekeeperDbContext _dbContext;
    protected DbSet<T> _dbSet;

    public RepositorioBase(IContextoPersistencia context)
    {
        this._dbContext = (NotekeeperDbContext)context;
        this._dbSet = _dbContext.Set<T>();
    }

    public async Task<bool> CadastrarAsync(T entity)
    {
        await _dbSet.AddAsync(entity);

        await _dbContext.SaveChangesAsync();

        return true;
    }

    public void Editar(T entity)
    {
        _dbSet.Update(entity);

        _dbContext.SaveChanges();
    }

    public void Excluir(T entity)
    {
        _dbSet.Remove(entity);

        _dbContext.SaveChanges();
    }

    public virtual async Task<T> SelecionarPorIdAsync(Guid id)
    {
        return await _dbSet.SingleOrDefaultAsync(x => x.Id == id);
    }

    public virtual T SelecionarPorId(Guid id)
    {
        return _dbSet.SingleOrDefault(x => x.Id == id)!;
    }

    public virtual async Task<List<T>> SelecionarTodos()
    {
        return await _dbSet.ToListAsync();
    }
}