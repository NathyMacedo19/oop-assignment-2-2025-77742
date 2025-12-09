using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;

namespace oop_assignment_2_2025_000000.Models
{
    public static class IrishMobileValidator
    {

        private static readonly Regex MobileRegex = new Regex(@"^(083|085|089)\d{7}$");

        public static bool IsValidIrishMobile(string number)
        {
            if (string.IsNullOrEmpty(number))
                return false;
            return MobileRegex.IsMatch(number);
        }
        public static void SampleQuestionAMethod()
        {
            // Sample method implementation
            Console.WriteLine("SampleMethod");
        }

        public static double GetDiscount(string membershipLevel, bool firstTimeCustomer)
        {
            if (membershipLevel == "Gold")
            {
                if (firstTimeCustomer) return 0.15;
                else return 0.10;
            }
            else if (membershipLevel == "Silver")
            {
                if (firstTimeCustomer) return 0.08;
                else return 0.05;
            }
            else if (membershipLevel == "Bronze")
            {
                if (firstTimeCustomer) return 0.05;
                else return 0.02;
            }
            else
            {
                if (firstTimeCustomer) return 0.02;
                else return 0.00;
            }
        }






    }
}
