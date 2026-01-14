using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public class MyIssueList
    {
        private Issue[] items;
        private int count;

        public MyIssueList()
        {
            items = new Issue[10]; 
            count = 0;
        }

        public void Add(Issue issue)
        {
            if (count == items.Length)
            {
                Issue[] newItems = new Issue[items.Length * 2];
                for (int i = 0; i < items.Length; i++)
                    newItems[i] = items[i];
                items = newItems;
            }
            items[count++] = issue;
        }

        public Issue Get(int index)
        {
            if (index < 0 || index >= count)
                throw new System.IndexOutOfRangeException();
            return items[index];
        }

        public int Count => count;
    }
}

