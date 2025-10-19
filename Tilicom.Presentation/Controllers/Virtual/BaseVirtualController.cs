using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;

using Umbraco.Cms.Web.Common.Controllers;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Presentation.Controllers.Virtual
{
    public abstract class BaseVirtualController : UmbracoPageController
    {
        protected BaseVirtualController(
            ILogger<BaseVirtualController> logger,
            ICompositeViewEngine compositeViewEngine,
            INodeService nodeService)
            : base(logger, compositeViewEngine)
        {
            NodeService = nodeService.ThrowIfNull();
            Logger = logger;
        }

        public INodeService NodeService { get; }

        public ILogger<BaseVirtualController> Logger { get; }

        protected IPage GetDomainRoot(HttpContext httpContext)
        {
            var currentRequestUri = new Uri(httpContext.Request.GetAbsoluteUrl());
            var rootNodeResult = NodeService.GetRootNodeByUrl(currentRequestUri);

            if (rootNodeResult != null)
            {
                return rootNodeResult;
            }

            throw new InvalidOperationException();
        }
    }
}
