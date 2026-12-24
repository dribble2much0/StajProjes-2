using Core.Entities.Concrete;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations
{
    public class QualityControlEntityConfiguration : BaseConfiguration<QualityControl>
    {
        public override void Configure(EntityTypeBuilder<QualityControl> builder)
        {
            builder.Property(x => x.TarpaulinNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Evaluation).HasMaxLength(250);

            builder.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Machine>().WithMany().HasForeignKey(x => x.WashingMachineId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Machine>().WithMany().HasForeignKey(x => x.DryingMachineId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Machine>().WithMany().HasForeignKey(x => x.SqueezingMachineId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<User>().WithMany().HasForeignKey(x => x.MachinistUserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<User>().WithMany().HasForeignKey(x => x.SectionManagerUserId).OnDelete(DeleteBehavior.Restrict);

            base.Configure(builder);
        }
    }
}
