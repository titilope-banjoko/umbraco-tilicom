using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using System.Net.Mime;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Robots;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Presentation.Extensions;

namespace Tilicom.Presentation.Controllers.Virtual
{
    public class RobotsController : BaseVirtualController
    {
        private readonly RobotsTxtContentContext _robotsTxtContentContext;
        private readonly ISiteService _siteService;
        private readonly IViewModelService _viewModelService;

        public RobotsController(
            ILogger<RobotsController> logger,
            ICompositeViewEngine compositeViewEngine,
            INodeService nodeService,
            ISiteService siteService,
            IViewModelService viewModelService,
            RobotsTxtContentContext robotsTxtContentContext)
            : base(logger, compositeViewEngine, nodeService)
        {
            _robotsTxtContentContext = robotsTxtContentContext.ThrowIfNull();
            _siteService = siteService.ThrowIfNull();
            _viewModelService = viewModelService.ThrowIfNull();
        }

        public IActionResult Index()
        {
            var content = _robotsTxtContentContext.GetContent();

            if (content != null)
            {
                return File(content, MediaTypeNames.Text.Plain);
            }

            return this.HandleError404(_siteService, _viewModelService, Logger);
        }
    }
}
