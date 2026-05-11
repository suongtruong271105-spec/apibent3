namespace FontendRazorPage.Models
{
    public class DictionaryViewModel
    {
        public string Word { get; set; }
        public string VietnameseWord { get; set; }
        public string Phonetic { get; set; }
        public string ImageUrl { get; set; }
        public List<PhoneticDto> Phonetics { get; set; }
        public List<MeaningDto> Meanings { get; set; }
    }

    public class PhoneticDto
    {
        public string Text { get; set; }
        public string Audio { get; set; }
    }

    public class MeaningDto
    {
        public string PartOfSpeech { get; set; }
        public string TranslatedMeaning { get; set; }
        public List<DefinitionDto> Definitions { get; set; }
    }

    public class DefinitionDto
    {
        public string Definition { get; set; }
        public string Example { get; set; }
        public string TranslatedDefinition { get; set; }
    }
}
