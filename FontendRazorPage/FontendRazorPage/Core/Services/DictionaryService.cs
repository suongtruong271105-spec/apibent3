using FontendRazorPage.Models;

namespace FontendRazorPage.Core.Services
{
    public class DictionaryService
    {
        private readonly HttpClient _http;
        public DictionaryService(HttpClient http) { 
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7209/api/");
        }

        public async Task<List<DictionaryViewModel>> GetFullDataAsync(string word)
        {
            // URL này phải khớp với Backend của ní (https://localhost:7289/api/Dictionary/full/...)
            return await _http.GetFromJsonAsync<List<DictionaryViewModel>>($"Dictionary/full/{word}");
        }
    }
}
