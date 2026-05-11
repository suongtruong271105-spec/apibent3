using FontendRazorPage.Core.Services;
using FontendRazorPage.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FontendRazorPage.Pages.Features.Dictionary
{
    public class IndexModel : PageModel
    {
        private readonly DictionaryService _service;
        public IndexModel(DictionaryService service) { _service = service; }

        public List<DictionaryViewModel> DictionaryData { get; set; }
        public string SearchWord { get; set; }

        public async Task OnGetAsync(string word)
        {
            if (!string.IsNullOrEmpty(word))
            {
                SearchWord = word;
                DictionaryData = await _service.GetFullDataAsync(word);
            }
        }
    }
}