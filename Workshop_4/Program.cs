using System;

namespace Workshop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    // Creating two objects of Student class
            //    Student s1 = new Student();
            //    Student s2 = new Student();

            //    // Assigning values to instance fields for first object
            //    s1.name = "Anish";
            //    s1.age = 20;
            //    s1.course = "Bsc Hons Computing";

            //    // Assigning values to instance fields for second object
            //    s2.name = "Ram";
            //    s2.age = 19;
            //    s2.course = "Information Technology";

            //    // Displaying values of object 1
            //    Console.WriteLine("Student 1 Details:");
            //    Console.WriteLine("Name: " + s1.name);
            //    Console.WriteLine("Age: " + s1.age);
            //    Console.WriteLine("Course: " + s1.course);

            //    // Displaying values of object 2
            //    Console.WriteLine("\nStudent 2 Details:");
            //    Console.WriteLine("Name: " + s2.name);
            //    Console.WriteLine("Age: " + s2.age);
            //    Console.WriteLine("Course: " + s2.course);

            //    // Printing static field
            //    Console.WriteLine("\nCollege Name: " + Student.collegeName);

            //    Console.ReadLine();

            //TASK - 2

            // Creating object of Calculator class
            //Calculator calc = new Calculator();

            // Calling welcome message
            //calc.PrintWelcome();

            // Taking input from user
            //Console.Write("Enter first number: ");
            //int n1 = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //int n2 = Convert.ToInt32(Console.ReadLine());

            // Calling Add method
            //int sum = calc.Add(n1, n2);
            //Console.WriteLine("Addition Result: " + sum);

            // Calling Multiply method (with user input)
            //int product1 = calc.Multiply(n1, n2);
            //Console.WriteLine("Multiplication Result: " + product1);

            // Calling Multiply method using default parameter
            //int product2 = calc.Multiply(n1);
            //Console.WriteLine("Multiplication Result: " + product2);

            // TASK - 3

            // Creating object of ParameterDemo class
            //ParameterDemo pd = new ParameterDemo();

            // Take input here
            //Console.Write("Enter a number to increase: ");
            //int value = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Before Increase: " + value);

            // Increase using ref
            //pd.Increase(ref value);

            //Console.WriteLine("After Increase: " + value);

            // Get full name using out
            //string fullName;
            //pd.GetFullName(out fullName);
            //Console.WriteLine("Full Name: " + fullName);

            // SumAll with user input
            //Console.Write("Enter upto how many values to sum: ");
            //int count = Convert.ToInt32(Console.ReadLine());

            //Prepare array (10, 20, 30, ...)
            //int[] nums = new int[count];
            //for (int i = 0; i < count; i++)
            //{
            //    nums[i] = (i + 1) * 10;
            //}

            //int result = pd.SumAll(nums);
            //Console.WriteLine("Sum of all numbers: " + result);

            // TASK - 4

            // Creating object using default constructor
            //Player p1 = new Player();
            //p1.playerName = "Anish";
            //p1.level = 1;
            //p1.health = 100;

            //Console.WriteLine("\nPlayer 1 Details:");
            //Console.WriteLine("Name: " + p1.playerName);
            //Console.WriteLine("Level: " + p1.level);
            //Console.WriteLine("Health: " + p1.health);

            //// Creating object using parameterized constructor
            //Player p2 = new Player("Anisha", 10, 500);

            //Console.WriteLine("\nPlayer 2 Details:");
            //Console.WriteLine("Name: " + p2.playerName);
            //Console.WriteLine("Level: " + p2.level);
            //Console.WriteLine("Health: " + p2.health);

            //Task - 5
            // ----------- DayType Check -----------
            //Console.Write("Enter a day: ");
            //string day = Console.ReadLine().Trim().ToLower();

            //DayType dayType;

            //if (day == "sunday" || day == "saturday")
            //{
            //    dayType = DayType.Weekend;
            //}
            //else
            //{
            //    dayType = DayType.Weekday;
            //}

            //Console.WriteLine("It is: " + dayType);


            //// ----------- Book Record Part -----------

            //Book book1 = new Book("C# Programming", "Anders Hejlsberg", 22.99);

            //// Create new record using with expression (changing title & price)
            //Book book2 = book1 with { title = "Advanced C#", price = 1299.50 };

            //Console.WriteLine("\n Book 1 Details:");
            //Console.WriteLine($"Title: {book1.title}, Author: {book1.author}, Price: {book1.price}");

            //// Deconstructing 2nd object
            //var (title, author, price) = book2;

            //Console.WriteLine("\n Book 2 (Deconstructed Details):");
            //Console.WriteLine($"Title: {title}");
            //Console.WriteLine($"Author: {author}");
            //Console.WriteLine($"Price: {price}");

            // Task - 6
            static void RunDebugging()
            {
                Console.WriteLine("Enter the marks obtained: ");
                string markInput = Console.ReadLine();

                Console.WriteLine("Enter the total marks: ");
                string totalMarks = Console.ReadLine();

                if (!int.TryParse(markInput, out int marks))
                {
                    Console.WriteLine("Invalid input for  marks.");
                    return;
                }

                if (!int.TryParse(totalMarks, out int total))
                {
                    Console.WriteLine("Invalid input for total marks");
                    return;
                }

                if (total == 0)
                {
                    Console.WriteLine("Total marks can't be zero");
                    return;
                }

                //Why is it incorrect ?

                //Because marks and total are both int values.
                //In C#, integer division automatically removes decimal values.

                double percentage = (double)marks / total * 100.0;
                Console.WriteLine($"Percentage = {percentage}%");

            }
            RunDebugging();

            Console.WriteLine();

            //Task - 7
            /* 
             * RESEARCH ON HOW CONSTRUCTOR HELP IN SOFTWARE DEVELOPEMENT: 
             Constructors are very important in object oriented programming because they help us to create object in proper initial state. 
            When we create object, sometimes we must give some required values, like id, name, or connection string, and constructor forces user to pass these values so object is not half‑initialized. 
            Constructors also reduce repeating code, because all common initialization logic is written in one place inside the class.
             */

            /*
             * REASEARCH ON ONE OF THE OOP PRINCIPLES: 
             One important concept of object oriented programming is encapsulation. Encapsulation means we hide internal data of the class and only expose necessary methods or properties to the outside world. 
            This helps to protect data from invalid changes and makes code easier to maintain, because other parts of program use only public interface, not internal implementation.

             A class is like a blueprint or design of an object, it defines which fields, properties, and methods an object will have. 
            An object is one actual instance created from this class during program execution, with its own values in fields and properties. In simple words, class is plan, object is real thing created from that plan.
             */



        }



    }
}
