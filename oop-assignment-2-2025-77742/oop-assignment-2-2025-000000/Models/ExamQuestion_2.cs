using System;
using System.Collections.Generic;
using System.Text;

namespace oop_assignment_2_2025_000000.Models
{
    public static class ExamQuestion_2
    {
        public static string Divide(int numerator, int denominator)
        {
            try
            {
                int result = numerator / denominator;
                return result.ToString();

            }
            catch (DivideByZeroException)
            {
                return "Error: Division by zero is not allowed.";

            }
        }

        public static string ConvertStringToInt(string input)
        {
            try
            {
                int number = int.Parse(input);
                return number.ToString();
            }
            catch (FormatException)
            {
                return "Error: Invalid input format.";

            }
        }

        public static string RegisterUser(int age)
        {
            try
            {
                if (age < 18)
                {
                    
                    throw new ArgumentOutOfRangeException(nameof(age), "Age must be 18 or older.");
                }
               
                return "Registration successful."; //
            }
            catch (ArgumentOutOfRangeException) // Screens for the specific exception
            {
                //back to the user
                return "User must be at least 18 to register."; //
            }
        }

    }
}