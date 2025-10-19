using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Providers.Contracts;
using Tilicom.Persistence.ViewModels.Media;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PartialViewModelFactories
{
    public class SeoViewModelFactory : IViewModelFactory<SeoViewModel, IPageSeo>
    {
        private readonly INodeUrlProvider _nodeUrlProvider;

        public SeoViewModelFactory(INodeUrlProvider nodeUrlProvider)
        {
            _nodeUrlProvider = nodeUrlProvider;
        }

        public SeoViewModel CreateViewModel(IPageSeo pageSeo)
        {
            var viewModel = new SeoViewModel();

            viewModel.SeoTitle = pageSeo.SeoTitle ?? string.Empty;
            viewModel.SeoDescription = pageSeo.SeoDescription ?? string.Empty;
            viewModel.SeoKeywords = string.Join(',', pageSeo.SeoKeywords ?? []);
            viewModel.CanonicalLink = _nodeUrlProvider.GetPageAbsoluteUrl(pageSeo.Key);
            viewModel.HideFromSearchEngines = pageSeo.HideFromSearchEngines;

            if (pageSeo.AlternateLanguages != null)
            {
                var altLangs = new List<AlternateLinkViewModel>();
                foreach (var language in pageSeo.AlternateLanguages)
                {
                    altLangs.Add(new AlternateLinkViewModel
                    {
                        LanguageCulture = language,
                        Url = _nodeUrlProvider.GetPageAbsoluteUrl(pageSeo.Key, language)
                    });
                }

                viewModel.AlternateLanguageLinks = altLangs;
            }

            return viewModel;
        }
    }
}
