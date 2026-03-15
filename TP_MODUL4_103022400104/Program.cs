using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL4_103022400104
{
    internal class Program
    {

        static void Main(string[] args)
        {
            KodePos kode = new KodePos();

            Console.Write("Masukkan nama kelurahan:");
            string Kelurahan = Console.ReadLine();

            string hasil = kode.getKodePos(Kelurahan);
            Console.WriteLine("Kode pos:" + hasil);
        }
    }
}
