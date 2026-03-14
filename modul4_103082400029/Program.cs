using System;

namespace modul4_103082400029
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KodeBuah kode = new KodeBuah();

            Console.WriteLine("Kode Apel : " + kode.getKodeBuah("Apel"));
            Console.WriteLine("Kode Aprikot : " + kode.getKodeBuah("Aprikot"));
            Console.WriteLine("Kode Alpukat : " + kode.getKodeBuah("Alpukat"));
            Console.WriteLine("Kode Pisang : " + kode.getKodeBuah("Pisang"));
            Console.WriteLine("Kode Paprika : " + kode.getKodeBuah("Paprika"));
            Console.WriteLine("Kode Blackberry : " + kode.getKodeBuah("Blackberry"));
            Console.WriteLine("Kode Ceri : " + kode.getKodeBuah("Ceri"));
            Console.WriteLine("Kode Kelapa : " + kode.getKodeBuah("Kelapa"));
            Console.WriteLine("Kode Jagung : " + kode.getKodeBuah("Jagung"));
            Console.WriteLine("Kode Kurma : " + kode.getKodeBuah("Kurma"));
            Console.WriteLine("Kode Durian : " + kode.getKodeBuah("Durian"));
            Console.WriteLine("Kode Anggur : " + kode.getKodeBuah("Anggur"));
            Console.WriteLine("Kode Melon : " + kode.getKodeBuah("Melon"));
            Console.WriteLine("Kode Semangka : " + kode.getKodeBuah("Semangka"));


            PosisiKarakterGame karakter = new PosisiKarakterGame();

            karakter.TombolS();
            karakter.TombolW();
            karakter.TombolW();
            karakter.TombolS();
            karakter.TombolX();

            Console.ReadLine();
        }
    }
}