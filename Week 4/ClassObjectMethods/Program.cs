namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // Add Task 1 to Task 6 here, in this order.
            Student student1 = new Student();
            student1.Name = "Rohan";
            student1.Age = 21;
            student1.Course = "React JS";

            Student student2 = new Student();
            student2.Name = "Suyog";
            student2.Age = 19;
            student2.Course = "Django";

            Student student3 = new Student();
            student3.Name = "Ishan";
            student3.Age = 21;
            student3.Course = "UI/UX Design";
            
            Student.StudentCount = 2;
            Console.WriteLine($"Student 1: {student1.Name}, Age: {student1.Age}, Course: {student1.Course}");
            Console.WriteLine($"Student 2: {student2.Name}, Age: {student2.Age}, Course: {student2.Course}");
            Console.WriteLine($"Student 3: {student3.Name}, Age: {student3.Age}, Course: {student3.Course}");
            Console.WriteLine();

            Calculator calc= new Calculator();
            calc.PrintWelcome();

            int sum = calc.Add(7, 10);
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Multiplication(3,4): {calc.Multiply(3, 4)}");
            Console.WriteLine($"Multiplication(6): {calc.Multiply(6)}");
            Console.WriteLine();
            
            ParameterDemo Demo = new ParameterDemo();
            int score = 5;
            Demo.Increase(ref score);
            Console.WriteLine($"Score after Increase: {score}");

            Demo.GetFullName(out string fullName);
            Console.WriteLine($"Full Name: {fullName}");

            Console.WriteLine($"1, 2, 3, 4, 5): {Demo.SumAll(1, 2, 3, 4, 5)}");
            Console.WriteLine();

            Player defaultPlayer = new Player();
            Player configuredPlayer = new Player("Rohan", 5, 80);

            Console.WriteLine($"Default Player: Name: {defaultPlayer.PlayerName}, Level: {defaultPlayer.level}, Health: {defaultPlayer.health}");
            Console.WriteLine($"Configured Player: Name: {configuredPlayer.PlayerName}, Level: {configuredPlayer.level}, Health: {configuredPlayer.health}");
            Console.WriteLine();

            Console.Write("Enter a day (e.g. Sunday): ");
            string? dayInput = Console.ReadLine();
            string day = dayInput?.Trim() ?? "";

            Daytype dayType =
                day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
                    ? Daytype.Weekend
                    : Daytype.Weekday;

            Console.WriteLine($"It is: {dayType}");

            Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
            Book secondBook = firstBook with
            {
                title = "The Lord of the Rings",
                Price = 19.99
            };

            Console.WriteLine($"First book: {firstBook}");
            Console.WriteLine($"Second book: {secondBook}");

            (string title, string author, double price) = secondBook;
            Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
            Console.WriteLine();

        }
    }
}