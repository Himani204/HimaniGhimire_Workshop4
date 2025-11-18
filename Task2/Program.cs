namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator c = new Calculator();

            c.PrintWelcome();

            Console.WriteLine(c.Add(9, 3));
            Console.WriteLine(c.Multiply(7, 2));
            Console.WriteLine(c.Multiply(7));
        }
    }
}