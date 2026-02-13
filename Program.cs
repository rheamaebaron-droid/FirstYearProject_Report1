using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            int LIMIT = 5;

            for (int i = 0; i < LIMIT; i++)
            {
                Console.WriteLine(" ╔═══════════════════════╗ ");
                Console.WriteLine(" ║       MAIN MENU       ║ ");
                Console.WriteLine(" ╠═══════════════════════╣ ");
                Console.WriteLine(" ║ 1. Insertion Sort     ║ ");
                Console.WriteLine(" ║ 2. Bubble Sort        ║ ");
                Console.WriteLine(" ║ 3. Selection Sort     ║ ");
                Console.WriteLine(" ║ 4. Exit               ║ ");
                Console.WriteLine(" ╚═══════════════════════╝ ");

                Console.Write("Enter Choice: ");
                string input = Console.ReadLine();

                if (input == "1")
                {
                    Console.WriteLine("Insertion Sort");

                    Console.Write("Enter unsorted numbers: ");
                    string inputNumbers = Console.ReadLine();
                    int[] numbers = new int[inputNumbers.Length];

                    for (int k = 0; k < inputNumbers.Length; k++)
                    {
                        numbers[k] = int.Parse(inputNumbers[k].ToString());
                    }

                    for (int x = 1; x < numbers.Length; x++)
                    {
                        int temp = numbers[x];
                        int j = x - 1;

                        while (j >= 0 && numbers[j] > temp)
                        {
                            numbers[j + 1] = numbers[j];
                            j--;
                        }

                        numbers[j + 1] = temp;
                    }

                    Console.Write("Sorted numbers: ");
                    foreach (int num in numbers)
                        Console.Write(num + " ");
                }
                else if (input == "2")
                {
                    Console.WriteLine("Bubble Sort");

                    Console.Write("Enter unsorted numbers: ");
                    string inputNumbers = Console.ReadLine();
                    int[] numbers = new int[inputNumbers.Length];

                    for (int k = 0; k < inputNumbers.Length; k++)
                    {
                        numbers[k] = int.Parse(inputNumbers[k].ToString());
                    }

                    for (int x = 0; x < numbers.Length - 1; x++)
                    {
                        for (int j = 0; j < numbers.Length - x - 1; j++)
                        {
                            if (numbers[j] > numbers[j + 1])
                            {
                                int temp = numbers[j];
                                numbers[j] = numbers[j + 1];
                                numbers[j + 1] = temp;
                            }
                        }
                    }

                    Console.Write("Sorted numbers: ");
                    foreach (int num in numbers)
                        Console.Write(num + " ");
                }
                else if (input == "3")
                {
                    Console.WriteLine("Selection Sort");

                    Console.Write("Enter unsorted numbers: ");
                    string inputNumbers = Console.ReadLine();
                    int[] numbers = new int[inputNumbers.Length];

                    for (int k = 0; k < inputNumbers.Length; k++)
                    {
                        numbers[k] = int.Parse(inputNumbers[k].ToString());
                    }

                    for (int x = 0; x < numbers.Length - 1; x++)
                    {
                        int minIndex = x;

                        for (int j = x + 1; j < numbers.Length; j++)
                        {
                            if (numbers[j] < numbers[minIndex])
                                minIndex = j;
                        }

                        int temp = numbers[minIndex];
                        numbers[minIndex] = numbers[x];
                        numbers[x] = temp;
                    }

                    Console.Write("Sorted numbers: ");
                    foreach (int num in numbers)
                        Console.Write(num + " ");
                }
                else if (input == "4")
                {
                    Console.WriteLine("Exiting...");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid Choice");
                    i--;
                }

                Console.WriteLine("\n");
            }
        }
    }
}