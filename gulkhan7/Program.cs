using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gulkhan7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] GenerateSequence(int count)
            {
                int[] arr = new int[count];
                for (int i = 0; i < count; i++)
                    arr[i] = i + 1;
                return arr;
            }

            var seq = GenerateSequence(5);
            Console.WriteLine(string.Join(", ", seq));

        }
    }
}
