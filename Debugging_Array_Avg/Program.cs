using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Debugging_Array_Avg
{
    internal class Program
    {   
        public static void FindAverage()
        {
            List<int> list = new List<int> { 10, 20, 30, 40, 50 };
            int sum = 0;
            for (int i = 0; i < list.Count; i++)
            {
                sum = sum + list[i];
            }
            Console.WriteLine("Avg:" +( (sum) / list.Count));
        }
        static void Main(string[] args)
        {
            FindAverage();
              
        }
    }
}
