using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metodyTablice
{
    public class Liczby
    {
        public static bool CzyPierwsza(int n)
        {
            for(int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                    return false;
            }
            return true;
        } 

        public static int[] Dzielniki(int n)
        {
            List<int> dzielniki = new List<int>();
            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                    dzielniki.Add(i);
            }
            return dzielniki.ToArray();

        }

        public static int[] Rozklad(int n)
        {
            List<int> czynniki = new List<int>();
            while (n % 2 == 0)
            {
                czynniki.Add(2);
                n /= 2;
            }
            int i = 3;
            while (n > 1)
            {
                while (n % i == 0)
                {
                    czynniki.Add(i);
                    n /= i;
                }
                i = i + 2;
            }

            return czynniki.ToArray();
        }

    }
}
