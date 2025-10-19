using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Web;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.ViewModels.Pages;
using Tilicom.Presentation.Attributes;

namespace Tilicom.Presentation.Controllers.Render
{
    public class StandardContentPageController : BasePageController
    {
        public StandardContentPageController(
            ILogger<StandardContentPageController> logger,
            ICompositeViewEngine compositeViewEngine,
            IUmbracoContextAccessor umbracoContextAccessor,
            IViewModelService viewModelService,
            ISiteService siteService)
            : base(logger, compositeViewEngine, umbracoContextAccessor, viewModelService, siteService)
        { }

        [ServiceFilter(typeof(ExternalRedirectAttribute))]
        public override IActionResult Index()
        {
            return RenderPage<StandardContentPageViewModel, StandardContentPage>();
        }
    }
}
