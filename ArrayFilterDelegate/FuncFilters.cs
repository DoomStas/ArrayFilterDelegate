using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayFilterDelegate
{
    public static class FuncFilters
    {
        public static Func<int, bool> Even() => number => number % 2 == 0;
        public static Func<int, bool> Odd() => number => number % 2 != 0;
        public static Func<int, bool> Positive() => number => number > 0;
        public static Func<int, bool> Negative() => number => number < 0;
        public static Func<int, bool> Greater(int n) => number => number > n;
        public static Func<int, bool> Less(int n) => number => number < n;
        public static Func<int, bool> Multiple(int n) => number => number % n == 0;
    }
}
