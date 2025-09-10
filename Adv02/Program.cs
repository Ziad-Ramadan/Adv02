using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
namespace Adv02
{
    class Program
    {
        #region q3 part one 
        //public static void reversenumber(Queue<int> queue)
        //{
        //    Stack<int> stack = new Stack<int>();
        //    while (queue.Count > 0)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }
        //    while (stack.Count > 0)
        //    {
        //        Console.WriteLine(stack.Pop());
        //    }
        //}
        #endregion
        #region q4 part one
        //public static void balance(string input)
        //{
        //    Stack<char> stack = new Stack<char>();
        //    foreach (char c in input)
        //    {
        //        if (c == '(' || c == '{' || c == '[')
        //        {
        //            stack.Push(c);
        //        }
        //        else if (c == ')' || c == '}' || c == ']')
        //        {
        //            if (stack.Count == 0)
        //            {
        //                Console.WriteLine("not balanced");
        //                return;
        //            }
        //            char nextone = stack.Pop();
        //            if ((c == ')' && nextone != '(') || (c == '}' && nextone != '{') || (c == ']' && nextone != '['))
        //            {
        //                Console.WriteLine("not balanced");
        //                return;
        //            }
        //        }
        //    }
        //    if (stack.Count == 0)
        //    {
        //        Console.WriteLine("balanced");
        //    }
        //    else
        //    {
        //        Console.WriteLine("not balanced");
        //    }
        //}
        #endregion
        #region Q5 part one
        //public static int[] removeduplicates(int[] arr)
        //{
        //    List<int> result = new List<int>();
        //    foreach (int i in arr)
        //    {
        //        if (!result.Contains(i))
        //        {
        //            result.Add(i);
        //        }
        //    }
        //    return result.ToArray();
        //}
        #endregion
        #region q6 part one
        //public static int[] removeodds(int[] arr)
        //{
        //    List<int> result = new List<int>();
        //    foreach (int i in arr)
        //    {
        //        if (i % 2 == 0)
        //        {
        //            result.Add(i);
        //        }
        //    }
        //    return result.ToArray();
        //}
        #endregion
        #region q8 part one
        //public static void Searchandfind(Stack<int> numbers, int target)
        //{
        //    int count = 0;
        //    bool found = false;

        //    while (numbers.Count > 0)
        //    {
        //        count++;
        //        int current = numbers.Pop();

        //        if (current == target)
        //        {
        //            Console.WriteLine($"Target was found successfully and the count = {count}");
        //            found = true;
        //            break;
        //        }
        //    }

        //    if (!found)
        //    {
        //        Console.WriteLine("Target was not found");
        //    }
        //}
        #endregion
        #region q9 part one
        //public static List<int> intersection(int[] arrone, int[] arrtwo)
        //{
        //    Dictionary<int, int> counts = new Dictionary<int, int>();
        //    List<int> result = new List<int>();

        //    foreach (int num in arrone)
        //    {
        //        if (counts.ContainsKey(num))
        //            counts[num]++;
        //        else
        //            counts[num] = 1;
        //    }

