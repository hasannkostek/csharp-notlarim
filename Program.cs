using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ornek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Kullanıcıdan 2 tane sayı alan ve ikisinin toplamını ekrana yazdıran programı yazınız.
            Console.Write("1. sayıyı Giriniz: ");
            string sayi1 = Console.ReadLine();
            Console.Write("2. sayıyı Giriniz: ");
            string sayi2 = Console.ReadLine();

            int toplam = Convert.ToInt32(sayi1) + Convert.ToInt32(sayi2);
            Console.WriteLine("Seçtiğiniz Sayıların Toplamı: " + toplam);

            
        }
    }
}
