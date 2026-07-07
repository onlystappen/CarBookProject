using System.Text.Json;

namespace UdemyCarBook.WebUI.Services
{
    public static class JsonOptionsProvider
    {
        // API camelCase JSON döndürüyor, deserialize ederken case-insensitive okuyoruz.
        public static readonly JsonSerializerOptions Default = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }
}
