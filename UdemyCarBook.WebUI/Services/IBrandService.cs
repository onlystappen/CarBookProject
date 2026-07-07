using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface IBrandService
    {
        Task<List<BrandDto>> GetAllAsync();
    }

    public class BrandService : IBrandService
    {
        private readonly HttpClientService _httpClientService;
        public BrandService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<BrandDto>> GetAllAsync()
        {
            var response = await _httpClientService.Client.GetAsync("Brands");
            if (!response.IsSuccessStatusCode) return new List<BrandDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<BrandDto>>(json, JsonOptionsProvider.Default) ?? new List<BrandDto>();
        }
    }
}
