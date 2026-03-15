using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL4_103022400104
{
    internal class KodePos
    {
        private Dictionary<string, string> tabelkodePos = new Dictionary<string, string>()
    {
        {"Batununggal", "40266"},
        {"Kujangsari", "40287"},
        {"Mengger", "40267"},
        {"Wates", "40256"},
        {"Cijaura", "40287"},
        {"Jatisari", "40286"},
        {"Margasari", "40286"},
        {"Sekejati", "40286"},
        {"Kebonwaru", "40272"},
        {"Maleer", "40274"}

};

        public string getKodePos(string namaKelurahan)
        {
            if (tabelkodePos.ContainsKey(namaKelurahan))
            {
                return tabelkodePos[namaKelurahan];
            }
            else
            {
                return "Kode pos tidak ditemukan untuk kelurahan tersebut.";
            }
        }
    }
}