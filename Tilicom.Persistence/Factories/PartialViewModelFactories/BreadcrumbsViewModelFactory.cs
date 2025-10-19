using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Providers.Contracts;
using Tilicom.Persistence.ViewModels.Media;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PartialViewModelFactories
{
    public class BreadcrumbsViewModelFactory : IViewModelFactory<BreadcrumbsViewModel, IPage>
    {
        private readonly INodeUrlProvider _nodeUrlProvider;

        public BreadcrumbsViewModelFactory(INodeUrlProvider nodeUrlProvider)
        {
            _nodeUrlProvider = nodeUrlProvider;
        }

        public BreadcrumbsViewModel CreateViewModel(IPage page)
        {
            var viewModel = new BreadcrumbsViewModel();
            viewModel.Links = GetLinks(page);
            return viewModel;
        }

        private List<LinkViewModel> GetLinks(IPage page)
        {
            var links = new List<LinkViewModel>
            {
                new LinkViewModel
                {
                    Text = page.PageTitle ?? string.Empty,
                    Url = _nodeUrlProvider.GetPageUrl(page.Key)
                }
            };

            var parent = page.Parent as IPage;
            while (parent != null)
            {
                var link = new LinkViewModel
                {
                    Text = parent.PageTitle ?? string.Empty,
                    Url = _nodeUrlProvider.GetPageUrl(parent.Key),
                    Target = string.Empty
                };
                links.Add(link);

                parent = parent.Parent as IPage;
            }

            links.Reverse();

            return links;
        }
    }
}
