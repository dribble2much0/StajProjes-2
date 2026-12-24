using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations
{
    public class QualityControlDefectEntityConfiguration : BaseConfiguration<QualityControlDefect>
    {
        public override void Configure(EntityTypeBuilder<QualityControlDefect> builder)
        {
            builder.HasOne<QualityControl>().WithMany().HasForeignKey(x => x.QualityControlId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<DefectDefinition>().WithMany().HasForeignKey(x => x.DefectDefinitionId).OnDelete(DeleteBehavior.Restrict);
            base.Configure(builder);
        }
    }
}
