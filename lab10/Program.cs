using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        int N = 16;
        int K = 1;
        int a = N % 3;
        int b = N % 4;
        int c = N % 5;

        Console.WriteLine($"N = {N}, K = {K}, a = {a}, b = {b}, c = {c}");

        string proza = File.Exists("proza.txt") ? File.ReadAllText("proza.txt", Encoding.UTF8) : "";
        if (proza.Length < 50000)
        {
            Random textRnd = new Random(N);
            string[] vocab = {
                "Україна", "вільна", "держава", "земля", "рідна", "мова", "слово", "пісня", "історія", "народ",
                "волю", "сила", "правда", "честь", "слава", "світло", "небо", "сонце", "поле", "річка",
                "гора", "ліс", "степ", "море", "місто", "село", "хата", "родина", "мати", "батько",
                "син", "дочка", "брат", "сестра", "друг", "товариш", "праця", "наука", "освіта", "книга",
                "думка", "мрія", "надія", "віра", "любов", "життя", "час", "шлях", "дорога", "крок",
                "справа", "мета", "успіх", "перемога", "мир", "спокій", "радість", "щастя", "добро", "краса",
                "весна", "літо", "осінь", "зима", "день", "ніч", "ранок", "вечір", "вітер", "дощ",
                "сніг", "хмара", "зірка", "місяць", "вогонь", "вода", "повітря", "камінь", "дерево", "квітка",
                "птах", "звір", "риба", "хліб", "сіль", "мед", "молоко", "яблуко", "вишня", "калина",
                "верба", "дуб", "тополя", "соловей", "лелека", "орел", "кінь", "сокіл", "серце", "душа"
            };
            StringBuilder sb = new StringBuilder(60000);
            int idx = 0;
            while (sb.Length < 55000)
            {
                string w = vocab[textRnd.Next(vocab.Length)];
                sb.Append(w);
                idx++;
                if (idx % 12 == 0) sb.Append(". ");
                else if (idx % 5 == 0) sb.Append(", ");
                else sb.Append(' ');
            }
            sb.Append("фінал.");
            proza = sb.ToString();
            File.WriteAllText("proza.txt", proza, Encoding.UTF8);
        }

        Console.WriteLine("\n=== ЗАВДАННЯ 1: Пастки ===");
        RunTraps(proza);

        Console.WriteLine("\n=== ЗАВДАННЯ 2: K найчастіших слів (a = 1) ===");
        int topK = K % 7 + 5;
        int[] lens = { 1000, 10000, 50000 };
        Console.WriteLine("| Символів | Наївно, мс | Швидко, мс | У скільки разів |");
        Console.WriteLine("|---|---|---|---|");
        foreach (int len in lens)
        {
            string subText = proza.Substring(0, len);

            var checkNaive = StringsTask.NaiveFrequentWords(subText, topK);
            var checkFast = StringsTask.FastFrequentWords(subText, topK);

            double t1 = MeasureBest(() => StringsTask.NaiveFrequentWords(subText, topK));
            double t2 = MeasureBest(() => StringsTask.FastFrequentWords(subText, topK));
            double ratio = t2 > 0 ? t1 / t2 : 0;

            Console.WriteLine($"| {len} | {t1:F2} | {t2:F2} | {ratio:F1}x |");
        }

        Console.WriteLine("\n=== ЗАВДАННЯ 3: Пошук підрядка ===");
        string text50k = proza.Substring(0, 50000);
        string wordFound = "фінал";
        string wordMissing = "кібернетика";

        int comp1 = 0, comp2 = 0, comp3 = 0;
        int pos1 = SearchTask.NaiveIndexOf(text50k, wordFound, out comp1);
        double tMy1 = MeasureBest(() => SearchTask.NaiveIndexOf(text50k, wordFound, out _));
        double tStd1 = MeasureBest(() => text50k.IndexOf(wordFound, StringComparison.Ordinal));

        int pos2 = SearchTask.NaiveIndexOf(text50k, wordMissing, out comp2);
        double tMy2 = MeasureBest(() => SearchTask.NaiveIndexOf(text50k, wordMissing, out _));
        double tStd2 = MeasureBest(() => text50k.IndexOf(wordMissing, StringComparison.Ordinal));

        string repText = new string('А', 10000);
        string pat = new string('А', 909) + 'Б';
        int pos3 = SearchTask.NaiveIndexOf(repText, pat, out comp3);
        double tMy3 = MeasureBest(() => SearchTask.NaiveIndexOf(repText, pat, out _));
        double tStd3 = MeasureBest(() => repText.IndexOf(pat, StringComparison.Ordinal));

        Console.WriteLine($"1. Знайдене ('{wordFound}', поз. {pos1}): порівнянь = {comp1}, свій = {tMy1:F3} мс, IndexOf = {tStd1:F4} мс");
        Console.WriteLine($"2. Відсутнє ('{wordMissing}', поз. {pos2}): порівнянь = {comp2}, свій = {tMy2:F3} мс, IndexOf = {tStd2:F4} мс");
        Console.WriteLine($"3. Повтори (поз. {pos3}): порівнянь = {comp3}, свій = {tMy3:F3} мс, IndexOf = {tStd3:F4} мс");

        Console.WriteLine("\n=== ЗАВДАННЯ 4: Жадібно проти перебору (b = 0) ===");
        int[] coins = { 1, K % 4 + 3, K % 4 + 4 };
        Random rnd = new Random(N);
        int optimalCount = 0;
        double worstGap = 0;
        int minCounterExample = -1;

        for (int i = 0; i < 100; i++)
        {
            int amount = rnd.Next(1, 20 + K + 1);
            int g = GreedyTask.GreedyCoinChange(amount, coins);
            int bf = GreedyTask.BruteForceCoinChange(amount, coins);
            if (g == bf)
            {
                optimalCount++;
            }
            else
            {
                double gap = (double)(g - bf) / bf * 100.0;
                if (gap > worstGap) worstGap = gap;
                if (minCounterExample == -1 || amount < minCounterExample) minCounterExample = amount;
            }
        }

        double tBf15 = MeasureBest(() => GreedyTask.BruteForceCoinChange(15, coins));
        double tBf20 = MeasureBest(() => GreedyTask.BruteForceCoinChange(20, coins));

        Console.WriteLine($"Тестів з оптимумом: {optimalCount} / 100");
        Console.WriteLine($"Найгірше відставання: {worstGap:F1}%");
        Console.WriteLine($"Найменший контрприклад: сума {minCounterExample}");
        Console.WriteLine($"Час перебору: на 15 = {tBf15:F4} мс, на 20 = {tBf20:F4} мс");

        Console.WriteLine("\n=== ДОДАТКОВО (Таблиця C, c = 1) ===");
        string ukrLower = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
        char[] letters = new char[100000];
        Random lRnd = new Random(N);
        for (int i = 0; i < letters.Length; i++) letters[i] = ukrLower[lRnd.Next(ukrLower.Length)];

        double tArr = MeasureBest(() =>
        {
            int[] arrFreq = new int[33];
            for (int i = 0; i < letters.Length; i++)
            {
                int idx = ukrLower.IndexOf(letters[i]);
                if (idx >= 0) arrFreq[idx]++;
            }
        });

        double tDict = MeasureBest(() =>
        {
            Dictionary<char, int> dictFreq = new Dictionary<char, int>();
            for (int i = 0; i < letters.Length; i++)
            {
                char ch = letters[i];
                if (dictFreq.ContainsKey(ch)) dictFreq[ch]++;
                else dictFreq[ch] = 1;
            }
        });

        Console.WriteLine($"Масив 33: {tArr:F3} мс | Dictionary: {tDict:F3} мс | Швидше у {tDict / tArr:F1}x");

        Console.WriteLine("\n=== КРАЙОВІ ВИПАДКИ ===");
        Console.WriteLine($"Порожній рядок (зав. 2): {StringsTask.FastFrequentWords("", topK).Count == 0}");
        Console.WriteLine($"Порожній рядок (зав. 3): {SearchTask.NaiveIndexOf("", "а", out _) == -1}");
        Console.WriteLine($"Один символ (зав. 2): {StringsTask.FastFrequentWords("а", topK).Count == 1}");
        Console.WriteLine($"Усі символи однакові (зав. 2): {StringsTask.FastFrequentWords("ааааа", topK).Count == 1}");
        Console.WriteLine($"Зайві пробіли (зав. 2): {StringsTask.FastFrequentWords("   слово   слово  ", topK)[0].Value == 2}");
        Console.WriteLine($"Шаблон довший за текст (зав. 3): {SearchTask.NaiveIndexOf("аб", "абв", out _) == -1}");
        Console.WriteLine($"Порожній шаблон (зав. 3): {SearchTask.NaiveIndexOf("абв", "", out _) == 0}");
        Console.WriteLine($"Нуль монет / сума 0 (зав. 4): {GreedyTask.GreedyCoinChange(0, coins) == 0 && GreedyTask.BruteForceCoinChange(0, coins) == 0}");
    }

    static double MeasureBest(Action action)
    {
        action();
        double best = double.MaxValue;
        for (int i = 0; i < 3; i++)
        {
            Stopwatch sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            if (sw.Elapsed.TotalMilliseconds < best) best = sw.Elapsed.TotalMilliseconds;
        }
        return best;
    }

    static void RunTraps(string proza)
    {
        double tPlus10k = MeasureBest(() =>
        {
            string s = "";
            for (int i = 0; i < 10000; i++) s += 'а';
        });
        double tSb10k = MeasureBest(() =>
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 10000; i++) sb.Append('а');
            string s = sb.ToString();
        });

        double tPlus100k = MeasureBest(() =>
        {
            string s = "";
            for (int i = 0; i < 100000; i++) s += 'а';
        });
        double tSb100k = MeasureBest(() =>
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 100000; i++) sb.Append('а');
            string s = sb.ToString();
        });

        string[] words = proza.Split(new char[] { ' ', '.', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        int pairs = 100000;
        string[] left = new string[pairs];
        string[] right = new string[pairs];
        for (int i = 0; i < pairs; i++)
        {
            left[i] = words[i % words.Length];
            right[i] = words[(i + 7) % words.Length];
        }

        double tLower = MeasureBest(() =>
        {
            int eq = 0;
            for (int i = 0; i < pairs; i++)
                if (left[i].ToLower() == right[i].ToLower()) eq++;
        });
        double tOrd = MeasureBest(() =>
        {
            int eq = 0;
            for (int i = 0; i < pairs; i++)
                if (string.Equals(left[i], right[i], StringComparison.OrdinalIgnoreCase)) eq++;
        });

        string[] gWords = {
            "ґанок", "година", "ґрунт", "грім", "ґудзик",
            "гараж", "ґедзь", "гілка", "ґава", "голуб",
            "ґрати", "гречка", "ґлей", "гриб", "ґніт",
            "голос", "ґуля", "груша", "ґазда", "город"
        };
        string[] ordArr = (string[])gWords.Clone();
        string[] cultArr = (string[])gWords.Clone();
        Array.Sort(ordArr, StringComparer.Ordinal);
        Array.Sort(cultArr, StringComparer.CurrentCulture);

        Console.WriteLine($"Пастка 1 (10k): += {tPlus10k:F2} мс, SB {tSb10k:F4} мс | (100k): += {tPlus100k:F2} мс, SB {tSb100k:F4} мс");
        Console.WriteLine($"Пастка 2 (100k пар): ToLower {tLower:F2} мс, OrdinalIgnoreCase {tOrd:F2} мс");
        Console.WriteLine("Пастка 3 (Ordinal): " + string.Join(", ", ordArr));
        Console.WriteLine("Пастка 3 (Culture): " + string.Join(", ", cultArr));
    }
}
