using Assigment01_LINQ.Data;
using System;
using System.Collections;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using static Assigment01_LINQ.Data.ListGenerator;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assigment01_LINQ
{
    internal class Program
    {
        static void Main()
        {
            #region Test
            /*
            Product product = ListGenerator.ProductList[0];
            Console.WriteLine(product);

            Customer customer = ListGenerator.CustomerList[0];
            Console.WriteLine(customer);
            */
            #endregion

            #region Restriction Operators

            #region Question 1

            // Find all products that are out of stock

            /*
            var OutOfStock = ProductList?.Where(p => p.UnitsInStock == 0);

            foreach (var item in OutOfStock ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */

            #endregion

            #region Question 2

            //Find all products that are in stock and cost more than 3.00 per unit
            /*
            var result = ProductList?.Where(p=>p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

            foreach (var item in result ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 3

            /*
             Returns digits whose name is shorter than their value.
                   String [] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            */

            // String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var Result = Arr?.Where((Name , index)=> Name.Length < index);//Name.Length => Name , index => Value
            //Another Answer
            /*
            var Result2 = Arr.Select((Name, index) => new { Name, value = index }).Where(x => x.Name.Length < x.value).Select(x => x.Name);
            foreach (var item in Result2 ??Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion


            #endregion

            #region Ordering Operators

            #region Question 1

            // Sort a list of products by name

            /*
            var OrderedList = ProductList?.OrderBy(p => p.ProductName);

            foreach(var item in OrderedList ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 2

            //Uses a custom comparer to do a case-insensitive sort of the words in an array
            /*
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var OrderedList = Arr.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);

            foreach(var item in OrderedList ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 3 

            //Sort a list of products by units in stock from highest to lowest
            /*
            var sortedByStockDescending = ProductList?.OrderByDescending(p=>p.UnitsInStock);

            foreach(var item in sortedByStockDescending ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */

            #endregion

            #region Question 4

            //Sort a list of digits, first by length of their name, and then  alphabetically by the name itself.
            /*
            string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            var SortedList = Arr.OrderBy(s=>s.Length).ThenBy(a=>a);
            foreach(var item in SortedList ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 5

            //Sort first by-word length and then by a case-insensitive sort of the words in an array.
            /*
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var SortedList = Arr.OrderBy(s => s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);

            foreach(var item in SortedList ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 6

            //Sort a list of products, first by category, and then by unit price, from highest to lowest
            /*
            var SortedList = ProductList?.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            foreach(var item in SortedList ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 7

            //Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            /*
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var SortedList = Arr.OrderBy(s => s.Length).ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);

            foreach(var item in SortedList ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 8

            // Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            /*
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var Result = Arr.Where(s => s.Length > 1 && s[1] == 'i').Reverse();

            foreach(var item in Result ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion


            #endregion

            #region Transformation Operators

            #region Question 1

            //Return a sequence of just the names of a list of products.
            /*
            var Names = ProductList?.Select(p => p.ProductName);

            foreach(var item in Names ?? Enumerable.Empty<Object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 2

            //Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            /*
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var Result = words.Select(s => new { Upper = s.ToUpper(), Lower = s.ToLower() });

            foreach(var item in Result)
            {
                Console.WriteLine($"{item.Upper} , {item.Lower} ");
            }
            */
            #endregion

            #region Question 3

            //Produce a sequence containing some properties of Products,including UnitPrice which is renamed to Price in the resulting type.

            /*
            var Result = ProductList?.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });

            foreach(var item in Result ?? Enumerable.Empty<object>())
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Question 4

            //Determine if the value of int in an array matches their position in the array.
            /*
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var Result = Arr.Select((Value, index) => new { Number = Value, Position = (Value == index) });
            Console.WriteLine("Number: InPlace?");
            foreach(var item in Result)
            {
                Console.WriteLine($"{item.Number} : {item.Position}");
            }
            */
            #endregion

            #region Question 5

            //Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            /*
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var Pairs = numbersA.SelectMany(a => numbersB.Where(b => a < b).Select(b => new { A = a, B = b }));

            foreach(var item in Pairs)
            {
                Console.WriteLine($"{item.A} is less Than {item.B}");
            }
            */
            #endregion

            #region Question 6

            //Select all orders where the order total is less than 500.00
            /*
            var Result = CustomerList?.SelectMany(c => c.Orders).Where(o => o.Total < 500.00m);



            foreach (var item in Result)
            {
                Console.WriteLine($"Order {item.OrderID}: {item.Total:C}");
            }
            */
            #endregion

            #region Question 7

            //Select all orders where the order was made in 1998 or later.
            /*
            var Result = CustomerList?.SelectMany(c => c.Orders).Where(s => s.OrderDate.Year >= 1998);

            foreach(var item in Result)
            {
                Console.WriteLine($"Order {item.OrderID}: {item.OrderDate:d}");
            }
            */
            #endregion

            #endregion
        }
    }
}
