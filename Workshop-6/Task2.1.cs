using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_6
{
    internal class Discount
    {
        public delegate double DiscountStrategy(double price);

        // Create three discount methods
        public static double FestivalDiscount(double price)
        {
            // 30% off 
            return price * 0.70;
        }

        public static double SeasonalDiscount(double price)
        {
            // 25% off 
            return price * 0.75;
        }

        public static double NoDiscount(double price)
        {
            return price;
        }

        // Create method CalculateFinalPrice
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            // Invoke the delegate 
            double finalPrice = strategy(originalPrice);
            return finalPrice;
        }
    }
}

