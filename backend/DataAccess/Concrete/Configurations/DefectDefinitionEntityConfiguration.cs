using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations
{
    public class DefectDefinitionEntityConfiguration : BaseConfiguration<DefectDefinition>
    {
        public override void Configure(EntityTypeBuilder<DefectDefinition> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.ColorCode).HasMaxLength(7).IsRequired();
            base.Configure(builder);
        }
    }
}
