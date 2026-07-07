using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface IServiceService
    {
        Task<List<ServiceDto>> GetAllAsync();
    }

    public class ServiceService : IServiceService
    {
        private readonly HttpClientService _httpClientService;
        public ServiceService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<ServiceDto>> GetAllAsync()
        {
            var response = await _httpClientService.Client.GetAsync("Services");
            if (!response.IsSuccessStatusCode) return new List<ServiceDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<ServiceDto>>(json, JsonOptionsProvider.Default) ?? new List<ServiceDto>();
        }
    }
}
