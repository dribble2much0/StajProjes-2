using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete;

namespace DataAccess.Concrete.EntityFramework
{
    public class DefectDefinitionRepository : EfEntityRepositoryBase<DefectDefinition, ProjectDbContext>, IDefectDefinitionRepository
    {
        public DefectDefinitionRepository(ProjectDbContext context)
            : base(context)
        {
        }
    }
}
