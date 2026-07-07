using Microsoft.AspNetCore.Mvc;
using UdemyCarBook.WebUI.Services;
using UdemyCarBook.WebUI.ViewModels;

namespace UdemyCarBook.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBannerService _bannerService;
        private readonly IAboutService _aboutService;
        private readonly IServiceService _serviceService;
        private readonly ICarService _carService;
        private readonly ITestimonialService _testimonialService;

        public HomeController(
            IBannerService bannerService,
            IAboutService aboutService,
            IServiceService serviceService,
            ICarService carService,
            ITestimonialService testimonialService)
        {
            _bannerService = bannerService;
            _aboutService = aboutService;
            _serviceService = serviceService;
            _carService = carService;
            _testimonialService = testimonialService;
        }

        public async Task<IActionResult> Index()
        {
            var banners = await _bannerService.GetAllAsync();
            var abouts = await _aboutService.GetAllAsync();
            var services = await _serviceService.GetAllAsync();
            var cars = await _carService.GetAllWithBrandAsync();
            var testimonials = await _testimonialService.GetAllAsync();

            var model = new HomeViewModel
            {
                Banner = banners.FirstOrDefault(),
                About = abouts.FirstOrDefault(),
                Services = services,
                FeaturedCars = cars.Take(6).ToList(),
                Testimonials = testimonials
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
