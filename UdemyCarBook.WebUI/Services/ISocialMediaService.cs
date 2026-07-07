using UdemyCarBook.WebUI.Dtos;

namespace UdemyCarBook.WebUI.Services
{
    public interface ISocialMediaService
    {
        Task<List<SocialMediaDto>> GetAllAsync();
    }

    public class SocialMediaService : ISocialMediaService
    {
        private readonly HttpClientService _httpClientService;
        public SocialMediaService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<List<SocialMediaDto>> GetAllAsync()
        {
            var response = await _httpClientService.Client.GetAsync("SocialMedias");
            if (!response.IsSuccessStatusCode) return new List<SocialMediaDto>();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<List<SocialMediaDto>>(json, JsonOptionsProvider.Default) ?? new List<SocialMediaDto>();
        }
    }
}
