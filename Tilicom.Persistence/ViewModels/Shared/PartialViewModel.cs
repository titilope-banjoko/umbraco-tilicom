namespace Tilicom.Persistence.ViewModels.Shared
{
    public class PartialViewModel
    {
        private PartialViewModel(string html)
        {
            Html = html;
        }

        public string Html { get; }

        public static PartialViewModel Create(string html)
        {
            return new PartialViewModel(html);
        }
    }
}
