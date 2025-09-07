using LINQ_Task2.Data;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using static LINQ_Task2.Data.ListGenerator;

namespace LINQ_Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Aggregate Operators
            /*
            //1.Get the total units in stock for each product category.
            var TotalUnitsInStock = from p in ProductsList
                                    group p by p.Category
                                    into CategoryGroup
                                    select new
                                 {
                                     Category = CategoryGroup.key,
                                     TotalUnitsInStock = CategoryGroup.Sum(p => p.UnitsInStock)
                                 };
            foreach (var item in TotalUnitsInStock)
                {
                Console.WriteLine($"Category: {item.Category}, Total Units In Stock: {item.TotalUnitsInStock}");
            }
         

            //2.Get the cheapest price among each category's products
            var CheapestPrice = from p in ProductsList
                                group p by p.Category
                                into CategoryGroup
                                select new
                                {
                                    Category = CategoryGroup.Key,
                                    CheapestPrice = CategoryGroup.Min(p => p.UnitPrice)
                                };
            foreach (var item in CheapestPrice)
                {
                Console.WriteLine($"Category: {item.Category}, Cheapest Price: {item.CheapestPrice}");
            }
              
            // 3.Get the products with the cheapest price in each category(Use Let)
            var CheapestProducts = from p in ProductsList
                                   group p by p.Category
                                   into CategoryGroup
                                   let MinPrice = CategoryGroup.Min(p => p.UnitPrice)
                                   select new
                                   {
                                       Category = CategoryGroup.Key,
                                       Products = CategoryGroup.Where(p => p.UnitPrice == MinPrice)
                                   };
            foreach (var item in CheapestProducts)
                {
                Console.WriteLine($"Category: {item.Category}");
                foreach (var product in item.Products)
                {
                    Console.WriteLine($"\tProduct: {product.ProductName}, MinPrice: {product.UnitPrice}");
                }
            }
             

            //4.Get the most expensive price among each category's products.
            var MostExpensivePrice = from p in ProductsList
                                     group p by p.Category
                                     into CategoryGroup
                                     select new
                                     {
                                         Category = CategoryGroup.Key,
                                         MostExpensivePrice = CategoryGroup.Max(p => p.UnitPrice)
                                     };
            foreach (var item in MostExpensivePrice)
                {
                Console.WriteLine($"Category: {item.Category}, Most Expensive Price: {item.MostExpensivePrice}");
            }
         

            //5.Get the products with the most expensive price in each category.
            var ExpensiveProducts = from p in ProductsList
                                   group p by p.Category
                                  into CategoryGroup
                                   let MaxPrice = CategoryGroup.Max(p => p.UnitPrice)
                                   select new
                                   {
                                       Category = CategoryGroup.Key,
                                       Products = CategoryGroup.Where(p => p.UnitPrice == MaxPrice)
                                   };
            foreach (var item in ExpensiveProducts)
            {
                Console.WriteLine($"Category: {item.Category}");
                foreach (var product in item.Products)
                {
                    Console.WriteLine($"\tProduct: {product.ProductName}, MaxPrice: {product.UnitPrice}");
                }
            }
               
            //6.Get the average price of each category's products.
            var AveragePrices= ProductsList.GroupBy(p=>p.Category)
                                           .Select(g=> new 
                                           {
                                               Category=g.Key,
                                               AveragePrice=g.Average(p=>p.UnitPrice)
                                           });
            foreach (var item in AveragePrices)
                {
                Console.WriteLine($"Category: {item.Category}, Average Price: {item.AveragePrice}");
            }
            */
            #endregion
        }
    }
}
