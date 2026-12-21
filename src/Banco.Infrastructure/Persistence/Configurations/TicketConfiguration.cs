using Banco.Interface.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Banco.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("investments");
        builder.HasKey(x => x.Id);

        // cada investimento pertence a um cliente
        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict); // não apaga o "pai" que ainda tem registros

        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Quantity).HasPrecision(18, 8); // permite frações de BTC
        builder.Property(x => x.UnitPrice).HasPrecision(18, 8);

        builder.Ignore(x => x.Balance); // calculado: não vira coluna
    }
}