        //    foreach (int num in arrtwo)
        //    {
        //        if (counts.ContainsKey(num) && counts[num] > 0)
        //        {
        //            result.Add(num);
        //            counts[num]--;
        //        }
        //    }
        //    return result;
        //}
        #endregion
        #region Q10 part one
        //static ArrayList findnumbersforthesum(ArrayList list, int target)
        //{
        //    List<int> nums = list.Cast<int>().ToList();
        //    int start = 0;
        //    int Sum = 0;
        //    for (int end = 0; end < list.Count; end++)
        //    {
        //        Sum += nums[end];
        //        while (Sum > target && start <= end)
        //        {
        //            Sum -= nums[start];
        //            start++;
        //        }
        //        if (Sum == target)
        //        {
        //            ArrayList result = new ArrayList();
        //            for (int i = start; i <= end; i++)
        //            {
        //                result.Add(list[i]);
        //            }
        //            return result;
        //        }
        //    }
        //    return null;
        //}
        #endregion
        #region Q11 part one
        //static Queue<int> reversek(Queue<int> numbers, int k)
        //{
        //    if (numbers.Count == 0 || k <= 0 || k > numbers.Count)
        //        return numbers;
        //    Stack<int> stack = new Stack<int>();
        //    for (int i = 0; i < k; i++)
        //    {
        //        stack.Push(numbers.Dequeue());
        //    }
        //    while (stack.Count > 0)
        //    {
        //        numbers.Enqueue(stack.Pop());
        //    }
        //    int remaining = numbers.Count - k;
        //    for (int i = 0; i < remaining; i++)
        //    {
        //        numbers.Enqueue(numbers.Dequeue());
        //    }
        //    return numbers;
        //}
        #endregion
        public static void Main(string[] args)
        {
            #region Q1
            //int size = int.Parse(Console.ReadLine());
            //int numberofqueries = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //Array.Sort(arr);
            //for (int i = 0; i < numberofqueries; i++)
            //{
            //    int query = int.Parse(Console.ReadLine());
            //    int counter =0;
            //    for(int j = 0; j < size; j++)
            //    {
            //        if(arr[j] > query)
            //        {
            //            counter++;
            //        }
            //    }
            //    Console.WriteLine(counter);
            //}
            #endregion
            #region Q2
            //int size = int.Parse(Console.ReadLine());
            //string[] number = Console.ReadLine().Split(' ');
            //int[] arr = new int[size];
            //bool parlidromm = true;
            //for (int i = 0; i < size; i++)
            //{
            //    arr[i] = int.Parse(number[i]);
            //}
            //for (int i = 0; i < size; i++)
            //{
            //    if (arr[i] != arr[size - 1 - i])
            //    {
            //        parlidromm = false;
            //    }
            //}
            //if (parlidromm == true)
            //{
            //    Console.WriteLine("yes");
            //}
            //else
            //{
            //    Console.WriteLine("no");
            //}

            #endregion
            #region Q3 part two
            //Queue<int> queue = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            //reversenumber(queue);
            #endregion
            #region Q4 part two
            //string input = Console.ReadLine();
            //balance(input);
            #endregion
            #region Q5 part two
            //int[] arr = new int[] { 1, 2, 7, 7, 3, 4, 2, 4, 5, 6, 8, 1, 8, 8, 5 };
            //Console.WriteLine(string.Join(" ", removeduplicates(arr)));
            #endregion
            #region Q6 part two
            //int[] arr = new int[] { 1, 2, 7, 7, 3, 4, 2, 4, 5, 6, 8, 1, 8, 8, 5 };
            //Console.WriteLine(string.Join(" ", removeodds(arr)));
            #endregion
            #region Q7
            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);       
            //queue.Enqueue("Apple");  
            //queue.Enqueue(5.28);    
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q8 part two
            //Stack<int> number = new Stack<int>();
            //List<int> numbers = new List<int>() { 1,2,3,4,5,6,7 };
            //foreach (int i in numbers)
            //{
            //    number.Push(i);
            //}
            //int target = int.Parse(Console.ReadLine());
            //Searchandfind(number, target);
            #endregion
            #region Q9 part two 
            //int arronesize = int.Parse(Console.ReadLine());
            //string[] numberarrone = Console.ReadLine().Split(' ');
            //int arrtwosize = int.Parse(Console.ReadLine());
            //string[] numberarrtwo = Console.ReadLine().Split(' ');
            //int[] arrone = new int[arronesize];
            //int[] arrtwo = new int[arrtwosize];
            //for (int i = 0; i < arronesize; i++)
            //{
            //    arrone[i] = int.Parse(numberarrone[i]);
            //}
            //for (int i = 0; i < arrtwosize; i++)
            //{
            //    arrtwo[i] = int.Parse(numberarrtwo[i]);
            //}
            //List<int> intersections = intersection(arrone, arrtwo);
            //Console.WriteLine(string.Join(" ", intersections));
            #endregion
            #region Q10 part two
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;
            //ArrayList result = findnumbersforthesum(numbers, target);
            //Console.WriteLine( string.Join(", ", result.ToArray()));
            #endregion
            #region Q11 part two
            //Queue<int> numbers = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            //int k = 4;
            //Queue<int> result = reversek(numbers, k);
            //Console.WriteLine(string.Join(", ", result));
            #endregion
        }
    }
}

