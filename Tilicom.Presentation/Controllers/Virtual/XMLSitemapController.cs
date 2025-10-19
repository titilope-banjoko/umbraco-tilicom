using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Web.Common.Controllers;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Presentation.Extensions;

namespace Tilicom.Presentation.Controllers.Virtual
{
    public class XmlSitemapController : BaseVirtualController, IVirtualPageController
    {
        private readonly ISiteService _siteService;
        private readonly IViewModelService _viewModelService;
        private readonly IPublishedContentQuery _publishedContentQuery;

        public XmlSitemapController(
            ILogger<XmlSitemapController> logger,
            ICompositeViewEngine compositeViewEngine,
            ISiteService siteService,
            IViewModelService viewModelService,
            INodeService nodeService,
            IPublishedContentQuery publishedContentQuery)
            : base(logger, compositeViewEngine, nodeService)
        {
            _siteService = siteService.ThrowIfNull();
            _viewModelService = viewModelService.ThrowIfNull();
            _publishedContentQuery = publishedContentQuery.ThrowIfNull();
        }

        public IActionResult XMLSitemap()
        {
            if (CurrentPage == null)
            {
                return this.HandleError404(_siteService, _viewModelService, Logger);
            }

            var xmlSitemapViewModel = _viewModelService.GetXmlSitemapViewModel(CurrentPage.Key);

            if (xmlSitemapViewModel != null)
            {
                return View(xmlSitemapViewModel);
            }

            return this.HandleError404(_siteService, _viewModelService, Logger);
        }

        public IPublishedContent? FindContent(ActionExecutingContext actionExecutingContext)
        {
            var domainRoot = GetDomainRoot(actionExecutingContext.HttpContext);
            var publishedContent = _publishedContentQuery.Content(domainRoot.Key);

            return publishedContent;
        }
    }
}
