using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface IBannerService
    {
        Task<List<BannerDto>> GetAllAsync();
    }

    public class BannerService : IBannerService
    {
        private readonly HttpClientService _httpClientService;
        public BannerService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<BannerDto>> GetAllAsync()
        {
            var response = await _httpClientService.Client.GetAsync("Banners");
            if (!response.IsSuccessStatusCode) return new List<BannerDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<BannerDto>>(json, JsonOptionsProvider.Default) ?? new List<BannerDto>();
        }
    }
}
