using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface ITestimonialService
    {
        Task<List<TestimonialDto>> GetAllAsync();
    }

    public class TestimonialService : ITestimonialService
    {
        private readonly HttpClientService _httpClientService;
        public TestimonialService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<TestimonialDto>> GetAllAsync()
        {
            var response = await _httpClientService.Client.GetAsync("Testimonials");
            if (!response.IsSuccessStatusCode) return new List<TestimonialDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<TestimonialDto>>(json, JsonOptionsProvider.Default) ?? new List<TestimonialDto>();
        }
    }
}
