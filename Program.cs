namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region TestQ1
            /*
            int a = 10;
            PassByValue(a);
            Console.WriteLine("After PassByValue: " + a);

            PassByReference(ref a);
            Console.WriteLine("After PassByReference: " + a);
            */
            #endregion

            #region TestQ2
            /*
            string[] arr = { "A", "B" };
            RefTypeByValue(arr);
            Console.WriteLine("After RefTypeByValue: " + string.Join(", ", arr));

            RefTypeByReference(ref arr);
            Console.WriteLine("After RefTypeByReference: " + string.Join(", ", arr));
            */
            #endregion

            #region TestQ3
            /*
            var result = SumAndSubtract(10, 5, 3, 2);
            Console.WriteLine("Sum = " + result.Item1 + ", Sub = " + result.Item2);
            */
            #endregion

            #region TestQ4
            /*
            int num = 25;
            Console.WriteLine("The sum of digits of " + num + " is: " + SumDigits(num));
            */
            #endregion

            #region TestQ5
            /*
            Console.WriteLine("Is 7 prime? " + IsPrime(7));
            Console.WriteLine("Is 10 prime? " + IsPrime(10));
            */
            #endregion

            #region TestQ6
            /*
            int[] arr = { 4, 9, 2, 7, 1 };
            int min = 0, max = 0;
            MinMaxArray(arr, ref min, ref max);
            Console.WriteLine("Min = " + min + ", Max = " + max);
            */
            #endregion

            #region TestQ7
            /*
            Console.WriteLine("Factorial of 5 = " + Factorial(5));
            */
            #endregion

            #region TestQ8
            /*
            string s = "hello";
            string changed = ChangeChar(s, 1, 'a');
            Console.WriteLine("Original: " + s);
            Console.WriteLine("Changed: " + changed);
            */
            #endregion

            #region TestQ15
            /*
            string input = "this is a test";
            Console.WriteLine("Reversed words: " + ReverseWords(input));
            */
            #endregion

            #region TestQ16
            /*
            int[,] arr2D = { { 1, 2 }, { 3, 4 } };
            int[,] copy = Copy2DArray(arr2D);

            Console.WriteLine("Copied 2D array:");
            for (int i = 0; i < copy.GetLength(0); i++)
            {
                for (int j = 0; j < copy.GetLength(1); j++)
                {
                    Console.Write(copy[i, j] + " ");
                }
                Console.WriteLine();
            }
            */
            #endregion


            #region Q9
            /*
            int[] arr = { 1, 2, 3, 4, 5 };
            int sum = 0;
            foreach (int x in arr) sum += x;
            Console.WriteLine("Sum of array = " + sum);
            */
            #endregion

            #region Q10
            /*
            int[] arr1 = { 1, 3, 5 };
            int[] arr2 = { 2, 4, 6 };
            int[] merged = new int[arr1.Length + arr2.Length];
            arr1.CopyTo(merged, 0);
            arr2.CopyTo(merged, arr1.Length);
            Array.Sort(merged);
            Console.WriteLine("Merged array: " + string.Join(", ", merged));
            */
            #endregion

            #region Q11
            /*
            int[] arr = { 1, 2, 2, 3, 1, 4, 2 };
            bool[] visited = new bool[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                if (visited[i]) continue;
                int count = 1;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                        visited[j] = true;
                    }
                }
                Console.WriteLine(arr[i] + " occurs " + count + " times");
            }
            */
            #endregion

            #region Q12
            /*
            int[] arr = { 10, 5, 20, 8, 2 };
            int min = arr[0], max = arr[0];
            foreach (int x in arr)
            {
                if (x < min) min = x;
                if (x > max) max = x;
            }
            Console.WriteLine("Min = " + min + ", Max = " + max);
            */
            #endregion

            #region Q13
            /*
            int[] arr = { 10, 20, 4, 45, 99 };
            Array.Sort(arr);
            Console.WriteLine("Second largest = " + arr[arr.Length - 2]);
            */
            #endregion

            #region Q14
            /*
            int[] arr = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
            int longest = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = arr.Length - 1; j > i; j--)
                {
                    if (arr[i] == arr[j])
                    {
                        int dist = j - i - 1;
                        if (dist > longest) longest = dist;
                        break;
                    }
                }
            }
            Console.WriteLine("Longest distance = " + longest);
            */
            #endregion

            #region Q17
            /*
            int[] arr = { 1, 2, 3, 4, 5 };
            Console.WriteLine("Array in reverse:");
            for (int i = arr.Length - 1; i >= 0; i--)
                Console.Write(arr[i] + " ");
            */
            #endregion
        }

        #region Q1
        /*
        static void PassByValue(int x)
        {
            x = 100;
        }

        static void PassByReference(ref int x)
        {
            x = 100;
        }
        */
        #endregion

        #region Q2
        /*
        static void RefTypeByValue(string[] arr)
        {
            arr[0] = "Changed";
            arr = new string[] { "New" };
        }

        static void RefTypeByReference(ref string[] arr)
        {
            arr[0] = "Changed";
            arr = new string[] { "New" };
        }
        */
        #endregion

        #region Q3
        /*
        static (int, int) SumAndSubtract(int a, int b, int c, int d)
        {
            int sum = a + b + c + d;
            int sub = a - b - c - d;
            return (sum, sub);
        }
        */
        #endregion

        #region Q4
        /*
        static int SumDigits(int n)
        {
            int sum = 0;
            while (n > 0)
            {
                sum += n % 10;
                n /= 10;
            }
            return sum;
        }
        */
        #endregion

        #region Q5
        /*
        static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }
        */
        #endregion

        #region Q6
        /*
        static void MinMaxArray(int[] arr, ref int min, ref int max)
        {
            min = arr[0];
            max = arr[0];
            foreach (int x in arr)
            {
                if (x < min) min = x;
                if (x > max) max = x;
            }
        }
        */
        #endregion

        #region Q7
        /*
        static int Factorial(int n)
        {
            int f = 1;
            for (int i = 1; i <= n; i++)
                f *= i;
            return f;
        }
        */
        #endregion

        #region Q8
        /*
        static string ChangeChar(string s, int pos, char c)
        {
            char[] arr = s.ToCharArray();
            arr[pos] = c;
            return new string(arr);
        }
        */
        #endregion

        #region Q15
        /*
        static string ReverseWords(string input)
        {
            string[] words = input.Split(' ');
            Array.Reverse(words);
            return string.Join(" ", words);
        }
        */
        #endregion

        #region Q16
        /*
        static int[,] Copy2DArray(int[,] arr)
        {
            int rows = arr.GetLength(0);
            int cols = arr.GetLength(1);
            int[,] copy = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    copy[i, j] = arr[i, j];
            return copy;
        }
        */
        #endregion
    }
}
