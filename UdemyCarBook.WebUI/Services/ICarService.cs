using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface ICarService
    {
        Task<List<CarDto>> GetAllWithBrandAsync();
        Task<CarDetailDto> GetByIdAsync(int id);
    }

    public class CarService : ICarService
    {
        private readonly HttpClientService _httpClientService;
        public CarService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<CarDto>> GetAllWithBrandAsync()
        {
            var response = await _httpClientService.Client.GetAsync("Cars/GetCarWithBrand");
            if (!response.IsSuccessStatusCode) return new List<CarDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<CarDto>>(json, JsonOptionsProvider.Default) ?? new List<CarDto>();
        }

        public async Task<CarDetailDto> GetByIdAsync(int id)
        {
            var response = await _httpClientService.Client.GetAsync($"Cars/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<CarDetailDto>(json, JsonOptionsProvider.Default);
        }
    }
}
