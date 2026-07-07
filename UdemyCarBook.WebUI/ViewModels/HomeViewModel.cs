using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.ViewModels
{
    public class HomeViewModel
    {
        public BannerDto Banner { get; set; }
        public AboutDto About { get; set; }
        public List<ServiceDto> Services { get; set; } = new();
        public List<CarDto> FeaturedCars { get; set; } = new();
        public List<TestimonialDto> Testimonials { get; set; } = new();
    }
}
