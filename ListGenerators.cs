using System;
using System.Collections.Generic;

namespace LinqAssignment
{
    // ─── Models ───────────────────────────────────────────────
    public class Product
    {
        public int    ProductID    { get; set; }
        public string ProductName  { get; set; }
        public string Category     { get; set; }
        public double UnitPrice    { get; set; }
        public int    UnitsInStock { get; set; }
    }

    public class Customer
    {
        public string       CustomerID { get; set; }
        public string       CompanyName{ get; set; }
        public string       Region     { get; set; }
        public List<Order>  Orders     { get; set; } = new List<Order>();
    }

    public class Order
    {
        public int      OrderID   { get; set; }
        public DateTime OrderDate { get; set; }
        public double   Total     { get; set; }
    }

    // ─── Data Generator ───────────────────────────────────────
    public static class ListGenerators
    {
        public static List<Product> ProductList { get; } = new List<Product>
        {
            new Product { ProductID=1,  ProductName="Chai",                Category="Beverages",   UnitPrice=18.00,  UnitsInStock=39  },
            new Product { ProductID=2,  ProductName="Chang",               Category="Beverages",   UnitPrice=19.00,  UnitsInStock=17  },
            new Product { ProductID=3,  ProductName="Aniseed Syrup",       Category="Condiments",  UnitPrice=10.00,  UnitsInStock=13  },
            new Product { ProductID=4,  ProductName="Chef Anton's Cajun",  Category="Condiments",  UnitPrice=22.00,  UnitsInStock=53  },
            new Product { ProductID=5,  ProductName="Grandma's Boysenberry",Category="Condiments", UnitPrice=25.00,  UnitsInStock=0   },
            new Product { ProductID=6,  ProductName="Uncle Bob's Dried",   Category="Produce",     UnitPrice=30.00,  UnitsInStock=0   },
            new Product { ProductID=7,  ProductName="Northwoods Cranberry",Category="Condiments",  UnitPrice=40.00,  UnitsInStock=6   },
            new Product { ProductID=8,  ProductName="Mishi Kobe Niku",     Category="Meat/Poultry",UnitPrice=97.00,  UnitsInStock=29  },
            new Product { ProductID=9,  ProductName="Ikura",               Category="Seafood",     UnitPrice=31.00,  UnitsInStock=31  },
            new Product { ProductID=10, ProductName="Queso Cabrales",      Category="Dairy Products",UnitPrice=21.00,UnitsInStock=22  },
            new Product { ProductID=11, ProductName="Queso Manchego",      Category="Dairy Products",UnitPrice=38.00,UnitsInStock=86  },
            new Product { ProductID=12, ProductName="Konbu",               Category="Seafood",     UnitPrice=6.00,   UnitsInStock=24  },
            new Product { ProductID=13, ProductName="Tofu",                Category="Produce",     UnitPrice=23.25,  UnitsInStock=0   },
            new Product { ProductID=14, ProductName="Genen Shouyu",        Category="Condiments",  UnitPrice=15.50,  UnitsInStock=39  },
            new Product { ProductID=15, ProductName="Pavlova",             Category="Confections", UnitPrice=17.45,  UnitsInStock=29  },
            new Product { ProductID=16, ProductName="Alice Mutton",        Category="Meat/Poultry",UnitPrice=39.00,  UnitsInStock=0   },
            new Product { ProductID=17, ProductName="Carnarvon Tigers",    Category="Seafood",     UnitPrice=62.50,  UnitsInStock=42  },
            new Product { ProductID=18, ProductName="Teatime Choc Biscuits",Category="Confections",UnitPrice=9.20,  UnitsInStock=25  },
            new Product { ProductID=19, ProductName="Sir Rodney's Marmalade",Category="Confections",UnitPrice=81.00,UnitsInStock=40  },
            new Product { ProductID=20, ProductName="Sir Rodney's Scones", Category="Confections", UnitPrice=10.00,  UnitsInStock=3   },
            new Product { ProductID=21, ProductName="Gustaf's Knäckebröd",Category="Grains/Cereals",UnitPrice=21.00,UnitsInStock=104 },
            new Product { ProductID=22, ProductName="Tunnbröd",           Category="Grains/Cereals",UnitPrice=9.00,  UnitsInStock=61  },
            new Product { ProductID=23, ProductName="Röstbrätel",         Category="Meat/Poultry", UnitPrice=123.79, UnitsInStock=0   },
            new Product { ProductID=24, ProductName="Raclette Courdavault",Category="Dairy Products",UnitPrice=55.00,UnitsInStock=79 },
            new Product { ProductID=25, ProductName="Camembert Pierrot",   Category="Dairy Products",UnitPrice=34.00,UnitsInStock=19 },
            new Product { ProductID=26, ProductName="Gudbrandsdalsost",    Category="Dairy Products",UnitPrice=36.00,UnitsInStock=26 },
            new Product { ProductID=27, ProductName="Schoggi Schokolade",  Category="Confections", UnitPrice=43.90,  UnitsInStock=49  },
            new Product { ProductID=28, ProductName="Rössle Sauerkraut",   Category="Produce",     UnitPrice=45.60,  UnitsInStock=26  },
            new Product { ProductID=29, ProductName="Thüringer Rostbratwurst",Category="Meat/Poultry",UnitPrice=123.79,UnitsInStock=0},
            new Product { ProductID=30, ProductName="Nord-Ost Matjeshering",Category="Seafood",    UnitPrice=25.89,  UnitsInStock=10  },
            new Product { ProductID=31, ProductName="Gorgonzola Telino",   Category="Dairy Products",UnitPrice=12.50,UnitsInStock=0  },
            new Product { ProductID=32, ProductName="Mascarpone Fabioli",  Category="Dairy Products",UnitPrice=32.00,UnitsInStock=9  },
            new Product { ProductID=33, ProductName="Geitost",             Category="Dairy Products",UnitPrice=2.50, UnitsInStock=112 },
            new Product { ProductID=34, ProductName="Sasquatch Ale",       Category="Beverages",   UnitPrice=14.00,  UnitsInStock=111 },
            new Product { ProductID=35, ProductName="Steeleye Stout",      Category="Beverages",   UnitPrice=18.00,  UnitsInStock=20  },
            new Product { ProductID=36, ProductName="Inlagd Sill",         Category="Seafood",     UnitPrice=19.00,  UnitsInStock=112 },
            new Product { ProductID=37, ProductName="Gravad lax",          Category="Seafood",     UnitPrice=26.00,  UnitsInStock=11  },
            new Product { ProductID=38, ProductName="Côte de Blaye",       Category="Beverages",   UnitPrice=263.50, UnitsInStock=17  },
            new Product { ProductID=39, ProductName="Chartreuse verte",    Category="Beverages",   UnitPrice=18.00,  UnitsInStock=69  },
            new Product { ProductID=40, ProductName="Boston Crab Meat",    Category="Seafood",     UnitPrice=18.40,  UnitsInStock=123 },
            new Product { ProductID=41, ProductName="Jack's New England",  Category="Seafood",     UnitPrice=9.65,   UnitsInStock=85  },
            new Product { ProductID=42, ProductName="Singaporean Hokkien", Category="Grains/Cereals",UnitPrice=14.00,UnitsInStock=26 },
            new Product { ProductID=43, ProductName="Ipoh Coffee",         Category="Beverages",   UnitPrice=46.00,  UnitsInStock=17  },
            new Product { ProductID=44, ProductName="Gula Malacca",        Category="Condiments",  UnitPrice=19.45,  UnitsInStock=27  },
            new Product { ProductID=45, ProductName="Rogede sild",         Category="Seafood",     UnitPrice=9.50,   UnitsInStock=5   },
            new Product { ProductID=46, ProductName="Spegesild",           Category="Seafood",     UnitPrice=12.00,  UnitsInStock=95  },
            new Product { ProductID=47, ProductName="Zaanse koeken",       Category="Confections", UnitPrice=9.50,   UnitsInStock=36  },
            new Product { ProductID=48, ProductName="Chocolade",           Category="Confections", UnitPrice=12.75,  UnitsInStock=15  },
            new Product { ProductID=49, ProductName="Maxilaku",            Category="Confections", UnitPrice=20.00,  UnitsInStock=10  },
            new Product { ProductID=50, ProductName="Valkoinen suklaa",    Category="Confections", UnitPrice=16.25,  UnitsInStock=65  },
            new Product { ProductID=51, ProductName="Manjimup Dried",      Category="Produce",     UnitPrice=53.00,  UnitsInStock=20  },
            new Product { ProductID=52, ProductName="Filo Mix",            Category="Grains/Cereals",UnitPrice=7.00, UnitsInStock=38  },
            new Product { ProductID=53, ProductName="Perth Pasties",       Category="Meat/Poultry",UnitPrice=32.80,  UnitsInStock=0   },
            new Product { ProductID=54, ProductName="Tourtière",           Category="Meat/Poultry",UnitPrice=7.45,   UnitsInStock=21  },
            new Product { ProductID=55, ProductName="Pâté chinois",        Category="Meat/Poultry",UnitPrice=24.00,  UnitsInStock=115 },
            new Product { ProductID=56, ProductName="Gnocchi di nonna",    Category="Grains/Cereals",UnitPrice=38.00,UnitsInStock=21 },
            new Product { ProductID=57, ProductName="Ravioli Angelo",      Category="Grains/Cereals",UnitPrice=19.50,UnitsInStock=36 },
            new Product { ProductID=58, ProductName="Escargots de Bourgogne",Category="Seafood",   UnitPrice=13.25,  UnitsInStock=62  },
            new Product { ProductID=59, ProductName="Raclette Courdavault2",Category="Dairy Products",UnitPrice=1100,UnitsInStock=5  },
            new Product { ProductID=60, ProductName="Camembert Luxe",      Category="Dairy Products",UnitPrice=1200, UnitsInStock=0   },
        };

