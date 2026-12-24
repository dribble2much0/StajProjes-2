using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations
{
    public class MachineEntityConfiguration : BaseConfiguration<Machine>
    {
        public override void Configure(EntityTypeBuilder<Machine> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
            base.Configure(builder);
        }
    }
}
