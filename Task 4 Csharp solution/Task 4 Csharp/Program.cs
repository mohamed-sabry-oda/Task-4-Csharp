using System;

namespace Task_4_Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region problem 1
            // 1
            //int[] arr01 = new int[3] { 1, 2, 3 };
            //// 3
            //int[] arr02 = new int[] { 1, 2, 3 }; 
            //// 4
            //int[] arr03 = { 1, 2, 3 };

            //for (int i = 0; i < arr01.Length; i++)
            //{
            //    Console.WriteLine(arr01[i]);
            //}
            //arr01[3] = 5;//  IndexOutOfRangeException. 
            #endregion


            #region problem 2
            //int[] arr1 = { 1, 2, 3 };
            //int[] arr2 = { 4, 5, 6 };
            //Console.WriteLine(arr1.GetHashCode());
            //Console.WriteLine(arr2.GetHashCode());
            //arr1 = arr2; // shallow copy
            //Console.WriteLine(arr1.GetHashCode());
            //Console.WriteLine(arr2.GetHashCode());

            //arr2 = (int[])arr1.Clone(); // deep copy

            //Console.WriteLine(arr1.GetHashCode());
            //Console.WriteLine(arr2.GetHashCode());
            #endregion

            #region problem 3
            //int[,] arr = new int[3, 3];
            //for(int i=0; i<arr.GetLength(0); i++)
            //{
            //    Console.WriteLine($"student {i+1}");
            //    for(int j=0; j<arr.GetLength(1); j++)
            //    {
            //        Console.WriteLine($"subject {j+1}");
            //        Console.ReadLine();
            //    }
            //}

            //// print
            //for(int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for(int j=0;j<arr.GetLength(1); j++)
            //    {
            //        Console.WriteLine(arr[i,j] );   
            //    }
            //}
            #endregion


            #region problem 4
            //int[] n = { 1, 6, 3, };
            //foreach (int i in n)
            //{
            //    Console.WriteLine(i);
            //} // 1 6 3
            //Array.Sort(n); // class member function
            //foreach (int i in n)
            //{
            //    Console.WriteLine(i);
            //} // 1 3 6
            //Array.Reverse(n);
            //foreach (int i in n)
            //{
            //    Console.WriteLine(i);
            //} // 6 3 1
            //Array.IndexOf(n,1);
            //foreach (int i in n)
            //{
            //    Console.WriteLine(i);
            //} // 6 3 1
            //int[] n2 = { 1, 4, 3 };
            //n2 = (int[])n.Clone(); // object member function
            //foreach (int i in n2)
            //{
            //    Console.WriteLine(i);
            //} // 6 3 1
            #endregion


            #region problem 5
            //int[] arr = { 1, 2, 3, 4 };
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}
            //foreach(int num in arr)
            //{
            //    Console.WriteLine(num);
            //}

            //int x = 3;
            //while (x >= 0)
            //{
            //    Console.WriteLine(arr[x]);
            //    x--;
            //}
            #endregion


            #region problem 6
            //int num;
            //bool flag;
            //do
            //{
            //    Console.WriteLine("enter a positive odd num");
            //    flag= int.TryParse(Console.ReadLine(),out num );
            //} while(num % 2 ==0 || !flag);
            #endregion
        }
    }
}
