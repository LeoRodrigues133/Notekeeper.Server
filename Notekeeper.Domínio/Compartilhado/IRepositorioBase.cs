namespace Notekeeper.Dominio.Compartilhado;
public interface IRepositorioBase<TEntity> where TEntity : EntidadeBase
{
    Task<bool> CadastrarAsync(TEntity entity);
    void Editar(TEntity entity);
    void Excluir(TEntity entity);
    TEntity SelecionarPorId(Guid id);

    Task<TEntity> SelecionarPorIdAsync(Guid id);
    Task<List<TEntity>> SelecionarTodos();
}