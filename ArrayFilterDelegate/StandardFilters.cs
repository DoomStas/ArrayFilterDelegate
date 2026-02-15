using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayFilterDelegate
{
    public class StandardFilters
    {
        public static bool IsEven(int number) => number % 2 == 0;
        public static bool IsOdd(int number) => number % 2 != 0;
        public static bool IsPositive(int number) => number > 0;
        public static bool IsNegative(int number) => number < 0;

        public static FilterDelegate Greater(int n)
        {
            return delegate (int number)
             {
                 return number > n;
             };
        }
        public static FilterDelegate Less(int n)
        {
            return delegate (int number)
            {
                return number < n;
            };
        }
        public static FilterDelegate Multiple(int n)
        {
            return delegate (int number)
            {
                return number % n == 0;
            };
        }
    }
}
