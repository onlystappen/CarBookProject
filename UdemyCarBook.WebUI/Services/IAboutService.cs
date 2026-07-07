using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface IAboutService
    {
        Task<List<AboutDto>> GetAllAsync();
    }

    public class AboutService : IAboutService
    {
        private readonly HttpClientService _httpClientService;
        public AboutService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<AboutDto>> GetAllAsync()
        {
            var response = await _httpClientService.Client.GetAsync("Abouts");
            if (!response.IsSuccessStatusCode) return new List<AboutDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<AboutDto>>(json, JsonOptionsProvider.Default) ?? new List<AboutDto>();
        }
    }
}
