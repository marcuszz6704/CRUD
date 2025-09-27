using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
                Console.Write("How many numbers?: ");
                int counter = int.Parse(Console.ReadLine());
                int[] input = new int[counter];
                for (int i = 0; i < counter; i++)
                {
                    Console.Write($"Input number {i + 1}: ");
                    input[i] = int.Parse(Console.ReadLine());

                }
            do
            {
                Console.WriteLine(" [EDIT] [SORT] [DISPLAY]");
                string move = Console.ReadLine().ToUpper();
                switch (move)
                {
                    case "EDIT":

                        Console.Write("What number do you want to change?: ");
                        int number = int.Parse(Console.ReadLine());
                        Console.Write("Input new number: ");
                        int newNum = int.Parse(Console.ReadLine());
                        for (int j = 0; j < counter; j++)
                        {
                            if (number == input[j])
                            {
                                input[j] = newNum;

                            }
                        }
                        break;

                    case "DISPLAY":
                        Console.WriteLine("New List of numbers");
                        foreach (int i in input)
                        {

                            Console.Write(i + " ");
                        }
                        Console.WriteLine();
                        break;
                    case "SORT":
                        Console.WriteLine("Choose a sorting Algorithm [BUBBLE] [SELECTION] [INSERTION] [EXCHANGE]");
                        string sort_choice = Console.ReadLine().ToUpper();
                        switch (sort_choice)
                        {
                            case "BUBBLE":
                                BubbleSort(input);

                                break;
                            case "SELECTION":
                                SelectionSort(input);

                                break;
                            case "INSERTION":
                                InsertionSort(input);

                                break;
                            case "EXCHANGE":
                                ExchangeSort(input);

                                break;
                        }
                        break;
                }
                

            } 
         
            while (1 > 0);
        }
        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j + 1] < arr[j])
                        (arr[j],arr[j+1]) = (arr[j+1], arr[j]);
                }
            }
            Console.WriteLine("Sorted!"); 
        }
        static void SelectionSort(int[] arr)
        {
            for (int i = 0;i < arr.Length - 1; i++)
            {
                int temp = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[temp]) temp = j;


                }
                (arr[temp], arr[i]) = (arr[i], arr[temp]);


            }
            Console.WriteLine("Sorted!");

        }
        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            Console.WriteLine("Sorted!");
        }
        static void ExchangeSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[i])
                        (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            }
            Console.WriteLine("Sorted!");
        }
    }
}
