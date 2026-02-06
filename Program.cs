using System.Collections;
namespace Assignment4._3
{
    internal class Program
    {


        public static Dictionary<char, int> CountFrequency(string userInput)
        {
           Dictionary<char, int> frequencyList = new Dictionary<char, int>();
            foreach (char c in userInput)
            {
                if (frequencyList.ContainsKey(c))
                {
                    frequencyList[c]++;
                }
                else
                {
                    frequencyList.Add(c, 1);
                }
            }

            return frequencyList;
        }
        public static void PrintUniqueElements()
        {
            Console.Clear();
            int size;
            Console.WriteLine("Print Unique elements Program\nPlease enter the size of your array");
            while (!int.TryParse(Console.ReadLine(), out size)) ;
            Console.WriteLine("Enter your elements:");

            string[] userInput = new string[size];
            for (int i = 0; i < userInput.Length; i++)
            {
                Console.Write($"Element {i + 1}: ");
                userInput[i] = Console.ReadLine();
                Console.WriteLine();
            }

            Array.Sort(userInput);
            Console.Write(userInput[0] + " ");
            for (int i = 1; i < size; i++)
            {
                if (userInput[i] != userInput[i - 1] || i == size) // i == size includes last index case ->1,1,2,2
                {
                    Console.Write(userInput[i] + " ");
                }
            }
            Console.ReadKey();
        }
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            long id = 0;
            string name = string.Empty;
            double unitsUsed = 0;
            Console.WriteLine("Program to Calculate electricity bill");
            Console.Write("Enter customer ID: ");
            while(!long.TryParse(Console.ReadLine(), out id)) ;
            Console.Write("Name: ");
            name = Console.ReadLine();
            Console.Write("Units used: ");
            while(!double.TryParse(Console.ReadLine(), out unitsUsed));

            Customer customer = new Customer(id, name, unitsUsed);
            Console.WriteLine( customer.ToString());
            Console.ReadKey();

            Console.Clear();
            Console.WriteLine("Count Frequency of each element");
            Console.WriteLine("Please enter a string: ");
            string userInput = Console.ReadLine();

            Dictionary<char, int> results;
            results = CountFrequency(userInput);
            foreach (var i in results)
            {
                Console.WriteLine($"Value: {i.Key}\tFrequency: {i.Value}");
            }

            Console.ReadKey();
            PrintUniqueElements();

        }
    }
}
