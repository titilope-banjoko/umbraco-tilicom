using Microsoft.AspNetCore.Http;

using System.Text;

using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Robots.Contracts;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Persistence.Robots
{
    public sealed class RobotsTxtContentCms : IRobotsTxtContent
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISiteService _siteService;

        public RobotsTxtContentCms(IHttpContextAccessor httpContextAccessor, ISiteService siteService)
        {
            _httpContextAccessor = httpContextAccessor.ThrowIfNull();
            _siteService = siteService.ThrowIfNull();
        }

        public byte[] GetContent()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null)
            {
                return Encoding.UTF8.GetBytes(string.Empty);
            }

            var robotsTxtContent = _siteService.GetRobotsTxtContent(new Uri(context.Request.GetAbsoluteUrl()));

            return Encoding.UTF8.GetBytes(robotsTxtContent ?? string.Empty);
        }
    }
}
