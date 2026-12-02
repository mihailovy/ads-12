using System;
using System.Text;

class Program
{
    const int MAX = 100;
    const int LEFT = 1;
    const int UP = 2;
    const int UPLEFT = 3;

    static int[,] F = new int[MAX, MAX];  // DP table
    static int[,] b = new int[MAX, MAX];  // Direction table

    static string x = "acbcacbcaba";       // First sequence
    static string y = "abacacacababa";     // Second sequence

    // Computes LCS length
    static int LCS_Length()
    {
        int m = x.Length;
        int n = y.Length;

  
        // Fill DP table
        for (int i = 1; i <= m; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                if (x[i - 1] == y[j - 1])
                {
                    F[i, j] = F[i - 1, j - 1] + 1;
                    b[i, j] = UPLEFT;
                }
                else if (F[i - 1, j] >= F[i, j - 1])
                {
                    F[i, j] = F[i - 1, j];
                    b[i, j] = UP;
                }
                else
                {
                    F[i, j] = F[i, j - 1];
                    b[i, j] = LEFT;
                }
            }
        }

        return F[m, n];
    }

    // Print one LCS (reverse order)
    static void PrintLCS()
    {
        int i = x.Length;
        int j = y.Length;

        while (i > 0 && j > 0)
        {
            switch (b[i, j])
            {
                case UPLEFT:
                    Console.Write(x[i - 1]);
                    i--;
                    j--;
                    break;

                case UP:
                    i--;
                    break;

                case LEFT:
                    j--;
                    break;
            }
        }
    }

    // Recursive reconstruction using b table
    static void PrintLCS2(int i, int j)
    {
        if (i == 0 || j == 0)
            return;

        if (b[i, j] == UPLEFT)
        {
            PrintLCS2(i - 1, j - 1);
            Console.Write(x[i - 1]);
        }
        else if (b[i, j] == UP)
        {
            PrintLCS2(i - 1, j);
        }
        else
        {
            PrintLCS2(i, j - 1);
        }
    }

    // Recursive reconstruction using only F table
    static void PrintLCS3(int i, int j)
    {
        if (i == 0 || j == 0)
            return;

        if (x[i - 1] == y[j - 1])
        {
            PrintLCS3(i - 1, j - 1);
            Console.Write(x[i - 1]);
        }
        else if (F[i, j] == F[i - 1, j])
        {
            PrintLCS3(i - 1, j);
        }
        else
        {
            PrintLCS3(i, j - 1);
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine();
        Console.WriteLine("Length of the longest common subsequence: " + LCS_Length());

        Console.Write("PrintLCS: maximal subsequence (in back order): ");
        PrintLCS();
        Console.WriteLine();

        Console.Write("PrintLCS2: Maximal common subsequence: ");
        PrintLCS2(x.Length, y.Length);
        Console.WriteLine();

        Console.Write("PrintLCS3: Maximal common subsequence: ");
        PrintLCS3(x.Length, y.Length);
        Console.WriteLine();
    }
}
