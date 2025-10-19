using Tilicom.Persistence.ViewModels.Contracts;

namespace Tilicom.Persistence.ViewModels.Pages
{
    public class XmlSitemapViewModel
    {
        public XmlSitemapViewModel()
        {
            Items = new List<XmlSitemapItemViewModel>();
        }

        public List<XmlSitemapItemViewModel> Items { get; set; }
    }

    public class XmlSitemapItemViewModel : IBaseViewModel
    {
        public XmlSitemapItemViewModel()
        {
            Url = string.Empty;
            ChangeFrequency = string.Empty;
            Priority = string.Empty;
        }

        public string Url { get; set; }
        public DateTime ChangeDate { get; set; }
        public string ChangeFrequency { get; set; }
        public string Priority { get; set; }
    }
}
