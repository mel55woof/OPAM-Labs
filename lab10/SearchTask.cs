using System;

public static class SearchTask
{
    public static int NaiveIndexOf(string text, string pat, out int comparisons)
    {
        comparisons = 0;
        if (string.IsNullOrEmpty(pat)) return 0;
        if (string.IsNullOrEmpty(text) || pat.Length > text.Length) return -1;

        int n = text.Length;
        int m = pat.Length;

        for (int i = 0; i <= n - m; i++)
        {
            int j = 0;
            while (j < m)
            {
                comparisons++;
                if (text[i + j] == pat[j])
                {
                    j++;
                }
                else
                {
                    break;
                }
            }
            if (j == m) return i;
        }
        return -1;
    }
}
