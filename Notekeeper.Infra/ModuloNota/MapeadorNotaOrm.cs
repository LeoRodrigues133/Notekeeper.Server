using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notekeeper.Domínio.ModuloNota;

namespace Notekeeper.Infra;
internal class MapeadorNotaOrm : IEntityTypeConfiguration<Nota>
{
    public void Configure(EntityTypeBuilder<Nota> builder)
    {
        builder.ToTable("TBNOTA");

        builder.Property(n => n.Id)
            .ValueGeneratedNever();

        builder.Property(n => n.Titulo)
            .IsRequired();

        builder.Property(n => n.Conteudo);

        builder.Property(n => n.Arquivado)
            .HasColumnType("bit");

        builder.HasOne(n => n.Categoria)
            .WithMany(n => n.Notas)
            .HasForeignKey(n => n.categoriaId)
            .HasConstraintName("FK_TBCategoria_TBNota")
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}