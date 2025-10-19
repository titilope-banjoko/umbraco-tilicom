using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using System.Net;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.ViewModels.Pages;
using Tilicom.Presentation.Controllers;

namespace Tilicom.Presentation.Extensions
{
    public static class ControllerExtensions
    {
        public static IActionResult HandleError404(
            this Controller pageController,
            ISiteService siteService,
            IViewModelService viewModelService,
            ILogger logger)
        {
            var error404Page = siteService.GetError404(new Uri(pageController.Request.GetAbsoluteUrl()));

            if (error404Page != null)
            {
                var error404ViewModel = viewModelService.GetPageViewModel<Error404PageViewModel, Error404Page>(error404Page.Key);

                var errorController = new ErrorController()
                {
                    ControllerContext = pageController.ControllerContext
                };

                return errorController.Error404(error404ViewModel);
            }
            else
            {
                logger.LogError("Error 404 page is not defined in CMS.");
                return new NotFoundResult();
            }
        }

        public static Func<string, IActionResult> HandleError400(this Controller pageController, ILogger logger)
        {
            return error =>
                    {
                        logger.LogWarning("Bad request: {error}", error);
                        pageController.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                        return new ErrorController().Error400();
                    };
        }
    }
}
