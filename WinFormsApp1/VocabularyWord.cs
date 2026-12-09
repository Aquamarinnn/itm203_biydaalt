using System.Text.Json.Serialization;

namespace WinFormsApp1
{
    internal sealed record VocabularyWord(string Korean, string Mongolian, string? Pronunciation = null, byte[]? Photo = null)
    {
        [JsonIgnore]
        public string DisplayPronunciation => string.IsNullOrWhiteSpace(Pronunciation)
            ? HangulRomanization.Suggest(Korean)
            : Pronunciation;
    }
}
