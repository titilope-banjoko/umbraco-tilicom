using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

using System.IO.Abstractions;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Robots.Contracts;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Persistence.Robots
{
    public sealed class RobotsTxtContentContext
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IFileSystem _fileSystem;
        private readonly ISiteService _siteService;
        private readonly IConfiguration _configuration;

        public RobotsTxtContentContext(
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            IFileSystem fileSystem,
            ISiteService siteService,
            IConfiguration configuration)
        {
            _webHostEnvironment = webHostEnvironment.ThrowIfNull();
            _httpContextAccessor = httpContextAccessor.ThrowIfNull();
            _fileSystem = fileSystem.ThrowIfNull();
            _siteService = siteService.ThrowIfNull();
            _configuration = configuration.ThrowIfNull();
        }

        public byte[] GetContent()
        {
            var robotsTxtSource = GetRobotsTxtSource(_configuration);
            return GetRobotsTxtContent(robotsTxtSource).GetContent();
        }

        private IRobotsTxtContent GetRobotsTxtContent(RobotsTxtSource robotsTxtSource)
        {
            return robotsTxtSource switch
            {
                RobotsTxtSource.File => new RobotsTxtContentFile(_webHostEnvironment, _fileSystem),
                RobotsTxtSource.Cms => new RobotsTxtContentCms(_httpContextAccessor, _siteService),
                _ => throw new InvalidOperationException("Invalid robots.txt source, check your configs.")
            };
        }

        private static RobotsTxtSource GetRobotsTxtSource(IConfiguration configuration)
        {
            var configurationOption = configuration["RobotsTxtSource"] ?? "File";
            _ = Enum.TryParse(configurationOption, out RobotsTxtSource robotsTxtSource);

            return robotsTxtSource;
        }
    }

    public enum RobotsTxtSource
    {
        None,
        Cms,
        File
    }
}
