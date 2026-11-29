namespace RelearnDotnet;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("What is your favorite Color? ");
	string answer = Console.ReadLine(); 
	Console.WriteLine("Oh I love " + answer + " too");
    }
}
