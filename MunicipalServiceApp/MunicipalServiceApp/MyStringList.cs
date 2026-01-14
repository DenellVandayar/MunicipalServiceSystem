using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public class MyStringList
    {
        private string[] items;
        private int count;

        public MyStringList()
        {
            items = new string[5]; 
            count = 0;
        }

        public void Add(string value)
        {
            if (count == items.Length)
            {
                string[] newItems = new string[items.Length * 2];
                for (int i = 0; i < items.Length; i++)
                    newItems[i] = items[i];
                items = newItems;
            }
            items[count++] = value;
        }

        public string Get(int index)
        {
            if (index < 0 || index >= count)
                throw new System.IndexOutOfRangeException();
            return items[index];
        }

        public int Count => count;
    }
}