using Microsoft.AspNetCore.Mvc;
using UdemyCarBook.WebUI.Services;
using UdemyCarBook.WebUI.ViewModels;

namespace UdemyCarBook.WebUI.ViewComponents
{
    public class SiteFooterViewComponent : ViewComponent
    {
        private readonly IFooterAdressService _footerAdressService;
        private readonly ISocialMediaService _socialMediaService;

        public SiteFooterViewComponent(IFooterAdressService footerAdressService, ISocialMediaService socialMediaService)
        {
            _footerAdressService = footerAdressService;
            _socialMediaService = socialMediaService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var addresses = await _footerAdressService.GetAllAsync();
            var socialMedias = await _socialMediaService.GetAllAsync();

            var model = new SiteFooterViewModel
            {
                Address = addresses.FirstOrDefault(),
                SocialMedias = socialMedias
            };

            return View(model);
        }
    }
}