        public static List<Customer> CustomerList { get; } = new List<Customer>
        {
            new Customer
            {
                CustomerID = "ALFKI", CompanyName = "Alfreds Futterkiste", Region = "WA",
                Orders = new List<Order>
                {
                    new Order { OrderID = 10643, OrderDate = new DateTime(1997, 8, 25),  Total = 814.50  },
                    new Order { OrderID = 10692, OrderDate = new DateTime(1997, 10, 3),  Total = 878.00  },
                    new Order { OrderID = 10702, OrderDate = new DateTime(1997, 10, 13), Total = 330.00  },
                    new Order { OrderID = 10835, OrderDate = new DateTime(1998, 1, 15),  Total = 845.80  },
                    new Order { OrderID = 10952, OrderDate = new DateTime(1998, 3, 16),  Total = 471.20  },
                    new Order { OrderID = 11011, OrderDate = new DateTime(1998, 4, 9),   Total = 933.50  },
                }
            },
            new Customer
            {
                CustomerID = "ANATR", CompanyName = "Ana Trujillo", Region = "WA",
                Orders = new List<Order>
                {
                    new Order { OrderID = 10308, OrderDate = new DateTime(1996, 9, 18),  Total = 88.80   },
                    new Order { OrderID = 10625, OrderDate = new DateTime(1997, 8, 8),   Total = 479.75  },
                    new Order { OrderID = 10759, OrderDate = new DateTime(1997, 11, 28), Total = 320.00  },
                    new Order { OrderID = 10926, OrderDate = new DateTime(1998, 3, 4),   Total = 514.40  },
                }
            },
            new Customer
            {
                CustomerID = "ANTON", CompanyName = "Antonio Moreno", Region = "TX",
                Orders = new List<Order>
                {
                    new Order { OrderID = 10365, OrderDate = new DateTime(1996, 11, 27), Total = 403.20  },
                    new Order { OrderID = 10507, OrderDate = new DateTime(1997, 4, 15),  Total = 749.06  },
                    new Order { OrderID = 10535, OrderDate = new DateTime(1997, 5, 13),  Total = 1940.85 },
                    new Order { OrderID = 10573, OrderDate = new DateTime(1997, 6, 19),  Total = 2082.00 },
                    new Order { OrderID = 10677, OrderDate = new DateTime(1997, 9, 22),  Total = 813.37  },
                    new Order { OrderID = 10682, OrderDate = new DateTime(1997, 9, 25),  Total = 375.50  },
                    new Order { OrderID = 10856, OrderDate = new DateTime(1998, 1, 28),  Total = 660.00  },
                }
            },
            new Customer
            {
                CustomerID = "AROUT", CompanyName = "Around the Horn", Region = "WA",
                Orders = new List<Order>
                {
                    new Order { OrderID = 10355, OrderDate = new DateTime(1996, 11, 15), Total = 480.00  },
                    new Order { OrderID = 10383, OrderDate = new DateTime(1996, 12, 16), Total = 899.00  },
                    new Order { OrderID = 10453, OrderDate = new DateTime(1997, 2, 21),  Total = 407.70  },
                    new Order { OrderID = 10558, OrderDate = new DateTime(1997, 6, 4),   Total = 2142.90 },
                    new Order { OrderID = 10707, OrderDate = new DateTime(1997, 10, 16), Total = 1641.50 },
                    new Order { OrderID = 10741, OrderDate = new DateTime(1997, 11, 14), Total = 228.00  },
                    new Order { OrderID = 10743, OrderDate = new DateTime(1997, 11, 17), Total = 319.20  },
                    new Order { OrderID = 10768, OrderDate = new DateTime(1997, 12, 8),  Total = 1477.00 },
                    new Order { OrderID = 10793, OrderDate = new DateTime(1997, 12, 24), Total = 191.10  },
                    new Order { OrderID = 10864, OrderDate = new DateTime(1998, 2, 2),   Total = 282.00  },
                    new Order { OrderID = 10920, OrderDate = new DateTime(1998, 3, 3),   Total = 390.00  },
                    new Order { OrderID = 10953, OrderDate = new DateTime(1998, 3, 16),  Total = 608.00  },
                }
            },
            new Customer
            {
                CustomerID = "BERGS", CompanyName = "Berglunds snabbköp", Region = "OR",
                Orders = new List<Order>
                {
                    new Order { OrderID = 10278, OrderDate = new DateTime(1996, 8, 12),  Total = 1488.80 },
                    new Order { OrderID = 10280, OrderDate = new DateTime(1996, 8, 14),  Total = 613.20  },
                    new Order { OrderID = 10440, OrderDate = new DateTime(1997, 2, 10),  Total = 86.40   },
                    new Order { OrderID = 10452, OrderDate = new DateTime(1997, 2, 20),  Total = 2018.50 },
                }
            },
            new Customer
            {
                CustomerID = "BLAUS", CompanyName = "Blauer See", Region = "WA",
                Orders = new List<Order>
                {
                    new Order { OrderID = 10501, OrderDate = new DateTime(1997, 4, 9),   Total = 149.00  },
                    new Order { OrderID = 10509, OrderDate = new DateTime(1997, 4, 17),  Total = 136.80  },
                    new Order { OrderID = 10582, OrderDate = new DateTime(1997, 6, 27),  Total = 330.00  },
                    new Order { OrderID = 10614, OrderDate = new DateTime(1997, 7, 25),  Total = 464.00  },
                }
            },
        };
    }
}
