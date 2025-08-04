using Notekeeper.Dominio.ModuloAutenticacao;

namespace Notekeeper.Dominio.Compartilhado;

public abstract class EntidadeBase
{
    public Guid Id { get; set; }

    protected EntidadeBase()
    {
        Id = Guid.NewGuid();
    }

    public Guid UserId { get; set; }
    public Usuario? User { get; set; }
}
