using Banco.Interface.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Banco.Infrastructure.Persistence.Configurations;

// nesse momento vamos trabalhar a configuração do banco de dados na parte da infraestrutura 

public class CustomerConfiguration: IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        
        builder.ToTable("customers");

        builder.HasKey(c => c.Id); // Ele vai criar esse Key ID que será importante pra fazer as agregações futuras no DB

        builder.Property(c => c.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(c => c.LastName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Gender).HasConversion<string>().HasMaxLength(10);
        builder.Property(c => c.Email).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Cpf).HasMaxLength(11).IsRequired();
        builder.Property(c => c.CellNumber).HasMaxLength(11).IsRequired();

        builder.HasIndex(c => c.Cpf).IsUnique();
        builder.HasIndex(c => c.Email).IsUnique();
    }
}
