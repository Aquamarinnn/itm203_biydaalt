using System.Text;

namespace WinFormsApp1
{
    internal static class HangulRomanization
    {
        private const int FirstSyllable = 0xAC00;
        private const int LastSyllable = 0xD7A3;
        private const int FinalCount = 28;
        private const int VowelCount = 21;

        private static readonly string[] Initials =
            ["g", "kk", "n", "d", "tt", "r", "m", "b", "pp", "s", "ss", "", "j", "jj", "ch", "k", "t", "p", "h"];
        private static readonly string[] Vowels =
            ["a", "ae", "ya", "yae", "eo", "e", "yeo", "ye", "o", "wa", "wae", "oe", "yo", "u", "wo", "we", "wi", "yu", "eu", "ui", "i"];
        private static readonly string[] Finals =
            ["", "k", "k", "k", "n", "n", "n", "t", "l", "k", "m", "p", "l", "l", "p", "l", "m", "p", "p", "t", "t", "ng", "t", "t", "k", "t", "p", "t"];
        private static readonly string?[] LinkingInitials =
            [null, "g", "kk", null, "n", null, null, "d", "r", null, null, null, null, null, null, null, "m", "b", null, "s", "ss", null, "j", "ch", "k", "t", "p", null];

        public static string Suggest(string korean)
        {
            string text = korean.Normalize();
            var result = new StringBuilder();
            bool containsHangul = false;
            string? linkedInitial = null;

            for (int index = 0; index < text.Length; index++)
            {
                char character = text[index];
                if (character is < (char)FirstSyllable or > (char)LastSyllable)
                {
                    result.Append(character);
                    continue;
                }

                containsHangul = true;
                int syllable = character - FirstSyllable;
                int final = syllable % FinalCount;
                int vowel = syllable / FinalCount % VowelCount;
                int initial = syllable / (FinalCount * VowelCount);
                result.Append(linkedInitial ?? Initials[initial]);
                result.Append(Vowels[vowel]);

                // A single final may move to the next syllable when its initial is silent ㅇ.
                linkedInitial = index + 1 < text.Length && HasSilentInitial(text[index + 1])
                    ? LinkingInitials[final]
                    : null;
                if (linkedInitial is null)
                {
                    result.Append(Finals[final]);
                }
            }

            return containsHangul ? result.ToString() : "";
        }

        private static bool HasSilentInitial(char syllable) =>
            syllable >= FirstSyllable && syllable <= LastSyllable
            && (syllable - FirstSyllable) / (FinalCount * VowelCount) == 11;
    }
}
