namespace Day_01_G03
{
    // Custom comparer used in the ordering questions (case-insensitive)
    class CaseInsensitiveComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }
    }

    internal class Program
    {
        static void Print<T>(IEnumerable<T> items)
        {
            foreach (T item in items)
                Console.WriteLine(item);
        }

        static void Title(string text)
        {
            Console.WriteLine($"\n--- {text} ---");
        }

        static void Main(string[] args)
        {
            List<Product> products = ListGenerator.ProductsList;
            List<Customer> customers = ListGenerator.CustomersList;

            #region LINQ - Restriction Operators
            Console.WriteLine("\n================ LINQ - Restriction Operators ================");

            // 1. Find all products that are out of stock.
            Title("Restriction 1: out of stock products");
            var outOfStock = products.Where(p => p.UnitsInStock == 0);
            Print(outOfStock);

            // 2. Products in stock and cost more than 3.00 per unit.
            Title("Restriction 2: in stock and UnitPrice > 3.00");
            var inStockExpensive = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);
            Print(inStockExpensive);

            // 3. Digits whose name is shorter than their value.
            Title("Restriction 3: digits whose name is shorter than their value");
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var shortNames = digits.Where((name, index) => name.Length < index);
            Print(shortNames);
            #endregion

            #region LINQ - Element Operators
            Console.WriteLine("\n================ LINQ - Element Operators ================");

            // 1. First product out of stock
            Title("Element 1: first product out of stock");
            Console.WriteLine(products.First(p => p.UnitsInStock == 0));

            // 2. First product whose price > 1000, or null if there is none
            Title("Element 2: first product with Price > 1000 (or null)");
            Product? expensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(expensive?.ToString() ?? "null");

            // 3. Second number greater than 5
            Title("Element 3: second number greater than 5");
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int secondGreaterThan5 = arr.Where(n => n > 5).Skip(1).First();
            Console.WriteLine(secondGreaterThan5);
            #endregion

            #region LINQ - Aggregate Operators
            Console.WriteLine("\n================ LINQ - Aggregate Operators ================");

            // 1. Count of odd numbers
            Title("Aggregate 1: number of odd numbers");
            Console.WriteLine(arr.Count(n => n % 2 != 0));

            // 2. Customers and how many orders each has
            Title("Aggregate 2: customers and their orders count");
            var customerOrders = customers.Select(c => new { c.CustomerID, c.CustomerName, OrdersCount = c.Orders.Length });
            Print(customerOrders);

            // 3. Categories and how many products each has
            Title("Aggregate 3: categories and products count");
            var categoryCounts = products.GroupBy(p => p.Category)
                                         .Select(g => new { Category = g.Key, ProductsCount = g.Count() });
            Print(categoryCounts);

            // 4. Total of the numbers in an array
            Title("Aggregate 4: sum of numbers");
            Console.WriteLine(arr.Sum());

            // Read the dictionary file into an array of strings first
            string[] words = File.ReadAllLines("dictionary_english.txt");

            // 5. Total number of characters of all words
            Title("Aggregate 5: total characters of all words in dictionary_english.txt");
            Console.WriteLine(words.Sum(w => (long)w.Length));

            // 6. Length of the shortest word
            Title("Aggregate 6: shortest word length");
            Console.WriteLine(words.Min(w => w.Length));

            // 7. Length of the longest word
            Title("Aggregate 7: longest word length");
            Console.WriteLine(words.Max(w => w.Length));

            // 8. Average length of the words
            Title("Aggregate 8: average word length");
            Console.WriteLine(words.Average(w => w.Length));
            #endregion

            #region LINQ - Ordering Operators
            Console.WriteLine("\n================ LINQ - Ordering Operators ================");

            // 1. Products sorted by name
            Title("Ordering 1: products sorted by name");
            Print(products.OrderBy(p => p.ProductName));

            // 2. Case-insensitive sort using a custom comparer
            Title("Ordering 2: case-insensitive sort (custom comparer)");
            string[] fruits = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            Print(fruits.OrderBy(w => w, new CaseInsensitiveComparer()));

            // 3. Products by units in stock, highest to lowest
            Title("Ordering 3: products by UnitsInStock descending");
            Print(products.OrderByDescending(p => p.UnitsInStock));

            // 4. Digits by length of name, then alphabetically
            Title("Ordering 4: digits by name length, then alphabetically");
            Print(digits.OrderBy(d => d.Length).ThenBy(d => d));

            // 5. By word length, then case-insensitive
            Title("Ordering 5: by length, then case-insensitive");
            Print(fruits.OrderBy(w => w.Length).ThenBy(w => w, new CaseInsensitiveComparer()));

            // 6. Products by category, then unit price (highest to lowest)
            Title("Ordering 6: by category, then UnitPrice descending");
            Print(products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice));

            // 7. By word length, then case-insensitive descending
            Title("Ordering 7: by length, then case-insensitive descending");
            Print(fruits.OrderBy(w => w.Length).ThenByDescending(w => w, new CaseInsensitiveComparer()));

            // 8. Digits whose second letter is 'i', in reverse order of the original array
            Title("Ordering 8: digits with second letter 'i' (reversed)");
            Print(digits.Where(d => d[1] == 'i').Reverse());
            #endregion

            #region LINQ - Transformation Operators
            Console.WriteLine("\n================ LINQ - Transformation Operators ================");

            // 1. Just the names of the products
            Title("Transformation 1: product names");
            Print(products.Select(p => p.ProductName));

            // 2. Upper and lower case of each word (anonymous type)
            Title("Transformation 2: upper & lower case versions");
            string[] mixedWords = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            Print(mixedWords.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() }));

            // 3. Some properties of products, UnitPrice renamed to Price
            Title("Transformation 3: product properties (UnitPrice -> Price)");
            Print(products.Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice }));

            // 4. Does each number match its position in the array?
            Title("Transformation 4: number matches its position");
            Console.WriteLine("Number: In-place?");
            var inPlace = arr.Select((n, i) => new { Number = n, InPlace = n == i });
            foreach (var item in inPlace)
                Console.WriteLine($"{item.Number}: {item.InPlace}");

            // 5. Pairs where numbersA < numbersB
            Title("Transformation 5: pairs where a < b");
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var pairs = from a in numbersA
                        from b in numbersB
                        where a < b
                        select new { a, b };
            Console.WriteLine("Pairs where a < b:");
            foreach (var pair in pairs)
                Console.WriteLine($"{pair.a} is less than {pair.b}");

            // 6. All orders whose total is less than 500.00
            Title("Transformation 6: orders with Total < 500");
            var smallOrders = customers.SelectMany(c => c.Orders).Where(o => o.Total < 500.00M);
            Print(smallOrders);

            // 7. All orders made in 1998 or later
            Title("Transformation 7: orders made in 1998 or later");
            var recentOrders = customers.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);
            Print(recentOrders);
            #endregion
        }
    }
}