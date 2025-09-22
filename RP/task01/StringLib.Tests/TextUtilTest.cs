using StringLib;

using static System.Net.Mime.MediaTypeNames;

namespace StringLib.Tests;

public class TextUtilTest
{
    [Theory]
    [MemberData(nameof(SplitIntoWordParams))]
    public void Can_split_into_words(string input, string[] expected)
    {
        List<string> result = TextUtil.SplitIntoWords(input);
        Assert.Equal(expected, result);
    }

    public static TheoryData<string, string[]> SplitIntoWordParams()
    {
        return new TheoryData<string, string[]>
        {
            // Апостроф считается частью слова
            { "Can't do that", ["Can't", "do", "that"] },

            // Буква "Ё" считается частью слова
            { "Ёжик в тумане", ["Ёжик", "в", "тумане"] },
            { "Уж замуж невтерпёж", ["Уж", "замуж", "невтерпёж"] },

            // Дефис в середине считается частью слова
            { "Что-нибудь хорошее", ["Что-нибудь", "хорошее"] },
            { "mother-in-law's", ["mother-in-law's"] },
            { "up-to-date", ["up-to-date"] },
            { "Привет-пока", ["Привет-пока"] },

            // Слова из одной буквы допускаются
            { "Ну и о чём речь?", ["Ну", "и", "о", "чём", "речь"] },

            // Смена регистра не мешает разделению на слова
            { "HeLLo WoRLd", ["HeLLo", "WoRLd"] },
            { "UpperCamelCase or lowerCamelCase?", ["UpperCamelCase", "or", "lowerCamelCase"] },

            // Цифры не считаются частью слова
            { "word123", ["word"] },
            { "123word", ["word"] },
            { "word123abc", ["word", "abc"] },

            // Знаки препинания не считаются частью слова
            { "C# is awesome", ["C", "is", "awesome"] },
            { "Hello, мир!", ["Hello", "мир"] },
            { "Много   пробелов", ["Много", "пробелов"] },

            // Пустые строки, пробелы, знаки препинания
            { null!, [] },
            { "", [] },
            { "   \t\n", [] },
            { "!@#$%^&*() 12345", [] },
            { "\"", [] },

            // Пограничные случаи с апострофами и дефисами
            { "-привет", ["привет"] },
            { "привет-", ["привет"] },
            { "'hello", ["hello"] },
            { "hello'", ["hello"] },
            { "--привет--", ["привет"] },
            { "''hello''", ["hello"] },
            { "'a-b'", ["a-b"] },
            { "--", [] },
            { "'", [] },
        };
    }

    [Theory]
    [MemberData(nameof(IsConsonant))]
    public void Is_сonsonant_for_various_inputs(char c, bool expected)
    {
        bool result = TextUtil.IsConsonant(c);
        Assert.Equal(expected, result);
    }

    public static TheoryData<char, bool> IsConsonant()
    {
        return new TheoryData<char, bool>
        {
            // Строчные буквы
            { 'b', true },
            { 'a', false },
            { 'ё', false },
            { 'д', true },

            // Заглавные буквы
            { 'B', true },
            { 'A', false },
            { 'Ё', false },
            { 'Д', true },
        };
    }

    [Theory]
    [MemberData(nameof(CountConsonants))]
    public void Can_count_consonants(string input, int expected)
    {
        int result = TextUtil.CountConsonants(input);
        Assert.Equal(expected, result);
    }

    public static TheoryData<string, int> CountConsonants()
    {
        return new TheoryData<string, int>
        {
            // Английские согласные
            { "Cant do that", 7 },

            // Русские согласные
            { "Ёжик в тумане", 6 },

            // Английские и русские согласные
            { "Ну и о чём речь? What is it about?", 12 },

            // Смена регистра не мешает определению согласных
            { "HeLLo WoRLd ПРивет МиР", 13 },

            // Слова из одной буквы
            { "a e i o u d c b w в г д ж", 8 },

            // Пустые строки, пробелы, знаки препинания
            { null!, 0 },
            { "", 0 },
            { "   \t\n", 0 },
            { "!@#$%^&*() 12345", 0 },
            { "\"", 0 },

            // Дефисы не мешают определению согласных
            { "'a-b'", 1 },
            { "--", 0 },
        };
    }
}