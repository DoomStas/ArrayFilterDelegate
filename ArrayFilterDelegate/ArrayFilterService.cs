using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayFilterDelegate
{
    public static class ArrayFilterService
    {
        public static int[] FilterWithCustomDelegate(int[] array, FilterDelegate filter)
        {
            List<int> result = new List<int>();
            foreach (var number in array)
            {
                if (filter(number))
                {
                    result.Add(number);
                }
            }
            return result.ToArray();
        }
        public static int[] FilterWithFunc(int[] array, Func<int, bool> filter)
        {
            List<int> result = new List<int>();
            foreach (var number in array)
            {
                if (filter(number))
                {
                    result.Add(number);
                }
            }
            return result.ToArray();
        }
    }
}
