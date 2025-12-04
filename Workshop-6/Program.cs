using System.Drawing;

namespace Workshop_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task-1");
            Rectangle rect = new Rectangle();
            rect.Length = 6;
            rect.Breadth = 26;

            Console.WriteLine(rect.ShowDetails());
            Console.WriteLine();




            Console.WriteLine("Task-2");
            // Create delegate instance pointing to Add
            Calculator.Calculate mathDelegate = Calculator.Add;
            int result1 = mathDelegate(6, 6);
            Console.WriteLine($"Result: {result1}");

            // Change delegate to point to Subtract
            mathDelegate = Calculator.Subtract;
            int result2 = mathDelegate(56, 33);
            Console.WriteLine($"Result: {result2}");
            Console.WriteLine();




            Console.WriteLine("Task-2.1");
            double price = 100.00;

            // Call method passing named strategies
            double festivalPrice = Discount.CalculateFinalPrice(price, Discount.FestivalDiscount);
            Console.WriteLine($"Original: {price}, Festival (30% off): {festivalPrice}");

            double seasonalPrice = Discount.CalculateFinalPrice(price, Discount.SeasonalDiscount);
            Console.WriteLine($"Original: {price}, Seasonal (25% off): {seasonalPrice}");

            double noDiscPrice = Discount.CalculateFinalPrice(price, Discount.NoDiscount);
            Console.WriteLine($"Original: {price}, No Discount: {noDiscPrice}");

            // Call using a Lambda Expression for 30% discount
            // (Price * 0.30) OR Price * 0.70 for price
            double lambdaPrice = Discount.CalculateFinalPrice(price, (p) => p * 0.70);
            Console.WriteLine($"Original: {price}, Lambda (30% off): {lambdaPrice}");
            Console.WriteLine();



            Console.WriteLine("Task-3");
            int[] myNumbers = { 2,4,8,16, 9, 13, 24, 6, 12, };

            // Print only even numbers with Lambda: x % 2 == 0  to check if remainder is 0
            Console.WriteLine("Printing Even Numbers: ");
            ProcessData.ProcessNumbers(myNumbers, x => x % 2 == 0);

            // Print numbers greater than 10 by Lambda: x > 10
            Console.WriteLine("Printing Numbers > 10:");
            ProcessData.ProcessNumbers(myNumbers, x => x > 10);
            Console.WriteLine();



            Console.WriteLine("Task-4");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            var squaredNumbers = numbers.Select(n => n * n).ToList();

            foreach (var num in squaredNumbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\n");


            Console.WriteLine("Premium Books above Rs. 1000:");
            List<Book> books = new List<Book>
            {
                new Book { Title = "The Let Them Theory:", Price = 1825 },
                new Book { Title = "How to Catch a Snowman", Price = 800 },
                new Book { Title = "Don Quixote", Price = 960 },
                new Book { Title = "The Lord of the Rings", Price = 2080 }
            };

            
            var premiumBooks = books.Where(b => b.Price > 1000).ToList();

            foreach (var b in premiumBooks)
            {
                Console.WriteLine($"- {b.Title}: Rs. {b.Price}");
            }
            Console.WriteLine();

            
            Console.WriteLine("Student Scholarship Sorting:");
            List<Student> students = new List<Student>
            {
                new Student { Name = "Bigya" },
                new Student { Name = "Pariskit" },
                new Student { Name = "Aayusha" },
                new Student { Name = "Imon" },
                new Student { Name = "Sijal" },
                new Student { Name = "Safal" },
                new Student { Name = "Bidur" },
                new Student { Name = "Aaditya" },
                new Student { Name = "Ishani" },
                new Student { Name = "Aagya" }
            };

            // Sort alphabeticaly (A - Z) 
            var sortedStudents = students.OrderBy(s => s.Name).ToList();

            foreach (var s in sortedStudents)
            {
                Console.WriteLine($"- {s.Name}");
            }
            Console.WriteLine();



            Console.WriteLine("Task-5");
            List<CashierSales> salesData = new List<CashierSales>
            {
                new CashierSales { CashierID = "C1", SalesAmount = 8800 },
                new CashierSales { CashierID = "C2", SalesAmount = 2300 },
                new CashierSales { CashierID = "C3", SalesAmount = 13550 },
                new CashierSales { CashierID = "C4", SalesAmount = 15050 }
            };

            // Aggregates return a single value from a collection
            int totalCashiers = salesData.Count;
            double totalSales = salesData.Sum(s => s.SalesAmount);
            double maxSales = salesData.Max(s => s.SalesAmount);
            double minSales = salesData.Min(s => s.SalesAmount);
            double avgSales = salesData.Average(s => s.SalesAmount);

            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: {totalSales}");
            Console.WriteLine($"Highest: {maxSales}, Lowest: {minSales}, Average: {avgSales}");
            Console.WriteLine();

            // Quantifier Operators
            Console.WriteLine("Election Commission Office");
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Samana", Age = 19 },
                new Applicant { Name = "Alzeena", Age = 20 }, 
                new Applicant { Name = "Darshan", Age = 22 },
                new Applicant { Name = "Bigya", Age = 17 },
            };

            // Applicant under 18 and 16 quilifier.
            bool applicantunder18 = applicants.Any(a => a.Age < 18);
            bool applicantOver16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"Are there any applicants under 18? {applicantunder18}");
            Console.WriteLine($"Are all applicants above 16? {applicantOver16}");
            Console.WriteLine();

            // Element Operators
            Console.WriteLine(" Music App");
            List<Song> playlist = new List<Song>
            {
                new Song { Title = "HOT by Seventeen", DurationInSeconds = 216 }, 
                new Song { Title = "Super by Seventeen", DurationInSeconds = 192 }, 
                new Song { Title = "Habit by Seventeen", DurationInSeconds = 244 }, 
                new Song { Title = "To You by Seventeen", DurationInSeconds = 207 },
                new Song { Title = "Aju Nice by Seventeen", DurationInSeconds = 189 },
                new Song { Title = "Left and Right by Seventeen", DurationInSeconds = 246 },
                //new Song { Title = "Ek Villain Mashup", DurationInSeconds = 674 }
            };

            
            var firstSong = playlist.First();
            var lastSong = playlist.Last();
            var firstLongSong = playlist.First(s => s.DurationInSeconds > 240); 

            // Checking for > 10 mins (600s).
            var tenMinSong = playlist.FirstOrDefault(s => s.DurationInSeconds > 600);

            Console.WriteLine($"First: {firstSong.Title}, Last: {lastSong.Title}");
            Console.WriteLine($"First > 4min: {firstLongSong.Title}");

            if (tenMinSong == null)
                Console.WriteLine("First > 10min: None found (Result is null)");
            else
                Console.WriteLine($"First > 10min: {tenMinSong.Title}");
            Console.WriteLine();





            Console.WriteLine("Task-6");
            List<TourBooking> bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Anish", Destination = "London", Price = 450000, DurationInDay = 7, IsInternational = true },
                new TourBooking { CustomerName = "Shovan", Destination = "Mustang", Price = 50000, DurationInDay = 5, IsInternational = false },
                new TourBooking { CustomerName = "Nikesh", Destination = "Chitwan", Price = 22000, DurationInDay = 4, IsInternational = false},
                new TourBooking { CustomerName = "Salina", Destination = "India", Price = 25000, DurationInDay = 3, IsInternational = true },
                new TourBooking { CustomerName = "Nikhil", Destination = "China", Price = 120000, DurationInDay = 10, IsInternational = true },
                new TourBooking { CustomerName = "Abhishek", Destination = "ABC ", Price = 100000, DurationInDay = 7, IsInternational = false }

            };

            // Execute Query Pipeline
            var report = bookings
                // Tours > 10,000 AND Duration > 4 days
                .Where(b => b.Price > 10000 && b.DurationInDay > 4)

                // Create a new anonymous object with specific fields.
                .Select(b => new
                {
                    CustomName = b.CustomerName,
                    Destination = b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic", // Ternary operator
                    Price = b.Price
                })

                // Sort by Category
                .OrderBy(x => x.Category)
                // Then sort by Price
                .ThenBy(x => x.Price)
                .ToList();

            Console.WriteLine("{0,-15} | {1,-15} | {2,-15} | {3,-10}", "Name", "Destination", "Category", "Price");
            Console.WriteLine(new string('-', 60));

            foreach (var item in report)
            {
                Console.WriteLine($"{item.CustomName,-15} | {item.Destination,-15} | {item.Category,-15} | {item.Price,-10}");
            }
        }


    }


    
}
