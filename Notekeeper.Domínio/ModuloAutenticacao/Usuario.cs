using Microsoft.AspNetCore.Identity;

namespace Notekeeper.Dominio.ModuloAutenticacao;
public class Usuario : IdentityUser<Guid>
{
    public Usuario()
    {
        EmailConfirmed = true;
    }
}
