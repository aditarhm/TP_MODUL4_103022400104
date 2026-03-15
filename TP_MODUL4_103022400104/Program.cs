using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL4_103022400104
{
    internal class Program
    {

        static void Main(string[] args)
        {
            DoorMachine pintu = new DoorMachine();

            pintu.BukaPintu();
            pintu.KunciPintu();
            pintu.BukaPintu();
        }
    }
}
