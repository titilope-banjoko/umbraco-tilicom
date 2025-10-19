using Microsoft.AspNetCore.Mvc.Filters;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Presentation.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ExternalRedirectAttribute : ActionFilterAttribute
    {
        private readonly INodeService _nodeService;

        public ExternalRedirectAttribute(INodeService nodeService)
        {
            _nodeService = nodeService.ThrowIfNull();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var currentUrl = context.HttpContext.Request.GetAbsoluteUrl();
            var currentUri = new Uri(currentUrl);
            var rootNode = _nodeService.GetRootNodeByUrl(currentUri);
            if (rootNode != null)
            {
                var page = _nodeService.GetPageByRoute($"{rootNode.Id}{currentUri.AbsolutePath}");

                if (page != null && !string.IsNullOrWhiteSpace(page.ExternalRedirect))
                {
                    context.HttpContext.Response.Redirect(page.ExternalRedirect);
                }
            }
        }
    }
}
