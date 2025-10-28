using System;
using System.Collections;
using System.Collections.Generic;

namespace Advance_2
{
    internal class Program
    {

        public static int[] GenerateArr(int n)
        {
            int[] arr = new int[n]; // حجز n عناصر في المصفوفة

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            return arr;
        }

        public static List<int> Intersection(int []arr1 , int[] arr2) {
            List<int> list = new List<int> ();
            foreach (int item in arr1) { 
            if (arr2.Contains(item)) { 
                    list.Add (item);
                    var temp = arr2.ToList();  
                    temp.Remove(item);
                    arr2 = temp.ToArray();     
            }
            }
            return list;
        }

        public static void PushToStack(int []arr) {
        
            Stack<int> stack = new Stack<int>();

            for (int i = 0; i <arr.Length; i++) stack.Push(arr[i]);

            Console.Write("Enter Target Value : ");
            int.TryParse(Console.ReadLine(), out int target);

            int count = 0;
            foreach (int item in stack)
            {
                count++;
                if (item == target) {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    return;
                }
            }
            Console.WriteLine("Target was not found");

        }

        public static void queriesCheck(int[] arr , int queriesNum )
        {
            int count = 0;
            for (int i = 0; i < queriesNum; i++)
            {
                count = 0;
                Console.Write($"Enter {i+1}St Number : ");
                int.TryParse(Console.ReadLine(), out int num);
                for (global::System.Int32 j = 0; j < arr.Length; j++)
                {
                    if (num < arr[j]) count++;
                }
                Console.WriteLine($"in this array this number {num} have {count} bigger of him");
            }
        }


        public static void Swap<T>(ref T val1, ref T val2)
        {
            T temp = val1;
            val1 = val2;
            val2 = temp;
        }

        public static void BubbleSort(int[] arr) {
            bool swap = false;
            for (int i = 0; i < arr.Length; i++)
            {
                 swap = false;
                for (int j = 0; j < arr.Length -i- 1; j++)
                {
                    if(arr[j] > arr[j+1]) {
                        Swap(ref arr[j], ref arr[j+1]);
                        swap = true;
                    }
                }
                if (!swap)
                {
                    Console.WriteLine("Array is already sorted.");
                    break;
                }
            }
        }

        public static void Reverse(ArrayList arr)
        {

            int startIndex = 0;
            int lastIndex = arr.Count - 1;

            while (startIndex < lastIndex)
            {
                dynamic temp = (dynamic) arr[startIndex];
                arr[startIndex] = arr[lastIndex];
                arr[lastIndex] = temp;
                startIndex++;
                lastIndex--;
            }

        }
        public static bool IsPalindrome(int [] arr)
        {
            int startIndex = 0;
            int lastIndex = arr.Length- 1;
            while (startIndex < lastIndex)
            {
                if (arr[startIndex] != arr[lastIndex]) return false;
                startIndex++;
                lastIndex--;
            }
            return true;
        }
       

        public static void ReversQueue<T>(Queue<T> queue) {

            Stack<T> stack = new Stack<T>();
            while (queue.Count > 0) stack.Push(queue.Dequeue());
            while (stack.Count > 0) queue.Enqueue(stack.Pop());

        }

        static void Main(string[] args)
        {
            #region Q1
            //int[] arr = { 1, 4, 5, 6,100, 73, 2, 6 };
            //BubbleSort(arr);
            //foreach (var item in arr) Console.WriteLine(item);
            #endregion


            #region Q2
            //ArrayList arrayList = new ArrayList() { 1,2,3,4,5,6,7,9,10};
            //Reverse(arrayList);
            //foreach (var item in arrayList) Console.WriteLine(item);
            #endregion

            #region Q3
            //int[] arr = { 11 ,5, 3 };
            //Console.Write($"Enter Queries Number : ");
            //int.TryParse(Console.ReadLine(), out int Queries);
            //queriesCheck(arr, Queries == 0 ? 1 : Queries);
            #endregion

            #region Q4
            //int[] arr = { 1  ,2 , 3 , 1 };
            //Console.WriteLine(IsPalindrome(arr) ? "YES" : "NO");
            #endregion


            #region Q5
            //Queue<int> queue= new Queue<int>() ;
            //queue.Enqueue(1) ;
            //queue.Enqueue(2) ;
            //queue.Enqueue(3) ;
            //queue.Enqueue(4) ;
            //queue.Enqueue(5) ;
            //foreach (var item in queue) Console.WriteLine(item);
            //ReversQueue(queue);
            //Console.WriteLine("---------------------------------------");
            //foreach (var item in queue) Console.WriteLine(item);
            #endregion


            #region Q6

            #endregion



            #region Q7
            //int[] arr = { 1,3,4,1,6,8,4 };
            //Stack<int> stack = new Stack<int>();
            //for (int i = 0; i < arr.Length; i++) if (!stack.Contains(arr[i])) stack.Push(arr[i]);
            //foreach (var item in stack) Console.WriteLine(item);
            #endregion

            #region Q8
            //List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //for (int i = 0; i < list.Count; i++)if (list[i] % 2 == 1) list.RemoveAt(i);
            //foreach (int item in list) Console.WriteLine(item);
            #endregion

            #region Q9
            //Queue<object> queue = new Queue<object>();

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //foreach (int item in queue)
            //{
            //    try {Console.WriteLine(item);}
            //    catch (Exception err) { Console.WriteLine(err.Message);}
            //}
            #endregion

            #region Q10
            //int[] arr = { 1, 2, 3, 4, 5, 6 };
            //PushToStack(arr);
            #endregion




            #region Q11

            //Console.Write("Enter  First Count : ");
            //int.TryParse(Console.ReadLine(), out int  n1);
            //Console.Write("Enter  Second Count : ");
            //int.TryParse(Console.ReadLine(), out int  n2);
            //int[] arr1 = GenerateArr(n1);
            //int[] arr2 = GenerateArr(n2);
            //Console.WriteLine("-------------");
            //foreach (var item in Intersection(arr1, arr2))
            //{
            //    Console.WriteLine(item);
            //}
            #endregion


            #region Q12

            #endregion

            #region Q13

            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue(5);

            //int.TryParse(Console.ReadLine(), out int K);
            //Stack<int> stack = new Stack<int>();

            //for (int i = 0; i < K; i++) stack.Push(queue.Dequeue());

            //Queue<int> queue2 = new Queue<int>();
            //while (stack.Count > 0)
            //{
            //    queue2.Enqueue(stack.Pop());
            //}
            //while (queue.Count > 0)
            //{
            //    queue2.Enqueue(queue.Dequeue());
            //}


            //foreach (var item in queue2)  Console.Write(item + " ");
            #endregion


        }

    }
}
