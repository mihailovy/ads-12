using System;
using System.Collections;

class LonguestSequence
{
	const int MAX = 100;
	const int n = 10;  /* Брой елементи в редицата */
	static int[] x = {5, 6, 7, 8, 9, 34, 123, 1, 2, 3};
	/* Нулевият елемент на x[] не се използва! */
	
	static int[][] LNS = new int[MAX][]; /* Целева функция */

	static void displayLNS(int n) {
	  Console.WriteLine("");
	  Console.WriteLine("====================");
	  for (int i = 0; i <= n; i++) {
	    for (int j = 0; j <= n; j++) {
	      Console.Write(LNS[i][j]+ " ");
	    }
	    Console.WriteLine("");
	  }
	  Console.WriteLine("====================");
	}

	/* Намира дължината на най-дългата ненамаляваща подредица */
	static int LNS_Length() {
	  int r;

	  /* Начално инициализиране */
	  for (int i = 0; i < MAX; i++) {
		LNS[i] = new int[MAX];
	  }
	  for (int i = 0; i <= n; i++) {
	    for (int j = 1; j <= n; j++) {
	      LNS[i][j] = MAX + 1;
	    }
	    LNS[i][0] = -1;
	  }
	  displayLNS(n); 
	  
	  /* Основен цикъл */
	  r = 1;
	  for (int i = 1; i <= n; i++) {
	    for (int j = 1; j <= n; j++) {
	      if (  LNS[i - 1][j - 1] <= x[i] 
	         && x[i]              <= LNS[i - 1][j]
	         && LNS[i - 1][j - 1] <= LNS[i - 1][j]) {
	        LNS[i][j] = x[i];          // промяна на целевата фунцкия
	        if (r < j) {
	          r = j;
	        }
	      } else {
	        LNS[i][j] = LNS[i - 1][j]; // промяна на целевата фунцкия
	      }
	      displayLNS(n);
	      Console.WriteLine("\nr = " + r);
	    }
	  }
	  return r;
	}

	/* Извежда най-дългата ненамаляваща подредица (в обратен ред) */
	static void LNS_Print(int j) {
	  int i = n;
	  do {
	    if (LNS[i][j] == LNS[i - 1][j])
	      i--;
	    else {
	      Console.WriteLine(x[i]);
	      j--;
	    }
	  } while (i > 0);
	}

	/* Извежда най-дългата ненамаляваща подредица */
	static void LNS_Print2(int i, int j) {
	  if (0 == i)
	    return;
	  if (LNS[i][j] == LNS[i - 1][j])
	    LNS_Print2(i - 1, j);
	  else {
	    LNS_Print2(i, j - 1);
	    Console.WriteLine(x[i]);
	  }
	}

	static void Main() {
	  int len = LNS_Length();
	  Console.WriteLine("Length of the LNS: " + len);
	  Console.WriteLine("Subsequence (flipped): "); LNS_Print(len);
	  Console.WriteLine("Subsequence (not flipped): "); LNS_Print2(n, len);
	}
}
