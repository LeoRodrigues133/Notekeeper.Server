using Notekeeper.Dominio.Compartilhado;
using Notekeeper.Dominio.ModuloCategoria;

namespace Notekeeper.Domínio.ModuloNota;

public class Nota : EntidadeBase
{
    public string Titulo { get; set; }
    public string Conteudo { get; set; }
    public Guid categoriaId { get; set; }
    public bool Arquivado { get; set; }
    public Categoria? Categoria{ get; set; }

    public Nota()
    {
        
    }
    public Nota(string titulo, string conteudo, Guid categoriaId)
    {
        Titulo = titulo;
        Conteudo = conteudo;
        this.categoriaId = categoriaId;
    }
}