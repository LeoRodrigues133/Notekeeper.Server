using Notekeeper.Dominio.Compartilhado;

namespace Notekeeper.Domínio.ModuloNota;
public interface IRepositorioNota : IRepositorioBase<Nota>
{
    Task<List<Nota>> Filtrar(Func<Nota, bool> predicate);
}
