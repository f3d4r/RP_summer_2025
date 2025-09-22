using System.Text.RegularExpressions;

namespace StringLib;

public static class TextUtil
{
    public static List<string> SplitIntoWords(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return [];
        }

        // Регулярное выражение для поиска слов:
        // - Слово начинается и заканчивается на букву.
        // - Может содержать апострофы и дефисы внутри.
        // - Не содержит чисел или знаков препинания.
        const string pattern = @"\p{L}+(?:[\-\']\p{L}+)*";
        Regex regex = new(pattern, RegexOptions.Compiled);

        return regex.Matches(text)
            .Select(match => match.Value)
            .ToList();
    }

    public static bool IsConsonant(char c)
    {
        const string consonants = "bcdfghjklmnpqrstvwxzбвгджзйклмнпрстфхцчшщ";
        char lower = char.ToLower(c);
        return consonants.Contains(lower);
    }

    public static int CountConsonants(string text)
    {
        List<string> words = SplitIntoWords(text);

        int count = 0;
        foreach (string word in words)
        {
            foreach (char c in word)
            {
                if (IsConsonant(c))
                {
                    count++;
                }
            }
        }

        return count;
    }
}