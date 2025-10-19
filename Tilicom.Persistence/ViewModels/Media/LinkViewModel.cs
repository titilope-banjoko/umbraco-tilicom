namespace Tilicom.Persistence.ViewModels.Media
{
    public class LinkViewModel
    {
        public LinkViewModel()
        {
            Url = string.Empty;
            Text = string.Empty;
            Target = string.Empty;
        }

        public string Url { get; set; }
        public string Text { get; set; }
        public string Target { get; set; }
    }
}
