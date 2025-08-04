using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Notekeeper.Dominio.Compartilhado;
using Notekeeper.Dominio.ModuloAutenticacao;
using Notekeeper.Dominio.ModuloCategoria;
using Notekeeper.Domínio.ModuloNota;

namespace Notekeeper.Infra;

public class NotekeeperDbContext : IdentityDbContext<Usuario, Cargo, Guid>, IContextoPersistencia
{
    readonly ITenantProvider _tenantProvider;

    public NotekeeperDbContext(DbContextOptions options,ITenantProvider tenantProvider) : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public async Task<bool> SaveAsync()
    {
        await SaveChangesAsync();

        return true;
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var userId = _tenantProvider.UserId;

        builder.ApplyConfiguration(new MapeadorCategoriaOrm());
        builder.Entity<Categoria>().HasQueryFilter(user => user.UserId == userId);

        builder.ApplyConfiguration(new MapeadorNotaOrm());
        builder.Entity<Nota>().HasQueryFilter(user => user.UserId == userId);

        base.OnModelCreating(builder);
    }
}
