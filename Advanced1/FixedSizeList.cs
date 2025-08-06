using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced1
{
    public class FixedSizeList<T>
    {
        public static int capacity {  get; set; }
        private T[] items;
        private int count;
        //List<T> list = new List<T>(capacity);

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
            {
                Console.WriteLine("Capacity must be greater than 0.");
            }

            items = new T[capacity];
            count = 0;
        }
        public void Add(T item)
        {
            if (count>items.Length)
            {
                Console.WriteLine("List is already Full");
            }
            items[count] = item;
            count++;
        }
        public T Get(int index)
        {
            if (count > items.Length && count < 0)
            {
                Console.WriteLine("Element Not Found");
            }
            return items[index];
        }

    }
}
