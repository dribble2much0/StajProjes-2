using Core.Entities.Concrete;
using Entities.Constants;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Concrete.Configurations
{
    public class GroupEntityConfiguration : BaseConfiguration<Group>
    {
        public override void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.Property(x => x.GroupName).HasMaxLength(50).IsRequired();
            builder.HasData(
                new Group { Id = 1, GroupName = GroupNames.Machinist, CreatedDate = SeedDate, LastUpdatedDate = SeedDate },
                new Group { Id = 2, GroupName = GroupNames.SectionManager, CreatedDate = SeedDate, LastUpdatedDate = SeedDate });


            base.Configure(builder);
        }
    }
}