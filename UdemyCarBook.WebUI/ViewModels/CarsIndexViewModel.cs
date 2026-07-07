using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.ViewModels
{
    public class CarsIndexViewModel
    {
        public List<CarDto> Cars { get; set; } = new();
        public List<BrandDto> Brands { get; set; } = new();
        public int? SelectedBrandId { get; set; }
    }
}
