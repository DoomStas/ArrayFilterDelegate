namespace ArrayFilterDelegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { -10, -5, -2, 0, 1, 2, 3, 4, 5, 10, 15, 20 };
            int N = 3;

            Console.WriteLine("Using Custom Delegate:");
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, StandardFilters.IsEven));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, StandardFilters.IsOdd));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, StandardFilters.IsPositive));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, StandardFilters.IsNegative));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, StandardFilters.Greater(N)));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, StandardFilters.Less(N)));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, StandardFilters.Multiple(N)));

            Console.WriteLine("Using Anonymus Methodt");
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, AnonymousFilters.Even()));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, AnonymousFilters.Odd()));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, AnonymousFilters.Positive()));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, AnonymousFilters.Negative()));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, AnonymousFilters.Greater(N)));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, AnonymousFilters.Less(N)));
            Print(ArrayFilterService.FilterWithCustomDelegate(numbers, AnonymousFilters.Multiple(N)));

            Console.WriteLine("Using Func ");
            Print(ArrayFilterService.FilterWithFunc(numbers, FuncFilters.Even()));
            Print(ArrayFilterService.FilterWithFunc(numbers, FuncFilters.Odd()));
            Print(ArrayFilterService.FilterWithFunc(numbers, FuncFilters.Positive()));
            Print(ArrayFilterService.FilterWithFunc(numbers, FuncFilters.Negative()));
            Print(ArrayFilterService.FilterWithFunc(numbers, FuncFilters.Greater(N)));
            Print(ArrayFilterService.FilterWithFunc(numbers, FuncFilters.Less(N)));
            Print(ArrayFilterService.FilterWithFunc(numbers, FuncFilters.Multiple(N)));

            static void Print(int[] array)
            { 
                foreach (var item in array)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
