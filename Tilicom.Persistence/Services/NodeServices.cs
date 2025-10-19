using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Providers.Contracts;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Persistence.Services
{
    public class NodeService : INodeService
    {
        private readonly IUmbracoContextFactory _umbracoContextFactory;
        private readonly IVariationContextAccessor _variationContextAccessor;
        private readonly INodeUrlProvider _nodeUrlProvider;
        private readonly ILocalizationService _localizationService;

        public NodeService(
            IUmbracoContextFactory umbracoContextFactory,
            IVariationContextAccessor variationContextAccessor,
            INodeUrlProvider nodeUrlProvider,
            ILocalizationService localizationService)
        {
            _umbracoContextFactory = umbracoContextFactory.ThrowIfNull();
            _variationContextAccessor = variationContextAccessor.ThrowIfNull();
            _nodeUrlProvider = nodeUrlProvider.ThrowIfNull();
            _localizationService = localizationService;
        }

        public IPage? GetSiteByNodeKey(Guid nodeKey)
        {
            var node = GetNode(nodeKey)?.AncestorOrSelf<HomePage>();
            return node;
        }

        private IPage? GetNode(Guid nodeKey)
        {
            return EnsureUmbracoContext()
                    .Content?
                    .GetById(nodeKey) as IPage;
        }

        public List<TNode> GetDescendantNodes<TNode>(Guid parentNodeKey) where TNode : class, IPublishedContent
        {
            var nodes = GetNode(parentNodeKey)?
                                .Descendants(_variationContextAccessor)
                                .OfType<TNode>()
                                .ToList();
            return nodes ?? [];
        }

        public TNode? GetChildNode<TNode>(Guid parentNodeKey) where TNode : class, IPage
        {
            var node = GetNode(parentNodeKey)?
                        .DescendantsOrSelf(_variationContextAccessor)
                                .OfType<TNode>()
                                .FirstOrDefault();

            return node;
        }

        public IReadOnlyList<TNode> GetChildNodes<TNode>(Guid parentNodeKey) where TNode : class, IPage
        {
            var node = GetNode(parentNodeKey)?
                                .Children(_variationContextAccessor)
                                .OfType<TNode>()
                                .ToList();

            return node ?? [];
        }

        public IReadOnlyList<TNode> GetAncestorNodes<TNode>(Guid nodeKey) where TNode : class, IPage
        {
            var node = GetNode(nodeKey)?.Ancestors().OfType<TNode>().ToList();

            return node ?? [];
        }

        public TNode? GetAncestorNode<TNode>(Guid nodeKey) where TNode : class, IPage
        {
            var node = GetNode(nodeKey)?.Ancestors().OfType<TNode>().FirstOrDefault();
            return node;
        }

        public IPage? GetRootNodeByUrl(Uri pageUri)
        {
            var umbracoContext = EnsureUmbracoContext();
            var culture = _variationContextAccessor?.VariationContext?.Culture;
            if (string.IsNullOrEmpty(culture))
            {
                culture = _localizationService.GetDefaultLanguageIsoCode();
            }

            var root = umbracoContext?.Content?.GetAtRoot(culture);

            return root?.FirstOrDefault(n => NodeCheck(n, pageUri, culture)) as IPage;

            bool NodeCheck(IPublishedContent n, Uri pageUri, string culture)
            {
                var url = _nodeUrlProvider.GetPageAbsoluteUrl(n.Key, culture);

                return pageUri.AbsoluteUri.StartsWith(url) && n is HomePage;
            }
        }

        public TPage? GetPage<TPage>(Guid pageKey) where TPage : class, IPage
        {
            var node = GetNode(pageKey);

            if (node != null)
            {
                return (TPage)node;
            }

            return null;
        }

        public IPage? GetPageByRoute(string route)
        {
            var content = EnsureUmbracoContext().Content?.GetByRoute(route);
            return content as IPage;
        }

        private IUmbracoContext EnsureUmbracoContext()
        {
            using var umbracoContextReference = _umbracoContextFactory.EnsureUmbracoContext();

            return umbracoContextReference.UmbracoContext;
        }
    }
}
