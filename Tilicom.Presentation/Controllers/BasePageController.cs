using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Logging;

using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.ViewModels.Pages.Contracts;
using Tilicom.Presentation.Extensions;

namespace Tilicom.Presentation.Controllers
{
    public abstract class BasePageController : RenderController
    {
        private readonly IViewModelService _viewModelService;
        private readonly ILogger<BasePageController> _logger;
        private readonly ISiteService _siteService;

        protected BasePageController(
            ILogger<BasePageController> logger,
            ICompositeViewEngine compositeViewEngine,
            IUmbracoContextAccessor umbracoContextAccessor,
            IViewModelService viewModelService,
            ISiteService siteService)
            : base(logger, compositeViewEngine, umbracoContextAccessor)
        {
            _viewModelService = viewModelService.ThrowIfNull();
            _logger = logger.ThrowIfNull();
            _siteService = siteService.ThrowIfNull();
        }

        protected IActionResult RenderPage<TViewModel, TPage>() where TViewModel : IPageViewModel where TPage : IPage
        {
            if (CurrentPage == null)
            {
                return this.HandleError404(_siteService, _viewModelService, _logger);
            }

            var pageViewModel = _viewModelService.GetPageViewModel<TViewModel, TPage>(CurrentPage.Key);

            if (pageViewModel != null)
            {
                return CurrentTemplate(pageViewModel);
            }

            return this.HandleError404(_siteService, _viewModelService, _logger);
        }
    }
}
