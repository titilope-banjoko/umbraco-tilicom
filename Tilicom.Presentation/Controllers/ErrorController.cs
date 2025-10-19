using Microsoft.AspNetCore.Mvc;
using System.Net;
using Tilicom.Persistence.ViewModels.Pages;

namespace Tilicom.Presentation.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Error500()
        {
            Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            return View(nameof(Error500));
        }

        public IActionResult Error400()
        {
            Response.StatusCode = (int)HttpStatusCode.BadRequest;
            return View(nameof(Error400));
        }

        public IActionResult Error404(Error404PageViewModel? viewModel)
        {
            Response.StatusCode = (int)HttpStatusCode.NotFound;
            return View(nameof(Error404), viewModel);
        }
    }
}
