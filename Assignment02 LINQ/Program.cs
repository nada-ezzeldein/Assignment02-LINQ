namespace Assignment02_LINQ
{

    public class Order { public int OrderID { get; set; } public decimal Total { get; set; } }

    public class Customer
    {
        public string CustomerID { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public string Country { get; set; } = "";
        public List<Order> Orders { get; set; } = new();
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public override string ToString() =>
            $"{ProductID} - {ProductName} ({Category}) ${UnitPrice} stock:{UnitsInStock}";
    }

    public static class ListGenerator
    {
        public static List<Product> ProductList = new()
    {
        new() { ProductID = 1,  ProductName = "Fish",         Category = "Seafood",      UnitPrice = 18m,  UnitsInStock = 39 },
        new() { ProductID = 2,  ProductName = "Sopeit",       Category = "Seafood",   UnitPrice = 19m,  UnitsInStock = 17 },
        new() { ProductID = 3,  ProductName = "Soia Sauce",   Category = "Food",      UnitPrice = 10m,  UnitsInStock = 13 },
        new() { ProductID = 4,  ProductName = "Turkey",       Category = "Food",      UnitPrice = 31m,  UnitsInStock = 31 },
        new() { ProductID = 5,  ProductName = "Chips",        Category = "Food",      UnitPrice = 6m,   UnitsInStock = 24 },
        new() { ProductID = 6,  ProductName = "Bride",        Category = "Produce",   UnitPrice = 23.25m, UnitsInStock = 35 },
        new() { ProductID = 7,  ProductName = "Apples",       Category = "Fruites",   UnitPrice = 263.5m, UnitsInStock = 17 },
        new() { ProductID = 8,  ProductName = "Strawberries", Category = "Fruites",   UnitPrice = 123.79m, UnitsInStock = 0 },
        new() { ProductID = 9,  ProductName = "Bananas",      Category = "Fruites",   UnitPrice = 97m,  UnitsInStock = 29 },
        new() { ProductID = 10, ProductName = "Oranges",      Category = "Fruites",   UnitPrice = 62.5m, UnitsInStock = 42 },
        new() { ProductID = 18, ProductName = "Pizza",        Category = "Fast Food", UnitPrice = 81m,  UnitsInStock = 40 },
        new() { ProductID = 20, ProductName = "Pasta",        Category = "Fast Food", UnitPrice = 17.45m, UnitsInStock = 29 },
    };

        public static List<Customer> CustomerList = new()
    {
        new() { CustomerID = "ALFKI", CompanyName = "Amazon", Country = "Germany",
                Orders = new() { new() { OrderID = 1, Total = 800m }, new() { OrderID = 2, Total = 450m } } },
        new() { CustomerID = "ANATR", CompanyName = "Noun",        Country = "Egypt",
                Orders = new() { new() { OrderID = 3, Total = 320m } } },
        new() { CustomerID = "BLAUS", CompanyName = "Karfour", Country = "Germany",
                Orders = new() { new() { OrderID = 4, Total = 1500m } } },
        new() { CustomerID = "BONAP", CompanyName = "Bon app'",            Country = "France",
                Orders = new() { new() { OrderID = 5, Total = 99m } } },
    };
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerator.ProductList;
            var customers = ListGenerator.CustomerList;

            #region 3 most expensive
            products.OrderByDescending(p => p.UnitPrice).Take(3).ToList().ForEach(Console.WriteLine);
            #endregion

            #region Question 2
            int pageNumber = 2, pageSize = 5;
            products.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList().ForEach(Console.WriteLine);
            #endregion

            #region list ordered by price
            products.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25).ToList().ForEach(Console.WriteLine);
            #endregion

            #region ALL Seafood products in stock
            bool allSeafoodInStock = products.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            Console.WriteLine(allSeafoodInStock);
            #endregion

            #region Does the list contain 9
            int[] ids = { 3, 9, 13, 18 };
            Console.WriteLine(ids.Contains(9));
            #endregion

            #region Group by Category with count
            foreach (var g in products.GroupBy(p => p.Category))
                Console.WriteLine($"{g.Key}: {g.Count()}");
            #endregion

            #region Group by Category & project only product names
            var namesPerCategory = products.GroupBy(p => p.Category)
                                           .Select(g => new { Category = g.Key, Names = g.Select(p => p.ProductName) });
            foreach (var g in namesPerCategory)
                Console.WriteLine($"{g.Category}: {string.Join(", ", g.Names)}");
            #endregion

            #region Categories with MORE THAN 3 products
            products.GroupBy(p => p.Category)
                    .Where(g => g.Count() > 3)
                    .Select(g => g.Key)
                    .ToList().ForEach(Console.WriteLine);
            #endregion

            #region group customers by Country
            var countryStats = from c in customers
                               group c by c.Country into g
                               select new
                               {
                                   Country = g.Key,
                                   Count = g.Count(),
                                   TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                               };
            foreach (var s in countryStats)
                Console.WriteLine($"{s.Country} | Count: {s.Count} | Total: {s.TotalOrderValue}");
            #endregion

            #region Total units in stock
            Console.WriteLine(products.Sum(p => p.UnitsInStock));
            #endregion

            #region Cheapest and most expensive prices
            Console.WriteLine($"Cheapest: {products.Min(p => p.UnitPrice)}, Most expensive: {products.Max(p => p.UnitPrice)}");
            #endregion

            #region Distinct categories
            products.Select(p => p.Category).Distinct().ToList().ForEach(Console.WriteLine);
            #endregion

            #region In setA but NOT in setB
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            Console.WriteLine(string.Join(", ", setA.Except(setB)));
            #endregion

            #region In list1 but NOT in list2 
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            Console.WriteLine(string.Join(", ", list1.Except(list2, StringComparer.OrdinalIgnoreCase)));
            #endregion

            #region Dictionary<int, Product> keyed
            Dictionary<int, Product> productDict = products.ToDictionary(p => p.ProductID);
            if (productDict.TryGetValue(18, out var p18))
                Console.WriteLine(p18);
            #endregion

            #region First product with price > 50
            Console.WriteLine(products.First(p => p.UnitPrice > 50));
            #endregion

            #region First product with price > 500
            var expensive = products.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(expensive == null ? "null (no product found)" : expensive.ToString());
            #endregion

            #region Multiplication table row for 7
            Enumerable.Range(1, 10).Select(i => $"7 x {i} = {7 * i}").ToList().ForEach(Console.WriteLine);
            #endregion

            #region Even numbers
            Console.WriteLine(string.Join(", ", Enumerable.Range(1, 30).Where(n => n % 2 == 0)));
            #endregion

            #region First 3 product names with first 3 customer company names
            var combined = products.Take(3).Select(p => p.ProductName)
                            .Concat(customers.Take(3).Select(c => c.CompanyName));
            combined.ToList().ForEach(Console.WriteLine);
            #endregion

            #region Zip product
            products.Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CompanyName}")
                    .ToList().ForEach(Console.WriteLine);
            #endregion

        }
    }
}
