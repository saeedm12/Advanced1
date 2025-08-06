using System.Collections;

namespace Advanced1
{
    
    internal class Program
    {

        //static void ReverseArrayList(ArrayList list)
        //{
        //    int left = 0;
        //    int right = list.Count - 1;

        //    while (left < right)
        //    {
        //        // Swap elements
        //        object temp = list[left];
        //        list[left] = list[right];
        //        list[right] = temp;

        //        left++;
        //        right--;
        //    }
        //}
        static void EvenList(List<int> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (i%2==1)
                {
                    Console.WriteLine(list[i]); 
                }

            }

        }



        static void Main()
        {
            #region Problem1

            //var intrange = new Range<int>(20,30);
            //Console.WriteLine("Please Enter A Number to verify if is in Range : ");
            //int.TryParse(Console.ReadLine(), out int x);
            //Console.WriteLine($"{x} is in Range ? : {intrange.IsInRange(x)}");

            //var charRange = new Range<char>('a', 'm');
            //Console.WriteLine("Please Enter A Letter to verify if is in Range between A to M : ");
            //char.TryParse(Console.ReadLine(), out char m);
            //Console.WriteLine($"{m} is in Range ? : {charRange.IsInRange(m)}");

            #endregion
            #region Problem2
            //ArrayList myList = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Original ArrayList:");
            //foreach (var item in myList)
            //    Console.Write(item + " ");

            //ReverseArrayList(myList);

            //Console.WriteLine("\nReversed ArrayList:");
            //foreach (var item in myList)
            //    Console.Write(item + " ");

            #endregion

            #region Problem3
            //List<int> list = new List<int>();
            //list.AddRange(1,2,3,4,5,6,7,8,9,10);
            //EvenList(list);
            #endregion
            #region Problem 4
            //List<int> list = new List<int>(10);
            //Console.WriteLine($"Count : {list.Count} Capacity : {list.Capacity}");
           // FixedSizeList<int> CurrentList = new FixedSizeList<int>(5);
           // CurrentList.Add(1);
           // CurrentList.Add(2);
           // CurrentList.Add(3);
           // CurrentList.Add(4);
           // CurrentList.Add(5);
           // CurrentList.Add(6);
          
           //Console.WriteLine(CurrentList.Get(3));
            
            #endregion


        }
    }
}
