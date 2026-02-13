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
                    int[] numbers = GetNumbers();

                    for (int x = 1; x < numbers.Length; x++)
                    {
                        int key = numbers[x];
                        int j = x - 1;

                        while (j >= 0 && numbers[j] > key)
                        {
                            numbers[j + 1] = numbers[j];
                            j--;
                        }
                        numbers[j + 1] = key;
                    }

                    Display(numbers);
                }
                else if (input == "2")
                {
                    Console.WriteLine("Bubble Sort");
                    int[] numbers = GetNumbers();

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

                    Display(numbers);
                }
                else if (input == "3")
                {
                    Console.WriteLine("Selection Sort");
                    int[] numbers = GetNumbers();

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

                    Display(numbers);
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

                Console.WriteLine(); 
            }
        }

        static int[] GetNumbers()
        {
            int[] numbers = new int[10];

            for (int x = 0; x < numbers.Length; x++)
            {
                try
                {
                    Console.Write($"Enter number {x + 1}: ");
                    int number = Convert.ToInt32(Console.ReadLine());
                    numbers[x] = number;
                }
                catch
                {
                    Console.WriteLine("Invalid Input!");
                    x--;
                }
            }

            return numbers;
        }

        static void Display(int[] numbers)
        {
            Console.Write("Sorted numbers: ");
            foreach (int num in numbers)
                Console.Write(num + " ");
            Console.WriteLine();
        }
    }
}

