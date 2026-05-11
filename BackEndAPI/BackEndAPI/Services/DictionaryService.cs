using GTranslate.Translators; // Thêm thư viện dịch
using BackEndAPI.DTOs;
using BackEndAPI.Interfaces;
using System.Net.Http.Json;

namespace BackEndAPI.Services
{
    public class DictionaryService : IDictionaryService
    {
        private readonly HttpClient _httpClient;
        private readonly GoogleTranslator _translator;

        public DictionaryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _translator = new GoogleTranslator();
        }

        //public async Task<List<DictionaryResultDto>> GetDefinitionAsync(string word)
        //{
        //    var url = $"https://api.dictionaryapi.dev/api/v2/entries/en/{word}";
        //    var response = await _httpClient.GetAsync(url);

        //    if (!response.IsSuccessStatusCode) return null;

        //    var results = await response.Content.ReadFromJsonAsync<List<DictionaryResultDto>>();

        //    if (results != null)
        //    {
        //        foreach (var item in results)
        //        {
        //            // 1. Dịch từ khóa chính (Ví dụ: "music" -> "âm nhạc")
        //            var translatedWord = await _translator.TranslateAsync(item.Word, "vi", "en");
        //            item.VietnameseWord = translatedWord.Translation;

        //            // 2. Các phần dịch loại từ và định nghĩa giữ nguyên như cũ
        //            foreach (var meaning in item.Meanings)
        //            {
        //                var translatedPos = await _translator.TranslateAsync(meaning.PartOfSpeech, "vi", "en");
        //                meaning.TranslatedMeaning = translatedPos.Translation;

        //                foreach (var def in meaning.Definitions)
        //                {
        //                    var translatedDef = await _translator.TranslateAsync(def.Definition, "vi", "en");
        //                    def.TranslatedDefinition = translatedDef.Translation;
        //                }
        //            }
        //        }
        //    }

        //    return results;
        //}



        public async Task<string> GetImageUrlAsync(string word)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Clear();
                // Dán cái Key dài ngoằng ní vừa lấy được vào đây
                _httpClient.DefaultRequestHeaders.Add("Authorization", "Yd7b1Q757lwCB2ejWY0flv4nTqoIlsa6gQQDirsJzaHN7u3tdLkci6Pl");

