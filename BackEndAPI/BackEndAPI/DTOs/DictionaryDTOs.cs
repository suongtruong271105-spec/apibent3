namespace BackEndAPI.DTOs
{
    public class DictionaryResultDto
    {
        public string Word { get; set; }
        public string VietnameseWord { get; set; } // Trường mới để lưu nghĩa tiếng Việt ngắn gọn
        public string Phonetic { get; set; }
        public List<PhoneticDto> Phonetics { get; set; }
        public List<MeaningDto> Meanings { get; set; }
        public string ImageUrl { get; set; }
    }

    public class PhoneticDto
    {
        public string Text { get; set; }
        public string Audio { get; set; } // Link file .mp3 nằm ở đây
    }

    public class MeaningDto
    {
        public string PartOfSpeech { get; set; }
        public List<DefinitionDto> Definitions { get; set; }
        public string TranslatedMeaning { get; set; } // Dùng để chứa nghĩa tiếng Việt sau khi dịch
    }

    public class DefinitionDto
    {
        public string Definition { get; set; }
        public string Example { get; set; }
        public string TranslatedDefinition { get; set; } // Dịch cả định nghĩa nếu cần
    }

    public class PexelsResponse
    {
        public List<PexelsPhoto> Photos { get; set; }
    }

    public class PexelsPhoto
    {
        public PexelsSrc Src { get; set; }
    }

    public class PexelsSrc
    {
        public string Medium { get; set; } // Link ảnh chất lượng vừa phải, load rất nhanh
    }
}
