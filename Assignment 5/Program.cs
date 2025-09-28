using System;

namespace Assignment_5
{
    internal class Program
    {
        static public void RunAssignmentPart1()
        {
            /*الفرق بين By Value و By Reference
                Passing by Value( في C#):
               لما تبعت متغير دالة بـ By Value، بيتم إرسال نسخة من القيمة.
             أي تعديل يحصل داخل الدالة ما يأثرش على القيمة الأصلية خارجها.
            لو عندك int x = 5 وبعت x لدالة، وعدّلت القيمة داخل الدالة، التغيير مش هيبان خارجها.
             ---------------------------------------------------------------------------------------------
            Passing by Reference (باستخدام ref أو out):
            هنا بتبعت العنوان الأصلي للمتغير، مش نسخة.
            أي تعديل يحصل داخل الدالة ينعكس مباشرة على القيمة الأصلية.
            لو عندك int x = 5 وبعت x للدالة بـ ref، وعدّلت القيمة، التغيير هيظهر برة الدالة كمان.
             */

            void IncrementByValue(int x)
            {
                x = x + 1;
            }

            void IncrementByReference(ref int x)
            {
                x = x + 1;
            }

            int a = 5;
            int b = 5;

            IncrementByValue(a);      // هنا مش هيغير قيمة a
            Console.WriteLine("Value of a after ByValue = " + a);


            IncrementByReference(ref b); // هنا هيغير قيمة b
            Console.WriteLine("Value of b after ByReference = " + b);
        }

        static public void RunAssignmentPart2()
        {
            /*
             * By Value مع Reference Type: تقدر تغير المحتوى بس مش العنوان.
             * By Reference مع Reference Type: تقدر تغير المحتوى والعنوان نفسه.
             */

            // مثال على Reference Type By Value
            void ChangeByValue(string[] arr)
            {
                arr[0] = "Changed";   // يغير المحتوى
                arr = new string[] { "New" }; // مش هينعكس برا
            }

            void ChangeByReference(ref string[] arr)
            {
                arr = new string[] { "New" }; // هيغير العنوان كمان
            }

            String[] words1 = { "Original" };
            String[] words2 = { "Original" };

            ChangeByValue(words1);
            Console.WriteLine("words1 after ByValue: " + words1[0]); // هيطبع "Changed"
            ChangeByReference(ref words2);
            Console.WriteLine("words2 after ByReference: " + words2[0]); // هيطبع "New"
        }

        static public void RunAssignmentPart3()
        {
           void calculate(int x, int y, out int sum, out int sub)
            {
                sum = x + y;
                sub = x - y;

            }

            Console.Write("Enter first number: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            calculate (a, b, out int sum, out int sub);

            Console.WriteLine("Summation = " + sum);
            Console.WriteLine("Subtraction = " + sub);

        }

        static public void RunAssignmentPart4()
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int sum= 0;
            while (number > 0)
            {
                sum += number % 10; // نضيف الرقم الأخير
                number /= 10;       // نشيل الرقم الأخير
            }

            Console.WriteLine("The sum of the digits is: " + sum);

        }
        static public void RunAssignmentPart5()
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            bool isPrime = true;

            if (number <= 1)
                isPrime = false;
            else
            {
                for (int i = 2; i * i <= number; i++)
                {
                    if (number % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }
            Console.WriteLine(number + (isPrime ? " is a prime number." : " is not a prime number."));
        }

        static public void RunAssignmentPart6() {
            int[] numbers = { 5, 2, 9, 1, 7 };

            int min = 0, max = 0;
            MinMaxArray(numbers, ref min, ref max);

            Console.WriteLine("Minimum: " + min);
            Console.WriteLine("Maximum: " + max);
        }
        static void MinMaxArray(int[] arr, ref int min, ref int max)
        {
            if (arr.Length == 0) return;

            min = max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min) min = arr[i];
                if (arr[i] > max) max = arr[i];
            }
        }
        static public void RunAssignmentPart7()
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            long factorial = 1;
            for(int i = 1; i <= number; i++)
            factorial *= i;

            Console.WriteLine("Factorial of " + number + " is: " + factorial);       
        }

        static public void RunAssignmentPart8()
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            Console.Write("Enter the index to change (0-based): ");
            int index = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the new character: ");
            char newChar = Console.ReadLine()[0];

            if (index < 0 || index >= input.Length)
                Console.WriteLine("Invalid index!");
            else
            {
                char[] chars = input.ToCharArray();
                chars[index] = newChar;
                Console.WriteLine("Modified string: " + new string(chars));
            }
        }

        static void RunAssignmentPart9()
        {
            int[] arr = { 5, 10, 15, 20, 25 , 30 };
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i]; 
            }

            Console.WriteLine("Sum of all elements: " + sum);
        }
        
        static public void RunAssignmentPart10()
        {
            int[] arr1 = { 1, 3, 5, 7 , 9 };
            int[] arr2 = { 2, 4, 6, 8  , 9};

            int[] merged = arr1.Concat(arr2).OrderBy(x => x).ToArray();

            Console.WriteLine("Merged array in ascending order: " + string.Join(" ", merged));
        }

        static public void RunAssignmentPart11()
        {
            int[] arr = { 1, 2, 3, 4, 5 , 1 , 1 , 1 , 2 , 3 , 5 };

            var freq = arr.GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count());

            foreach (var kv in freq)
            Console.WriteLine(kv.Key + " appears " + kv.Value + " times");

        }

        static public void RunAssignmentPart12()
        {
            int[] arr = { 5, 10, 3, 8, 2, 15, 7 };

            int min = arr[0];
            int max = arr[0];

        for(int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min) min = arr[i];
            if (arr[i] > max) max = arr[i];
        }
            Console.WriteLine("Minimum element: " + min);
            Console.WriteLine("Maximum element: " + max);
        }

        static public void RunAssignmentPart13()
        {
            int[] arr = { 5, 10, 3, 8, 2, 15, 7 };

            int secondLargest = arr.OrderByDescending(x => x).Skip(1).First();

            Console.WriteLine("Second largest element: " + secondLargest);
        }

        static public void RunAssignmentPart14()
        {
            Console.Write("Enter array elements separated by space: ");
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            Dictionary<int, int> firstIndex = new Dictionary<int, int>();
            int maxDist = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (!firstIndex.ContainsKey(arr[i]))
                    firstIndex[arr[i]] = i;
                maxDist = Math.Max(maxDist, i - firstIndex[arr[i]]);
            }

            Console.WriteLine("Longest distance: " + maxDist);

        }
        static void RunAssignmentPart15()
        {
            int[,] arr1 = new int[2, 3], arr2 = new int[2, 3];

            
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 3; j++)
                    arr2[i, j] = arr1[i, j] = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                    Console.Write(arr2[i, j] + " ");
                Console.WriteLine();
            }
        }
        
        public static void RunAssignmentPart16()
        {
            int[] arr = { 1, 2, 3, 4, 5 };

            for (int i = arr.Length - 1; i >= 0; i--)
                Console.Write(arr[i] + " ");
        }
        static void Main(string[] args)
        {
            RunAssignmentPart16();
        }
    }
}
