using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.Models;

namespace Tilicom.Persistence.Services.Contracts
{
    public interface INodeService
    {
        IPage? GetSiteByNodeKey(Guid nodeKey);

        List<TNode> GetDescendantNodes<TNode>(Guid parentNodeKey) where TNode : class, IPublishedContent;

        TNode? GetChildNode<TNode>(Guid parentNodeKey) where TNode : class, IPage;

        IReadOnlyList<TNode> GetChildNodes<TNode>(Guid parentNodeKey) where TNode : class, IPage;

        IReadOnlyList<TNode> GetAncestorNodes<TNode>(Guid nodeKey) where TNode : class, IPage;

        TNode? GetAncestorNode<TNode>(Guid nodeKey) where TNode : class, IPage;

        IPage? GetRootNodeByUrl(Uri pageUri);

        TPage? GetPage<TPage>(Guid pageKey) where TPage : class, IPage;

        IPage? GetPageByRoute(string route);
    }
}
