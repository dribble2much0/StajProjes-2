using System.Collections.Generic;
using System.Threading.Tasks;
using Core.DataAccess;
using Core.Entities.Concrete;
using Core.Entities.Dtos;

namespace DataAccess.Abstract
{
    public interface IUserGroupRepository : IEntityRepository<UserGroup>
    {
        Task<IEnumerable<SelectionItem>> GetUserGroupSelectedList(int userId);
        Task<IEnumerable<SelectionItem>> GetUsersInGroupSelectedListByGroupId(int groupId);
        Task<IEnumerable<SelectionItem>> GetUsersByGroupName(string groupName);
        Task BulkInsert(int userId, IEnumerable<UserGroup> userGroups);
        Task BulkInsertByGroupId(int groupId, IEnumerable<UserGroup> userGroups);
    }
}