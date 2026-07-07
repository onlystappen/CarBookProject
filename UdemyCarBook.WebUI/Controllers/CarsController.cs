using Microsoft.AspNetCore.Mvc;
using UdemyCarBook.WebUI.Services;
using UdemyCarBook.WebUI.ViewModels;

namespace UdemyCarBook.WebUI.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarService _carService;
        private readonly IBrandService _brandService;

        public CarsController(ICarService carService, IBrandService brandService)
        {
            _carService = carService;
            _brandService = brandService;
        }

        public async Task<IActionResult> Index(int? brandId)
        {
            var cars = await _carService.GetAllWithBrandAsync();
            var brands = await _brandService.GetAllAsync();

            if (brandId.HasValue)
            {
                cars = cars.Where(c => c.BrandID == brandId.Value).ToList();
            }

            var model = new CarsIndexViewModel
            {
                Cars = cars,
                Brands = brands,
                SelectedBrandId = brandId
            };

            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var car = await _carService.GetByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }

            // Marka adını göstermek için listeden eşleştiriyoruz (detay endpoint'i marka bilgisini döndürmüyor)
            var carsWithBrand = await _carService.GetAllWithBrandAsync();
            ViewBag.BrandName = carsWithBrand.FirstOrDefault(c => c.CarID == id)?.BrandName;

            return View(car);
        }
    }
}
