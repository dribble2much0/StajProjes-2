using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete;

namespace DataAccess.Concrete.EntityFramework
{
    public class QualityControlRepository : EfEntityRepositoryBase<QualityControl, ProjectDbContext>, IQualityControlRepository
    {
        public QualityControlRepository(ProjectDbContext context)
            : base(context)
        {
        }
    }
}
