namespace Tilicom.Presentation.Controllers
{
    internal static class RouteSettings
    {
        internal static class SitemapXml
        {
            public const string Name = "XML Sitemap";
            public const string Controller = "XMLSitemap";
            public const string Action = "XMLSitemap";
            public const string Path = "xmlsitemap";
        }

        internal static class Robots
        {
            public const string Name = "Robots";
            public const string Controller = "Robots";
            public const string Action = "Index";
            public const string Path = "robots.txt";
        }

        internal static class Error500
        {
            public const string Name = "Error500";
            public const string Controller = "Error";
            public const string Action = "Error500";
            public const string Path = "error/error500";
        }

        internal static class Error400
        {
            public const string Name = "Error400";
            public const string Controller = "Error";
            public const string Action = "Error400";
            public const string Path = "error/error400";
        }
    }
}
