using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayFilterDelegate
{
    public class AnonymousFilters
    {
        public static FilterDelegate Even()
        { 
            return delegate (int number)
            {
                return number % 2 == 0;
            };
        }
        public static FilterDelegate Odd()
        {
            return delegate (int number)
            {
                return number % 2 != 0;
            };
        }
        public static FilterDelegate Positive()
        {
            return delegate (int number)
            {
                return number > 0;
            };
        }
        public static FilterDelegate Negative()
        {
            return delegate (int number)
            {
                return number < 0;
            };
        }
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
