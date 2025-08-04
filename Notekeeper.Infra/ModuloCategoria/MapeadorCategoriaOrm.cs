using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notekeeper.Dominio.ModuloCategoria;

namespace Notekeeper.Infra;
public class MapeadorCategoriaOrm : IEntityTypeConfiguration<Categoria>
{

    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("TBCATEGORIA");

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.Titulo)
            .IsRequired();

        builder.HasMany(c => c.Notas);

        builder.HasOne(c => c.User)
            .WithMany()
            .IsRequired()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}