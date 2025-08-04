namespace Notekeeper.Dominio.ModuloAutenticacao;
public interface ITenantProvider
{
    Guid? UserId { get; }
}
