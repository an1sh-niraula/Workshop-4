namespace Workshop4
{
    public class Calculator
    {
        // Method 1: Prints welcome message
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method 2: Adds two integers and returns result
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method 3: Multiply with optional parameter (num2 default = 1)
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