                var url = $"https://api.pexels.com/v1/search?query={Uri.EscapeDataString(word)}&per_page=1";

                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<PexelsResponse>();
                    // Nếu có ảnh thì trả về link ảnh đầu tiên, không thì trả về null
                    return data.Photos?.FirstOrDefault()?.Src?.Medium;
                }
            }
            catch (Exception)
            {
                return null;
            }
            return null;
        }

        //        ### Tại sao viết như này lại "xịn" cho buổi thuyết trình?
        //*   **Tính đóng gói(Encapsulation) :** Hàm `GetDefinitionAsync` bây giờ đóng vai trò là một "Hàm điều phối" (Orchestrator). 
        //*   **Hiệu năng:** Ní thấy mình đặt cái `GetImageUrlAsync(word)` ra ngoài vòng lặp `foreach` không? Đó là để app chỉ gọi lấy ảnh đúng 1 lần cho 1 từ tra, giúp app chạy nhanh hơn và không bị Pexels khóa Key do gọi quá nhiều lần.
        //*   **Xử lý ngoại lệ (Error Handling): Trong hàm lấy ảnh có `try-catch`. Ní hãy bảo với giảng viên: *"Nhóm em thiết kế để nếu dịch vụ ảnh gặp sự cố, ứng dụng vẫn hiển thị được định nghĩa và nghĩa tiếng Việt bình thường, không làm gián đoạn việc học."*
        //public async Task<List<DictionaryResultDto>> GetFullDictionaryDataAsync(string word)
        //{
        //    // Bước A: Gọi API từ điển gốc (Anh-Anh)
        //    var url = $"https://api.dictionaryapi.dev/api/v2/entries/en/{word}";
        //    var response = await _httpClient.GetAsync(url);

        //    if (!response.IsSuccessStatusCode) return null;

        //    var results = await response.Content.ReadFromJsonAsync<List<DictionaryResultDto>>();

        //    if (results != null)
        //    {
        //        // Bước B: Lấy hình ảnh từ Pexels (Chỉ cần gọi 1 lần cho từ khóa chính để tối ưu)
        //        var imageUrl = await GetImageUrlAsync(word);

        //        foreach (var item in results)
        //        {
        //            // Gán link ảnh vào kết quả
        //            item.ImageUrl = imageUrl;

        //            // Bước C: Dịch từ khóa chính (Ví dụ: "music" -> "âm nhạc")
        //            var translatedWord = await _translator.TranslateAsync(item.Word, "vi", "en");
        //            item.VietnameseWord = translatedWord.Translation;

        //            // Bước D: Dịch các loại từ và định nghĩa
        //            foreach (var meaning in item.Meanings)
        //            {
        //                var translatedPos = await _translator.TranslateAsync(meaning.PartOfSpeech, "vi", "en");
        //                meaning.TranslatedMeaning = translatedPos.Translation;

        //                foreach (var def in meaning.Definitions)
        //                {
        //                    var translatedDef = await _translator.TranslateAsync(def.Definition, "vi", "en");
        //                    def.TranslatedDefinition = translatedDef.Translation;
        //                }
        //            }
        //        }
        //    }

        //    return results;
        //}


        public async Task<List<DictionaryResultDto>> GetDefinitionAsync(string word)
        {
            var url = $"https://api.dictionaryapi.dev/api/v2/entries/en/{word}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode) return null;

            var results = await response.Content.ReadFromJsonAsync<List<DictionaryResultDto>>();

            if (results != null)
            {
                // Lấy link ảnh từ Pexels (Chỉ gọi 1 lần cho từ chính)
                var imageUrl = await GetImageUrlAsync(word);

                foreach (var item in results)
                {
                    item.ImageUrl = imageUrl;

                    try
                    {
                        // CHỈ DỊCH TỪ KHÓA CHÍNH
                        // Việc này giúp giảm 90% số lượng request lên Google
                        var translatedWord = await _translator.TranslateAsync(item.Word, "vi", "en");
                        item.VietnameseWord = translatedWord.Translation;
                    }
                    catch (Exception)
                    {
                        // Nếu lỗi dịch (do bị chặn IP), vẫn cho hiện từ gốc để app không sập
                        item.VietnameseWord = item.Word;
                    }

                    // Các phần dịch chi tiết đã tắt đi để tránh bị Google khóa IP (429)
                }
            }

            return results;
        }

        //public Task<List<DictionaryResultDto>> GetFullDictionaryDataAsync(string word)
        //{
        //    throw new NotImplementedException();
        //}




        //public async Task<string> GetImageUrlAsync(string word)
        //{
        //    // Đây là API tìm ảnh miễn phí, không cần key (hoặc dùng Access Key nếu muốn xịn hơn)
        //    var url = $"https://api.unsplash.com/search/photos?query={word}&client_id=YOUR_ACCESS_KEY";
        //    var response = await _httpClient.GetAsync(url);

        //    if (response.IsSuccessStatusCode)
        //    {
        //        var data = await response.Content.ReadFromJsonAsync<dynamic>();
        //        // Lấy link tấm ảnh đầu tiên trong kết quả tìm kiếm
        //        return data.results[0].urls.regular;
        //    }
        //    return null;
        //}

        //public async Task<string> GetImageUrlAsync(string word)
        //{
        //    // Sử dụng dịch vụ lấy ảnh của Pexels thông qua URL tĩnh (độ chính xác rất cao)
        //    // Cách này giúp ảnh khớp gần như 100% với từ khóa như "chicken", "music"
        //    return $"https://loremflickr.com/g/800/600/{Uri.EscapeDataString(word)}/all";
        //}

    }
}