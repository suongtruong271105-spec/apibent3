using Microsoft.AspNetCore.Mvc;
using BackEndAPI.Interfaces;

namespace BackEndAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DictionaryController : ControllerBase
    {
        private readonly IDictionaryService _dictionaryService;

        public DictionaryController(IDictionaryService dictionaryService)
        {
            _dictionaryService = dictionaryService;
        }

        [HttpGet("{word}")]
        public async Task<IActionResult> Lookup(string word)
        {
            var result = await _dictionaryService.GetDefinitionAsync(word);
            if (result == null) return NotFound(new { message = "Không tìm thấy từ này trong từ điển." });

            return Ok(result);
        }

        [HttpGet("image/{word}")]
        public async Task<IActionResult> GetOnlyImage(string word)
        {
            var imageUrl = await _dictionaryService.GetImageUrlAsync(word);

            if (string.IsNullOrEmpty(imageUrl))
            {
                return NotFound(new { message = "Không tìm thấy hình ảnh minh họa cho từ này." });
            }

            return Ok(new { word = word, url = imageUrl });
        }



        [HttpGet("full/{word}")]
        public async Task<IActionResult> GetFullDictionaryData(string word)
        {
            var result = await _dictionaryService.GetDefinitionAsync(word);

            if (result == null || !result.Any())
            {
                return NotFound(new { message = $"Không tìm thấy thông tin cho từ: {word}" });
            }

            return Ok(result);
        }


        //[HttpGet("{word}/image")]
        //public async Task<IActionResult> GetImage(string word)
        //{
        //    var imageUrl = await _dictionaryService.GetImageUrlAsync(word);
        //    if (string.IsNullOrEmpty(imageUrl)) return NotFound(new { message = "Không tìm thấy hình ảnh cho từ này." });
        //    return Ok(new { imageUrl });
        //}

        // 2. Hàm lấy riêng link ảnh từ Pexels
        // Endpoint: GET /api/Dictionary/image/{word}
    }
}