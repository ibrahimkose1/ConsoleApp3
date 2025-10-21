using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Alış veriş rutarını giriniz:");
            decimal alisverisTutari = Convert.ToDecimal(Console.ReadLine());

            if (alisverisTutari > 0 && alisverisTutari < 100)
            {
                Console.WriteLine("Ödemeniz gereken tutar: {0}", alisverisTutari);
            }
            else if (alisverisTutari >= 100 && alisverisTutari < 200)
            {
                decimal indirim = (alisverisTutari * 10) / 100;
                decimal indirimliFiyat = alisverisTutari - indirim;
                Console.WriteLine($"{alisverisTutari} TL değerinde alışveriş yaptığınız için {indirim} TL değerinde indirim kazandınız.");
                Console.WriteLine("ödemeniz gereken tutar: {0}", indirimliFiyat);
            }
            else if (alisverisTutari >= 200)
            {
                decimal indirim = (alisverisTutari * 20) / 100;
                decimal indirimliFiyat = alisverisTutari - indirim;
                Console.WriteLine("**************************");
                Console.WriteLine($"{alisverisTutari} TL değerinde alışveriş yaptığınız için {indirim}TL değerinde indirim kazandınız. ");
                Console.WriteLine("Ödemeniz gereken tutar: {0}", indirimliFiyat);
                Console.WriteLine("**************************");
            }
            Console.Read();
        }
    }
}
