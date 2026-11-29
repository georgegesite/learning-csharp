namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string message = "Hello World!";
            byte number1 = 1;
            short number2 = 2;
            int number3 = 150;
            float number5 = 1000f;
            double number6 = 5000.00;
            char char1 = 'E';
            bool isDone = true;

            Console.WriteLine(number6 + char1);
            Console.WriteLine(isDone);
	    Console.WriteLine(Addition(2,3));
        }

	static int Addition(int x, int y)
	{
		return x + y;
	}

    }
}
