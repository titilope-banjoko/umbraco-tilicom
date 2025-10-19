namespace Tilicom.Persistence.ViewModels.Media
{
    public class AlternateLinkViewModel
    {
        public AlternateLinkViewModel()
        {
            LanguageCulture = string.Empty;
            Url = string.Empty;
        }

        public string LanguageCulture { get; set; }
        public string Url { get; set; }
    }
}
