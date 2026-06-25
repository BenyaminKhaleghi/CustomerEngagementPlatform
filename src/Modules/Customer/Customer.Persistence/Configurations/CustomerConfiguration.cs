using Microsoft.EntityFrameworkCore;

namespace Customer.Persistence.Configurations
{
    public sealed class CustomerConfiguration : IEntityTypeConfiguration<Domain.Customers.Customer>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Domain.Customers.Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(id => id.value, value => new Domain.Customers.CustomerId(value));

            builder.OwnsOne(x => x.Name,
                name =>
                {
                    name.Property(x => x.FirstName).HasColumnName("FirstName");
                    name.Property(x => x.LastName).HasColumnName("LastName");
                });
            builder.OwnsOne(
                x => x.Email,
                email =>
                {
                    email.Property(x => x.Value)
                        .HasColumnName("Email");
                });

            builder.OwnsOne(
                x => x.PhoneNumber,
                phone =>
                {
                    phone.Property(x => x.Value)
                        .HasColumnName("PhoneNumber");
                });


        }
    }
}
