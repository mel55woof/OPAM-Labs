using System;

public static class GreedyTask
{
    public static int GreedyCoinChange(int amount, int[] coins)
    {
        Array.Sort(coins);
        Array.Reverse(coins);
        int count = 0;
        int rem = amount;
        foreach (int c in coins)
        {
            while (rem >= c)
            {
                rem -= c;
                count++;
            }
        }
        if (rem > 0) return 999999;
        return count;
    }

    public static int BruteForceCoinChange(int amount, int[] coins)
    {
        if (amount == 0) return 0;
        if (amount < 0) return 999999;

        int minCoins = 999999;
        foreach (int c in coins)
        {
            int res = BruteForceCoinChange(amount - c, coins);
            if (res != 999999 && res + 1 < minCoins)
            {
                minCoins = res + 1;
            }
        }
        return minCoins;
    }
}
