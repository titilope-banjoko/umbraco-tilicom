using Microsoft.AspNetCore.Hosting;
using System.IO.Abstractions;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Robots.Contracts;

namespace Tilicom.Persistence.Robots
{
    public sealed class RobotsTxtContentFile : IRobotsTxtContent
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly IFileSystem _fileSystem;

        public RobotsTxtContentFile(IWebHostEnvironment webHostEnvironment, IFileSystem fileSystem)
        {
            _fileSystem = fileSystem.ThrowIfNull();
            _webHostEnvironment = webHostEnvironment.ThrowIfNull();
        }

        public byte[] GetContent()
        {
            string path = _fileSystem.Path.Combine(_webHostEnvironment.ContentRootPath, "robots.txt");

            if (!File.Exists(path))
            {
                return [];
            }

            return _fileSystem.File.ReadAllBytes(path);
        }
    }
}
