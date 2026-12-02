using System;
using System.Text;

class Program
{
    const int MAXN = 100;
    static int[,] F = new int[MAXN, MAXN]; // DP table

    static string x = "acbcacbcaba";       // First sequence
    static string y = "abacacacababa";     // Second sequence

    // Computes length of the longest common subsequence
    static int LCS_Length()
    {
        int m = x.Length;
        int n = y.Length;

        // Initialize table borders
        for (int i = 1; i <= m; i++)
            F[i, 0] = 0;

        for (int j = 0; j <= n; j++)
            F[0, j] = 0;

        // DP fill
        for (int i = 1; i <= m; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                if (x[i - 1] == y[j - 1])
                {
                    F[i, j] = F[i - 1, j - 1] + 1;
                }
                else
                {
                    F[i, j] = Math.Max(F[i - 1, j], F[i, j - 1]);
                }
            }
        }

        return F[m, n];
    }

    static void Main()
    {
        // Ensure UTF-8 output in the console
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine();
        Console.WriteLine("Length of the longest sub sequence: " + LCS_Length());
    }
}
