using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface IFooterAdressService
    {
        Task<List<FooterAdressDto>> GetAllAsync();
    }

    public class FooterAdressService : IFooterAdressService
    {
        private readonly HttpClientService _httpClientService;
        public FooterAdressService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<FooterAdressDto>> GetAllAsync()
        {
            var response = await _httpClientService.Client.GetAsync("FooterAdresses");
            if (!response.IsSuccessStatusCode) return new List<FooterAdressDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<FooterAdressDto>>(json, JsonOptionsProvider.Default) ?? new List<FooterAdressDto>();
        }
    }
}
