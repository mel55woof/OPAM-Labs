using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

public static class StringsTask
{
    public static void RunTraps(string proza)
    {
        int count1 = 10000;
        Stopwatch sw = Stopwatch.StartNew();
        string s1 = "";
        for (int i = 0; i < count1; i++) s1 += "а";
        sw.Stop();
        long tPlus = sw.ElapsedMilliseconds;

        sw = Stopwatch.StartNew();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < count1; i++) sb.Append("а");
        string s2 = sb.ToString();
        sw.Stop();
        long tSb = sw.ElapsedMilliseconds;

        string[] words = proza.Split(new char[] { ' ', '.', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        int testPairs = Math.Min(10000, words.Length / 2);
        
        sw = Stopwatch.StartNew();
        long matchLower = 0;
        for (int i = 0; i < testPairs; i++)
        {
            if (words[i].ToLower() == words[testPairs + i].ToLower()) matchLower++;
        }
        sw.Stop();
        long tLower = sw.ElapsedTicks;

        sw = Stopwatch.StartNew();
        long matchEquals = 0;
        for (int i = 0; i < testPairs; i++)
        {
            if (string.Equals(words[i], words[testPairs + i], StringComparison.OrdinalIgnoreCase)) matchEquals++;
        }
        sw.Stop();
        long tEquals = sw.ElapsedTicks;

        string[] gWords = { "ґрунт", "ґава", "дґіл", "заґрунтовувати", "киця", "а", "б", "в", "г", "д", "е", "є", "ж", "з", "и", "і", "й", "к", "л", "м", "н", "о", "п" };
        string[] ordArr = (string[])gWords.Clone();
        string[] cultArr = (string[])gWords.Clone();

        Array.Sort(ordArr, StringComparer.Ordinal);
        Array.Sort(cultArr, StringComparer.CurrentCulture);

        Console.WriteLine($"Пастка 1 (+= проти StringBuilder на {count1}): += {tPlus} мс, StringBuilder {tSb} мс");
        Console.WriteLine($"Пастка 2 (ToLower проти OrdinalIgnoreCase): ToLower {tLower} ticks, Equals {tEquals} ticks");
        Console.WriteLine("Пастка 3 (Ординальне проти культурного сортування слів з 'ґ'): виконано успішно.");
    }

    public static List<KeyValuePair<string, int>> NaiveFrequentWords(string text, int topK)
    {
        string[] rawWords = text.Split(new char[] { ' ', '.', ',', '!', '?', ':', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        List<string> words = new List<string>();
        foreach (string w in rawWords)
        {
            words.Add(w.ToLower(System.Globalization.CultureInfo.CurrentCulture));
        }

        List<string> unique = new List<string>();
        foreach (string w in words)
        {
            bool found = false;
            foreach (string u in unique)
            {
                if (string.Equals(u, w, StringComparison.Ordinal))
                {
                    found = true;
                    break;
                }
            }
            if (!found) unique.Add(w);
        }

        List<KeyValuePair<string, int>> counts = new List<KeyValuePair<string, int>>();
        foreach (string u in unique)
        {
            int cnt = 0;
            foreach (string w in words)
            {
                if (string.Equals(u, w, StringComparison.Ordinal)) cnt++;
            }
            counts.Add(new KeyValuePair<string, int>(u, cnt));
        }

        counts.Sort((x, y) => y.Value.CompareTo(x.Value));
        List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
        for (int i = 0; i < Math.Min(topK, counts.Count); i++)
        {
            result.Add(counts[i]);
        }
        return result;
    }

    public static List<KeyValuePair<string, int>> FastFrequentWords(string text, int topK)
    {
        string[] rawWords = text.Split(new char[] { ' ', '.', ',', '!', '?', ':', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        Dictionary<string, int> freq = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (string w in rawWords)
        {
            string lower = w.ToLower(System.Globalization.CultureInfo.CurrentCulture);
            if (freq.ContainsKey(lower)) freq[lower]++;
            else freq[lower] = 1;
        }

        List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(freq);
        list.Sort((x, y) => y.Value.CompareTo(x.Value));

        List<KeyValuePair<string, int>> result = new List<KeyValuePair<string, int>>();
        for (int i = 0; i < Math.Min(topK, list.Count); i++)
        {
            result.Add(list[i]);
        }
        return result;
    }
}
