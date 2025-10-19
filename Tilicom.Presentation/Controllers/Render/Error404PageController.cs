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
    public class Error404PageController : BasePageController
    {
        public Error404PageController(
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
            return RenderPage<Error404PageViewModel, Error404Page>();
        }
    }
}
