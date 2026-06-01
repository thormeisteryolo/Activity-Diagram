using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace Activity_Diagram
{
    public class Program
    {
        private static int time = 5000;
        public static void Main()
        {

            Selection();
        }

        private static void Selection()
        {
            Console.Clear();
            Console.WriteLine("Välj program 1-11");
            int program = int.Parse(Console.ReadLine());

            switch (program)
            {
                case 1:
                    OddEven();
                    break;
                case 2:
                    SizeComparison();
                    break;
                case 3:
                    First50();
                    break;
                case 4:
                    TempMidValue();
                    break;
                case 5:
                    BiggestNumber();
                    break;
                case 6:
                    BinarySearch();
                    break;
                case 7:
                    SortedList();
                    break;
                case 8:
                    SortList();
                    break;
                case 9:
                    VokalCount();
                    break;
                case 10:
                    PrimeNumber();
                    break;
                case 11:
                    AdditionSearch();
                    break;
            }
        }

        private static void OddEven()
        {
            Console.Clear();
            Console.WriteLine("Skriv in ett tal");
            int number = int.Parse(Console.ReadLine());
            if (number % 2 == 0)
            {
                Console.WriteLine($"Talet {number} är jämnt");
            }
            else
            {
                Console.WriteLine($"Talet {number} är udda");
            }
            Thread.Sleep(time);
            Selection();
        }

        private static void SizeComparison()
        {
            Console.Clear();
            Console.WriteLine("Skriv Tal 1");
            int Num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv Tal 2");
            int Num2 = int.Parse(Console.ReadLine());

            if (Num1 > Num2)
            {
                Console.WriteLine($"Tal 1: {Num1} är större än Tal 2: {Num2}");
            }
            else if (Num1 < Num2)
            {
                Console.WriteLine($"Tal 2: {Num2} är större än Tal 1: {Num1}");
            }
            Thread.Sleep(time);
            Selection();
        }

        private static void First50()
        {
            Console.Clear();
            int sum = 0;
            for (int i = 0; i <= 50; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Summan av de första 50 talen är: {sum}");
            Thread.Sleep(time);
            Selection();
        }

        private static void TempMidValue()
        {
            Console.Clear();
            int pos = 0;
            int sum = 0;
            int[] templist = new int[5];
            Console.WriteLine("Skriv in 5 temperaturer");
            while (pos < templist.Length)
            {
                int temp = int.Parse(Console.ReadLine());
                templist[pos] = temp;
                sum += temp;
                pos++;
            }
            int mid = sum / templist.Length;
            Console.WriteLine($"Medeltemperaturen är: {mid}");
            Thread.Sleep(time);
            Selection();
        }

        private static void BiggestNumber()
        {
            Console.Clear();

            int[] numlist = { 53, 323, 642, 6234, 711, 13, 24 };
            int sum = numlist[0];
            int i = 1;
            while (i < numlist.Length)
            {
                if (numlist[i] > sum)
                {
                    sum = numlist[i];
                }
                i++;
            }
            Console.WriteLine($"Det största talet i listan är: {sum}");
            Thread.Sleep(time);
            Selection();
        }

        private static void BinarySearch()
        {
            int[] list = { 4, 6, 9, 41, 435, 476, 501, 511 };
            Console.Clear();
            Console.WriteLine("Skriv in ett värde att söka efter");

            int searchValue = int.Parse(Console.ReadLine());

            int start = 0;
            int end = list.Length - 1;

            while (start <= end)
            {
                int mid = (start + end) / 2;
                if (list[mid] == searchValue)
                {
                    Console.WriteLine($"Värdet {list[mid]} hittat!");
                    start = end + 1;
                }
                else
                if (list[mid] < searchValue)
                {
                    start = mid + 1;
                }
                else
                {
                    end = mid - 1;
                }

            }
            Thread.Sleep(time);
            Selection();
        }

        private static void SortedList()
        {
            Console.Clear();
            int[] list = { 4, 6, 9, 41, 435, 476, 501, 511 };
            int j = 0;
            int length = list.Length;
            int[] templist = new int[list.Length];
            for (int i = 0; i < list.Length - 1;)
            { 
                if (list[j] % 2 == 0)
                {
                    
                    templist[i] = list[i];
                    i++;
                    j++;
                }
                else
                {
                    j++;
                }

                Console.WriteLine("Sorterad lista:");
                for (int k = 0; k < templist.Length; k++)
                {
                    if (templist[k] != 0)
                    {
                        Console.WriteLine(templist[k]);
                    }
                }
                Thread.Sleep(time);
                Selection();
            }

        }

        private static void SortList()
        { 
         int[] list = { 5325, 1245, 6124, 124, 435, 476, 501, 511 };
            Array.Sort(list);
            foreach (int num in list)
            {
                Console.WriteLine(num);
            }
            Thread.Sleep(time);
            Selection();
        }

        private static void VokalCount()
        {
            Console.Clear();
            Console.WriteLine("Skriv in en mening");
            string sentence = Console.ReadLine();
            sentence = sentence.ToLower();
            int count = 0;
            foreach (char c in sentence)
            {
                if ("aeiouåäö".Contains(c))
                {
                    count++;
                }
            }
            Console.WriteLine($"Antal vokaler i meningen: {count}");
            Thread.Sleep(time);
            Selection();
        }

        private static void PrimeNumber()
        {
            Console.Clear();
            Console.WriteLine("Skriv ett tal");
            int number = int.Parse(Console.ReadLine());
            bool isPrime = true;
            if (number <= 1)
            {
                isPrime = false;
            }
            else
            {
                for (int i = 2; i <= Math.Sqrt(number); i++)
                {
                    if (number % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }
            Console.Clear();
            if (isPrime)
            {
                Console.WriteLine("Ja");
            }
            else
            {
                Console.WriteLine("Nej");
            }
            Thread.Sleep(time);
            Selection();
        }

        private static void AdditionSearch()
        {
            Console.Clear();
            int[] list = { 4, 6, 9, 14, 16, 20, 25, 5 };
            Console.WriteLine("Skriv in ett värde");
            int searchValue = int.Parse(Console.ReadLine());
            bool found = false;
            while (!found)
            {
                for (int i = 0; i < list.Length; i++)
                {
                    for (int j = i + 1; j < list.Length; j++)
                    {
                        if (list[i] + list[j] == searchValue)
                        {
                            Console.WriteLine($"{searchValue} kan skapas genom att addera {list[i]} och {list[j]}");
                            found = true;
                            break;
                        }
                    }
                    if (found)
                    {
                        break;
                    }
                }
                if (!found)
                {
                    Console.WriteLine($"Kunde inte hitta två tal i listan som blev {searchValue}");
                    break;
                }
            }
            Thread.Sleep(time);
            Selection();
        }
    }
}
