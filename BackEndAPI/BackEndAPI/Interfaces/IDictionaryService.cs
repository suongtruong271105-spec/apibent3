using BackEndAPI.DTOs;

namespace BackEndAPI.Interfaces
{
    public interface IDictionaryService
    {
        Task<List<DictionaryResultDto>> GetDefinitionAsync(string word);

        Task<string> GetImageUrlAsync(string word);

        //Task<List<DictionaryResultDto>> GetFullDictionaryDataAsync(string word);
    }
}