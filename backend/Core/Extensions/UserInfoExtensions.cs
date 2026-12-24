using System.Linq;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Extensions
{
    public static class UserInfoExtensions
    {
        public static int GetUserId()
        {
            var httpContextAccessor = ServiceTool.ServiceProvider?.GetService<IHttpContextAccessor>();

            var userId = httpContextAccessor?.HttpContext?.User.Claims
                .FirstOrDefault(x => x.Type.EndsWith("nameidentifier"))?.Value;

            // 0 = system
            return userId != null ? int.Parse(userId) : 0;
        }
    }
}