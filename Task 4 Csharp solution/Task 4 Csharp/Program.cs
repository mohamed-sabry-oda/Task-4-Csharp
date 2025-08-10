using System;
using System.Security.Cryptography.X509Certificates;

namespace Task_4_Csharp
{
    internal class Program
    {
        public enum DayOfWeek
        {
            Monday = 1,   
            Tuesday = 2,  
            Wednesday = 3,
            Thursday = 4, 
            Friday = 5,   
            Saturday = 6, 
            Sunday = 7    
        }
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



            #region problem 7
            //int[,] ArrOne = { { 1, 2, 3 }, { 4, 5, 6 } };
            //for (int i = 0; i < ArrOne.GetLength(0); i++)
            //{
            //    Console.Write($"row {i+1} : ");
            //    for (int j = 0; j < ArrOne.GetLength(1); j++)
            //    {
            //        Console.Write(ArrOne[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion


            #region problem 8
            // if-else
            //Console.WriteLine("enter a month number");
            //int num = int.Parse(Console.ReadLine());
            //if (num == 1)
            //    Console.WriteLine("January");
            //else if (num == 2)
            //    Console.WriteLine("February");
            //else if (num == 3)
            //    Console.WriteLine("March");
            //else if (num == 4)
            //    Console.WriteLine("April");
            //else if (num == 5)
            //    Console.WriteLine("May");
            //else if (num == 6)
            //    Console.WriteLine("June");
            //else if (num == 7)
            //    Console.WriteLine("July");
            //else if (num == 8)
            //    Console.WriteLine("August");
            //else if (num == 9)
            //    Console.WriteLine("September");
            //else if (num == 10)
            //    Console.WriteLine("October");
            //else if (num == 11)
            //    Console.WriteLine("November");
            //else if (num == 12)
            //    Console.WriteLine("December");
            //else 
            //    Console.WriteLine("Wrong input");

            // switch 
            //Console.WriteLine("Enter a month number:");
            //int num = int.Parse(Console.ReadLine());

            //switch (num)
            //{
            //    case 1:
            //        Console.WriteLine("January");
            //        break;
            //    case 2:
            //        Console.WriteLine("February");
            //        break;
            //    case 3:
            //        Console.WriteLine("March");
            //        break;
            //    case 4:
            //        Console.WriteLine("April");
            //        break;
            //    case 5:
            //        Console.WriteLine("May");
            //        break;
            //    case 6:
            //        Console.WriteLine("June");
            //        break;
            //    case 7:
            //        Console.WriteLine("July");
            //        break;
            //    case 8:
            //        Console.WriteLine("August");
            //        break;
            //    case 9:
            //        Console.WriteLine("September");
            //        break;
            //    case 10:
            //        Console.WriteLine("October");
            //        break;
            //    case 11:
            //        Console.WriteLine("November");
            //        break;
            //    case 12:
            //        Console.WriteLine("December");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid month number.");
            //        break;
            //}


            #endregion



            #region problem 9
            //int[] ArrOne = { 5, 4, 8 };
            //for (int i = 0; i < ArrOne.Length; i++)
            //{
            //    Console.Write(ArrOne[i] + " ");
            //}
            //Console.WriteLine();
            //Array.Sort(ArrOne);
            //for (int i = 0; i < ArrOne.Length; i++)
            //{
            //    Console.Write(ArrOne[i] + " ");
            //}
            //Console.WriteLine();
            //Console.WriteLine(Array.IndexOf(ArrOne, 8)); // 2
            //Console.WriteLine(Array.LastIndexOf(ArrOne, 4));// 0 after sort 
            #endregion



            #region problem 10
            //int[] ArrOne = { 10, 5, 6, 20 };
            //int sum = 0;
            //for(int i = 0; i< ArrOne.Length; i++)
            //{
            //    sum += ArrOne[i];
            //}
            //Console.WriteLine(sum);

            //sum = 0;
            //foreach(int num in ArrOne)
            //{
            //    sum += num;
            //}
            //Console.WriteLine(sum);
            #endregion



            #region part 02 problem 11
            //Console.WriteLine("enter num (1-7)");
            //int num = int.Parse(Console.ReadLine());
            //DayOfWeek day = (DayOfWeek)num;

            //Console.WriteLine(day);
            #endregion
        }
    }
}
