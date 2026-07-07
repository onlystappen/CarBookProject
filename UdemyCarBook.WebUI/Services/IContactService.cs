using UdemyCarBook.WebUI.Dtos;
using System.Text;
using System.Text.Json;

namespace UdemyCarBook.WebUI.Services
{
    public interface IContactService
    {
        Task<bool> CreateAsync(ContactCreateDto dto);
    }

    public class ContactService : IContactService
    {
        private readonly HttpClientService _httpClientService;
        public ContactService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public async Task<bool> CreateAsync(ContactCreateDto dto)
        {
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClientService.Client.PostAsync("Contacts", content);
            return response.IsSuccessStatusCode;
        }
    }
}
