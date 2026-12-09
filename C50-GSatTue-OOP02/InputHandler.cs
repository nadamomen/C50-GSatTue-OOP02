using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class InputHandler
    {
        public void readString(out string str,string s)
        {
            while (true)
            {
                Console.WriteLine($"enter {s}: ");
                str = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(str)) continue;
                break;
            }
        }
        public void readDouble(out double num,string s)
        {
            while (true)
            {
                Console.WriteLine($"enter {s}: ");
                bool b =  double.TryParse(Console.ReadLine(), out num);
                if (!b) continue;
                break;
            }
        }
        public void readDecimal(out decimal num,string s)
        {
            while (true)
            {
                Console.WriteLine($"enter {s}: ");
                bool b = decimal.TryParse(Console.ReadLine(), out num);
                if (!b) continue;
                break;
            }
        }

    }
}
