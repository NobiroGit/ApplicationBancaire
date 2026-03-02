using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationBancaire
{
    internal class Display
    {
        public static void TxtDeroulant(string txt, int speed = 50, int timeClear = 2000, bool ClearOn = true)
        {
            foreach (var item in txt)
            {
                Console.Write(item);
                Thread.Sleep(speed);
            }

            Console.WriteLine();
            Console.WriteLine();

            if (ClearOn)
            {
                Thread.Sleep(timeClear);
                Console.Clear();
            }
        }
    }
}
