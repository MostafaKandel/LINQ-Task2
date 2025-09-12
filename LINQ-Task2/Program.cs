using LINQ_Task2.Data;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Linq;
using static LINQ_Task2.Data.ListGenerator;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

            #region LINQ - Set Operators
            /*
            
            //1.Find the unique Category names from Product List
            var UniqueCategories = ProductsList.Where(c=> c!=null).Select(p => p.Category).Distinct();
            foreach (var category in UniqueCategories)
            {
                Console.WriteLine(category);
            }
            //2.Produce a Sequence containing the unique first letter from both product and customer names.
            var ProductFirstLetters = ProductsList.Where(p=> !string.IsNullOrEmpty(p.ProductName)).Select(p => p.ProductName[0]);
            var CustomerFirstLetters = CustomersList.Where(c => !string.IsNullOrEmpty(c.CustomerName)).Select(c => c.CustomerName[0]);
            var UniqueFirstLetters = ProductFirstLetters.Union(CustomerFirstLetters);
            foreach (var letter in UniqueFirstLetters)
            {
                Console.WriteLine(letter);
            }
           
            //3.Create one sequence that contains the common first letter from both product and customer names.
          
            var CommonFirstLetters = ProductFirstLetters.Intersect(CustomerFirstLetters);
            foreach (var letter in CommonFirstLetters)
            {
                Console.WriteLine(letter);
            }

            //4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            var ProductFirstLettersExceptCustomerLetter = ProductFirstLetters.Except(CustomerFirstLetters);
            foreach (var letter in ProductFirstLettersExceptCustomerLetter)
            {
                Console.WriteLine(letter);
            }
            //5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            var ProductLastThreeChars = ProductsList.Where(p => !string.IsNullOrEmpty(p.ProductName)).Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName);
            var CustomerLastThreeChars = CustomersList.Where(c => !string.IsNullOrEmpty(c.CustomerName)).Select(c => c.CustomerName.Length >= 3 ? c.CustomerName.Substring(c.CustomerName.Length - 3) : c.CustomerName);
            var AllLastThreeChars = ProductLastThreeChars.Concat(CustomerLastThreeChars);
            foreach (var str in AllLastThreeChars)
            {
                Console.WriteLine(str);
            }
            */

            #endregion

            #region LINQ - Partitioning Operators
            /*
            //1.Get the first 3 orders from customers in Washington
            var First3OrdersFromWashington = CustomersList.Where(c => c.City == "Washington") // i din't find this city in xml data may be it has anther name like WA or so
                                                          .SelectMany(c => c.Orders)
                                                          .Take(3);
            //2.Get all but the first 2 orders from customers in Washington.
            var AllButFirst2OrdersFromWashington = CustomersList.Where(c => c.Country == "Washington")
                                                                .SelectMany(c => c.Orders)
                                                                .Skip(2);

            // 3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result = numbers.TakeWhile((n, index) => n >= index);
            foreach (var number in result)
            {
                Console.WriteLine(number);
            }

            //4.Get the elements of the array starting from the first element divisible by 3.
            int[] numbers4 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result4 = numbers4.SkipWhile(n => n % 3 != 0);
            foreach (var number in result4)
            {
                Console.WriteLine(number);
            }

            //5.Get the elements of the array starting from the first element less than its position.
            int[] numbers5 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result5 = numbers5.SkipWhile((n, index) => n >= index);
            foreach (var number in result5)
            {
                Console.WriteLine(number);
            }
            */

            #endregion

            #region LINQ - Quantifiers
            /*
            //1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            string[] words = File.ReadAllLines("dictionary_english.txt");
            bool containsEi = words.Any(word => word.Contains("ei"));
            Console.WriteLine(containsEi);


            //2.Return a grouped a list of products only for categories that have at least one product that is out of stock.
            var CategoriesWithOutOfStockProducts = ProductsList.GroupBy(p => p.Category).Where(g => g.Any(p => p.UnitsInStock == 0));
            foreach (var category in CategoriesWithOutOfStockProducts)
            {
                Console.WriteLine(category.Key);
                foreach (var product in category)
                {
                    Console.WriteLine($"\tProduct: {product.ProductName}, Units In Stock: {product.UnitsInStock}");
                }
            }


            //3.Return a grouped a list of products only for categories that have all of their products in stock.
            var CategoriesWithAllProductsInStock = ProductsList.GroupBy(p => p.Category).Where(g => g.All(p => p.UnitsInStock > 0));
            foreach (var category in CategoriesWithAllProductsInStock)
            {
                Console.WriteLine(category.Key);
                foreach (var product in category)
                {
                    Console.WriteLine($"\tProduct: {product.ProductName}, Units In Stock: {product.UnitsInStock}");
                }
            }
            */
            #endregion

            #region LINQ – Grouping Operators

            //1.Use group by to partition a list of numbers by their remainder when divided by 5
            List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var numbersByReminderbyFive= numbers.GroupBy(n => n % 5);
            foreach (var reminderGroup in numbersByReminderbyFive) {
                Console.WriteLine($"Numbers with a reminder of {reminderGroup.Key} when divided by:");
                foreach (var number in reminderGroup)
                {
                    Console.WriteLine($"{number}");
                }
            }

            // 2.	Uses group by to partition a list of words by their first letter.Use dictionary_english.txt for Input

            string[] words = File.ReadAllLines("dictionary_english.txt");
            var groupByFirstLetter = words.GroupBy(w => char.ToLower(w[0]));
            foreach (var letterGroup in groupByFirstLetter)
            {
                Console.WriteLine($"Words that start with the letter '{letterGroup.Key}':");
                foreach (var word in letterGroup)
                {
                    Console.WriteLine(word);
                }
            }

            //3.	Consider this Array as an Input String[] Arr = { "from", "salt", "earn", " last", "near", "form" }Use Group By with a custom comparer that matches words that are consists of the same Characters Together

            string[] Arr = { "from", "salt", "earn", " last", "near", "form" };


            #endregion
        }
    }
}
