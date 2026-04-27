using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LinqAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // ══════════════════════════════════════════════════════════════
            //  SECTION 1 – RESTRICTION OPERATORS
            // ══════════════════════════════════════════════════════════════
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║      RESTRICTION OPERATORS               ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

            // 1. Find all products that are out of stock
            Console.WriteLine("\n── Q1: Products Out of Stock ──");
            var outOfStock = from p in ListGenerators.ProductList
                             where p.UnitsInStock == 0
                             select p;
            foreach (var p in outOfStock)
                Console.WriteLine($"  {p.ProductName} | Category: {p.Category}");

            // 2. Find all products that are in stock AND cost more than 3.00
            Console.WriteLine("\n── Q2: In Stock & Price > 3.00 ──");
            var inStockExpensive = from p in ListGenerators.ProductList
                                   where p.UnitsInStock > 0 && p.UnitPrice > 3.00
                                   select p;
            foreach (var p in inStockExpensive)
                Console.WriteLine($"  {p.ProductName} | Price: {p.UnitPrice:C} | Stock: {p.UnitsInStock}");

            // 3. Digits whose name is shorter than their value
            Console.WriteLine("\n── Q3: Digits whose name length < digit value ──");
            string[] digitArr = { "zero", "one", "two", "three", "four",
                                  "five", "six",  "seven", "eight", "nine" };
            var shortNameDigits = digitArr
                .Where((word, index) => word.Length < index);
            Console.WriteLine("  " + string.Join(", ", shortNameDigits));

            // ══════════════════════════════════════════════════════════════
            //  SECTION 2 – ELEMENT OPERATORS
            // ══════════════════════════════════════════════════════════════
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║      ELEMENT OPERATORS                   ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

            // 1. Get first Product out of Stock
            Console.WriteLine("\n── Q1: First Product Out of Stock ──");
            var firstOutOfStock = (from p in ListGenerators.ProductList
                                   where p.UnitsInStock == 0
                                   select p).First();
            Console.WriteLine($"  {firstOutOfStock.ProductName}");

            // 2. First product whose Price > 1000, or null if none
            Console.WriteLine("\n── Q2: First Product Price > 1000 (or null) ──");
            var expensiveProduct = (from p in ListGenerators.ProductList
                                    where p.UnitPrice > 1000
                                    select p).FirstOrDefault();
            Console.WriteLine(expensiveProduct != null
                ? $"  {expensiveProduct.ProductName} | Price: {expensiveProduct.UnitPrice:C}"
                : "  No product found with Price > 1000 → null");

            // 3. Retrieve the second number greater than 5
            Console.WriteLine("\n── Q3: Second Number Greater Than 5 ──");
            int[] numArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondGt5 = (from n in numArr
                              where n > 5
                              select n).Skip(1).First();
            Console.WriteLine($"  {secondGt5}");

            // ══════════════════════════════════════════════════════════════
            //  SECTION 3 – AGGREGATE OPERATORS
            // ══════════════════════════════════════════════════════════════
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║      AGGREGATE OPERATORS                 ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

            int[] aggArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            // Read dictionary once (used in multiple questions)
            string[] dictionary = File.Exists("dictionary_english.txt")
                ? File.ReadAllLines("dictionary_english.txt")
                : new[] { "apple","banana","cherry","date","elderberry",
                          "fig","grape","honeydew","kiwi","lemon",
                          "mango","nectarine","orange","papaya","quince" };

            // 1. Count of odd numbers in array
            Console.WriteLine("\n── Q1: Count of Odd Numbers ──");
            int oddCount = aggArr.Count(n => n % 2 != 0);
            Console.WriteLine($"  Odd count: {oddCount}");

            // 2. Customers and how many orders each has
            Console.WriteLine("\n── Q2: Customers & Order Count ──");
            var customerOrders = from c in ListGenerators.CustomerList
                                 select new { c.CompanyName, OrderCount = c.Orders.Count };
            foreach (var c in customerOrders)
                Console.WriteLine($"  {c.CompanyName}: {c.OrderCount} orders");

            // 3. Categories and how many products each has
            Console.WriteLine("\n── Q3: Categories & Product Count ──");
            var categoryProducts = from p in ListGenerators.ProductList
                                   group p by p.Category into g
                                   select new { Category = g.Key, ProductCount = g.Count() };
            foreach (var c in categoryProducts)
                Console.WriteLine($"  {c.Category}: {c.ProductCount} products");

            // 4. Total of numbers in array
            Console.WriteLine("\n── Q4: Total of Numbers in Array ──");
            int total = aggArr.Sum();
            Console.WriteLine($"  Total: {total}");

            // 5. Total number of characters of all words in dictionary
            Console.WriteLine("\n── Q5: Total Characters in Dictionary ──");
            int totalChars = dictionary.Sum(w => w.Length);
            Console.WriteLine($"  Total characters: {totalChars}");

            // 6. Total units in stock for each product category
            Console.WriteLine("\n── Q6: Total Units in Stock per Category ──");
            var stockPerCategory = from p in ListGenerators.ProductList
                                   group p by p.Category into g
                                   select new { Category = g.Key, TotalStock = g.Sum(p => p.UnitsInStock) };
            foreach (var s in stockPerCategory)
                Console.WriteLine($"  {s.Category}: {s.TotalStock} units");

            // 7. Length of shortest word in dictionary
            Console.WriteLine("\n── Q7: Shortest Word in Dictionary ──");
            int minLen = dictionary.Min(w => w.Length);
            Console.WriteLine($"  Shortest word length: {minLen}");

            // 8. Cheapest price in each category
            Console.WriteLine("\n── Q8: Cheapest Price per Category ──");
            var cheapestByCategory = from p in ListGenerators.ProductList
                                     group p by p.Category into g
                                     select new { Category = g.Key, MinPrice = g.Min(p => p.UnitPrice) };
            foreach (var c in cheapestByCategory)
                Console.WriteLine($"  {c.Category}: {c.MinPrice:C}");

            // 9. Products with cheapest price in each category (using let)
            Console.WriteLine("\n── Q9: Products with Cheapest Price per Category (let) ──");
            var cheapestProducts = from p in ListGenerators.ProductList
                                   group p by p.Category into g
                                   let minPrice = g.Min(x => x.UnitPrice)
                                   select new
                                   {
                                       Category = g.Key,
                                       CheapestProducts = g.Where(x => x.UnitPrice == minPrice)
                                   };
            foreach (var c in cheapestProducts)
            {
                Console.WriteLine($"  {c.Category}:");
                foreach (var p in c.CheapestProducts)
                    Console.WriteLine($"    {p.ProductName} – {p.UnitPrice:C}");
            }

            // 10. Length of longest word in dictionary
            Console.WriteLine("\n── Q10: Longest Word in Dictionary ──");
            int maxLen = dictionary.Max(w => w.Length);
            Console.WriteLine($"  Longest word length: {maxLen}");

            // 11. Most expensive price in each category
            Console.WriteLine("\n── Q11: Most Expensive Price per Category ──");
            var mostExpensiveByCategory = from p in ListGenerators.ProductList
                                          group p by p.Category into g
                                          select new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) };
            foreach (var c in mostExpensiveByCategory)
                Console.WriteLine($"  {c.Category}: {c.MaxPrice:C}");

            // 12. Products with most expensive price in each category
            Console.WriteLine("\n── Q12: Products with Most Expensive Price per Category ──");
            var expensiveProducts = from p in ListGenerators.ProductList
                                    group p by p.Category into g
                                    let maxPrice = g.Max(x => x.UnitPrice)
                                    select new
                                    {
                                        Category = g.Key,
                                        ExpensiveProducts = g.Where(x => x.UnitPrice == maxPrice)
                                    };
            foreach (var c in expensiveProducts)
            {
                Console.WriteLine($"  {c.Category}:");
                foreach (var p in c.ExpensiveProducts)
                    Console.WriteLine($"    {p.ProductName} – {p.UnitPrice:C}");
            }

            // 13. Average length of words in dictionary
            Console.WriteLine("\n── Q13: Average Word Length in Dictionary ──");
            double avgLen = dictionary.Average(w => w.Length);
            Console.WriteLine($"  Average length: {avgLen:F2}");

            // 14. Average price per category
            Console.WriteLine("\n── Q14: Average Price per Category ──");
            var avgPriceByCategory = from p in ListGenerators.ProductList
                                     group p by p.Category into g
                                     select new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) };
            foreach (var c in avgPriceByCategory)
                Console.WriteLine($"  {c.Category}: {c.AvgPrice:C}");

            // ══════════════════════════════════════════════════════════════
            //  SECTION 4 – ORDERING OPERATORS
            // ══════════════════════════════════════════════════════════════
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║      ORDERING OPERATORS                  ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

            // 1. Sort products by name
            Console.WriteLine("\n── Q1: Products Sorted by Name ──");
            var sortedByName = from p in ListGenerators.ProductList
                               orderby p.ProductName
                               select p;
            foreach (var p in sortedByName.Take(10))
                Console.WriteLine($"  {p.ProductName}");
            Console.WriteLine("  ...(showing first 10)");

            // 2. Case-insensitive sort of words in array
            Console.WriteLine("\n── Q2: Case-Insensitive Sort ──");
            string[] wordsArr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var ciSorted = wordsArr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("  " + string.Join(", ", ciSorted));

            // 3. Sort products by units in stock (highest to lowest)
            Console.WriteLine("\n── Q3: Products by Stock (Desc) ──");
            var sortedByStock = from p in ListGenerators.ProductList
                                orderby p.UnitsInStock descending
                                select p;
            foreach (var p in sortedByStock.Take(5))
                Console.WriteLine($"  {p.ProductName}: {p.UnitsInStock}");
            Console.WriteLine("  ...(showing top 5)");

            // 4. Sort digits by name length, then alphabetically
            Console.WriteLine("\n── Q4: Digits by Name Length then Alphabetically ──");
            string[] digitsArr = { "zero","one","two","three","four",
                                   "five","six","seven","eight","nine" };
            var sortedDigits = from d in digitsArr
                               orderby d.Length, d
                               select d;
            Console.WriteLine("  " + string.Join(", ", sortedDigits));

            // 5. Sort by word length then case-insensitive sort
            Console.WriteLine("\n── Q5: Sort by Length then Case-Insensitive ──");
            string[] words5 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sorted5 = words5
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("  " + string.Join(", ", sorted5));

            // 6. Sort products: first by category, then by unit price desc
            Console.WriteLine("\n── Q6: Products by Category then Price (Desc) ──");
            var sortedProducts = from p in ListGenerators.ProductList
                                 orderby p.Category, p.UnitPrice descending
                                 select p;
            foreach (var p in sortedProducts.Take(10))
                Console.WriteLine($"  {p.Category,-20} | {p.ProductName,-30} | {p.UnitPrice:C}");
            Console.WriteLine("  ...(showing first 10)");

            // 7. Sort by word length then case-insensitive DESCENDING
            Console.WriteLine("\n── Q7: Sort by Length then Case-Insensitive Desc ──");
            string[] words7 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sorted7 = words7
                .OrderBy(w => w.Length)
                .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("  " + string.Join(", ", sorted7));

            // 8. Digits with 'i' as second letter, reversed
            Console.WriteLine("\n── Q8: Digits with 2nd letter 'i', Reversed ──");
            string[] digits8 = { "zero","one","two","three","four",
                                  "five","six","seven","eight","nine" };
            var reversed8 = (from d in digits8
                              where d.Length > 1 && d[1] == 'i'
                              select d).Reverse();
            Console.WriteLine("  " + string.Join(", ", reversed8));

            // ══════════════════════════════════════════════════════════════
            //  SECTION 5 – TRANSFORMATION OPERATORS
            // ══════════════════════════════════════════════════════════════
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║      TRANSFORMATION OPERATORS            ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

            // 1. Return just product names
            Console.WriteLine("\n── Q1: Product Names Only ──");
            var productNames = from p in ListGenerators.ProductList
                               select p.ProductName;
            foreach (var name in productNames.Take(5))
                Console.WriteLine($"  {name}");
            Console.WriteLine("  ...(showing first 5)");

            // 2. Uppercase and lowercase versions of each word (Anonymous Types)
            Console.WriteLine("\n── Q2: Upper & Lower Versions (Anonymous Types) ──");
            string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var upperLower = from w in words2
                             select new { Upper = w.ToUpper(), Lower = w.ToLower() };
            foreach (var w in upperLower)
                Console.WriteLine($"  Upper: {w.Upper,-15} Lower: {w.Lower}");

            // 3. Product properties including UnitPrice renamed to Price
            Console.WriteLine("\n── Q3: Product Properties (Price renamed) ──");
            var productProps = from p in ListGenerators.ProductList
                               select new
                               {
                                   p.ProductID,
                                   p.ProductName,
                                   p.Category,
                                   Price = p.UnitPrice   // renamed
                               };
            foreach (var p in productProps.Take(5))
                Console.WriteLine($"  ID:{p.ProductID} | {p.ProductName} | {p.Category} | Price:{p.Price:C}");
            Console.WriteLine("  ...(showing first 5)");

            // 4. Check if int value matches its position
            Console.WriteLine("\n── Q4: Number vs Position ──");
            int[] posArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var inPlace = posArr.Select((n, i) => new { Number = n, InPlace = n == i });
            Console.WriteLine("  Number: In-place?");
            foreach (var item in inPlace)
                Console.WriteLine($"  {item.Number}: {item.InPlace}");

            // 5. All pairs where a < b
            Console.WriteLine("\n── Q5: Pairs where a < b ──");
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var pairs = from a in numbersA
                        from b in numbersB
                        where a < b
                        select new { A = a, B = b };
            Console.WriteLine("  Pairs where a < b:");
            foreach (var pair in pairs)
                Console.WriteLine($"  {pair.A} is less than {pair.B}");

            // 6. Orders where total < 500
            Console.WriteLine("\n── Q6: Orders with Total < 500 ──");
            var smallOrders = from c in ListGenerators.CustomerList
                              from o in c.Orders
                              where o.Total < 500.00
                              select new { c.CompanyName, o.OrderID, o.Total };
            foreach (var o in smallOrders)
                Console.WriteLine($"  {o.CompanyName} | OrderID: {o.OrderID} | Total: {o.Total:C}");

            // 7. Orders made in 1998 or later
            Console.WriteLine("\n── Q7: Orders from 1998 or Later ──");
            var recentOrders = from c in ListGenerators.CustomerList
                               from o in c.Orders
                               where o.OrderDate >= new DateTime(1998, 1, 1)
                               select new { c.CompanyName, o.OrderID, o.OrderDate, o.Total };
            foreach (var o in recentOrders)
                Console.WriteLine($"  {o.CompanyName} | OrderID: {o.OrderID} | Date: {o.OrderDate:yyyy-MM-dd} | Total: {o.Total:C}");

            // ══════════════════════════════════════════════════════════════
            //  SECTION 6 – PARTITIONING OPERATORS
            // ══════════════════════════════════════════════════════════════
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║      PARTITIONING OPERATORS              ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

            // 1. First 3 orders from customers in Washington
            Console.WriteLine("\n── Q1: First 3 Orders from WA Customers ──");
            var first3WA = (from c in ListGenerators.CustomerList
                            where c.Region == "WA"
                            from o in c.Orders
                            select new { c.CompanyName, o.OrderID }).Take(3);
            foreach (var o in first3WA)
                Console.WriteLine($"  {o.CompanyName} | OrderID: {o.OrderID}");

            // 2. Skip first 2 orders from WA customers
            Console.WriteLine("\n── Q2: Skip First 2 WA Orders ──");
            var skipWA = (from c in ListGenerators.CustomerList
                          where c.Region == "WA"
                          from o in c.Orders
                          select new { c.CompanyName, o.OrderID }).Skip(2);
            foreach (var o in skipWA)
                Console.WriteLine($"  {o.CompanyName} | OrderID: {o.OrderID}");

            // 3. TakeWhile – elements until a number < its position
            Console.WriteLine("\n── Q3: TakeWhile (number >= position) ──");
            int[] partArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var takeWhileResult = partArr.TakeWhile((n, i) => n >= i);
            Console.WriteLine("  " + string.Join(", ", takeWhileResult));

            // 4. SkipWhile – starting from first element divisible by 3
            Console.WriteLine("\n── Q4: SkipWhile Until Divisible by 3 ──");
            var skipDivBy3 = partArr.SkipWhile(n => n % 3 != 0);
            Console.WriteLine("  " + string.Join(", ", skipDivBy3));

            // 5. SkipWhile – starting from first element less than its position
            Console.WriteLine("\n── Q5: SkipWhile Until Element < Position ──");
            var skipLessThanPos = partArr.SkipWhile((n, i) => n >= i);
            Console.WriteLine("  " + string.Join(", ", skipLessThanPos));

            // ══════════════════════════════════════════════════════════════
            //  SECTION 7 – QUANTIFIERS
            // ══════════════════════════════════════════════════════════════
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║      QUANTIFIERS                         ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

            // 1. Any word in dictionary contains substring 'ei'
            Console.WriteLine("\n── Q1: Any Word Contains 'ei'? ──");
            bool hasEi = dictionary.Any(w => w.Contains("ei"));
            Console.WriteLine($"  Contains 'ei': {hasEi}");
            if (hasEi)
            {
                var eiWords = dictionary.Where(w => w.Contains("ei")).Take(5);
                Console.WriteLine("  Examples: " + string.Join(", ", eiWords));
            }

            // 2. Grouped products – categories with at least one out-of-stock product
            Console.WriteLine("\n── Q2: Categories with At Least One Out-of-Stock Product ──");
            var hasOutOfStock = from p in ListGenerators.ProductList
                                group p by p.Category into g
                                where g.Any(p => p.UnitsInStock == 0)
                                select new { Category = g.Key, Products = g };
            foreach (var g in hasOutOfStock)
            {
                Console.WriteLine($"\n  {g.Category}:");
                foreach (var p in g.Products)
                    Console.WriteLine($"    {p.ProductName} – Stock: {p.UnitsInStock}");
            }

            // 3. Grouped products – categories where ALL products are in stock
            Console.WriteLine("\n── Q3: Categories where All Products are In Stock ──");
            var allInStock = from p in ListGenerators.ProductList
                             group p by p.Category into g
                             where g.All(p => p.UnitsInStock > 0)
                             select new { Category = g.Key, Products = g };
            foreach (var g in allInStock)
            {
                Console.WriteLine($"\n  {g.Category}:");
                foreach (var p in g.Products)
                    Console.WriteLine($"    {p.ProductName} – Stock: {p.UnitsInStock}");
            }

            Console.WriteLine("\n\n✅  All LINQ queries completed successfully!");
            Console.ReadKey();
        }
    }
}
