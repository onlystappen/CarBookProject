using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.ViewModels
{
    public class SiteFooterViewModel
    {
        public FooterAdressDto Address { get; set; }
        public List<SocialMediaDto> SocialMedias { get; set; } = new();
    }
}
