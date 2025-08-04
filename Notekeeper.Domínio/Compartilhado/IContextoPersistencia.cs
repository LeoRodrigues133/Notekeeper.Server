namespace Notekeeper.Dominio.Compartilhado;
public interface IContextoPersistencia
{
    Task<bool> SaveAsync();
}
