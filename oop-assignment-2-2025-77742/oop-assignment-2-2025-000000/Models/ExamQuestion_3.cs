using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace oop_assignment_2_2025_000000.Models
{
    public static class ExamQuestion_3
    {


        public double? CalculateAverageRating(List<int> ratings)
        {
            if (ratings == null || !ratings.Any())
            {
                return null;
            }


        public static void Run()
        {
            Console.WriteLine("Exam Question 3 executed.");
            return (membershipLevel, isFirstTimeCustomer) switch
            {
                ("Gold", true) => 0.15,
                ("Gold", false) => 0.10,
                ("Silver", true) => 0.08,
                ("Silver", false) => 0.05,
                ("Bronze", _) => 0.02,
                _ => 0.0
            };
        }

        public static void GetDiscountRefactored(string membershipLevel, bool isFirstTimeCustomer)
        {
           
        }

        private static readonly List<(string Name, List<int> Ratings)> products = new List<(string Name, List<int> Ratings)>
        {
            ("Laptop", new List<int> { 5, 4, 4, 5, 3}),
            ("Headphones", new List<int> { 4, 3, 5 }),
            ("Keyboard", new List<int> { 5, 5, 5, 4 }),
            ("Mouse", new List<int> { 3, 3, 4}),
            ("EmptyProduct", new List<int>())
        };


        string topProductName = "N/A";
        double highestAverage = -1;

        public static foreach (var product in products)
        {
            if (!product.Ratings.Any())
            }

                Console.WriteLine($"{product.Name}: No ratings available");
                continue;
            }
        double averageRating = product.Ratings.Average();

