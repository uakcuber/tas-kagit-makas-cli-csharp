using System;
using System.Collections.Generic;
using System.Linq;
namespace TKM
{
    public class Program
    {

        public static void Main()
        {
            Console.Clear();
            Console.WriteLine("TAŞ MAKAS KAĞIT OYUNU");
            bool loop_status = true;
            string oyuncu_karari = "";
            var oyun = new Game_Main();
            while (loop_status)
            {
                bool isValidInput = false;

                while (!isValidInput)
                {
                    Console.Write("seçim-->");
                    oyuncu_karari = Console.ReadLine()!.ToLower();

                    if (oyuncu_karari == "taş" || oyuncu_karari == "makas" || oyuncu_karari == "kağıt")
                    {
                        isValidInput = true;
                    }

                    else
                    {
                        Console.WriteLine("Geçerli bir seçim yapın (taş kağıt makas)");
                    }
                }

                oyun.Game(oyuncu_karari);

                Console.Write("Tekrar oynamak ister misihiz (e/h) ");
                string loop_input = Console.ReadLine()!;
                if (loop_input == "h") { loop_status = false; }
                ;
            }

        }

    }
}
