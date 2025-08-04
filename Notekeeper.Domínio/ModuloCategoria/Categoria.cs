using Notekeeper.Dominio.Compartilhado;
using Notekeeper.Domínio.ModuloNota;

namespace Notekeeper.Dominio.ModuloCategoria;

public class Categoria : EntidadeBase
{

    public string Titulo { get; set; }

    public List<Nota> Notas { get; set; }

    public Categoria()
    {
        Notas = [];
    }
    public Categoria(string titulo)
    {
        Titulo = titulo;
    }

}
