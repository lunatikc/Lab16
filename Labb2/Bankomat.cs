using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2
{
    internal class Bankomat
    {     
        private int id;
        private int minWithdraw;
        private int maxWithdraw;

        private int b10;
        private int b20;
        private int b50;
        private int b100;
        private int b200;
        private int b500;
        private int b1000;

        public void Init(int id, int min, int max)
        {
            this.id = id;
            minWithdraw = min;
            maxWithdraw = max;
        }

        public void Read()
        {
            Console.Write("ID: ");
            id = int.Parse(Console.ReadLine());

            Console.Write("Min withdraw: ");
            minWithdraw = int.Parse(Console.ReadLine());

            Console.Write("Max withdraw: ");
            maxWithdraw = int.Parse(Console.ReadLine());
        }

        // Завантаження купюр
        public void LoadMoney(int n10, int n20, int n50, int n100, int n200, int n500, int n1000)
        {
            b10 += n10;
            b20 += n20;
            b50 += n50;
            b100 += n100;
            b200 += n200;
            b500 += n500;
            b1000 += n1000;
        }

        // Загальна сума
        public int GetTotal()
        {
            return b10 * 10 +
                   b20 * 20 +
                   b50 * 50 +
                   b100 * 100 +
                   b200 * 200 +
                   b500 * 500 +
                   b1000 * 1000;
        }

        // Зняття грошей
        public bool Withdraw(int sum)
        {
            if (sum < minWithdraw || sum > maxWithdraw)
                return false;

            if (sum > GetTotal())
                return false;

            int temp = sum;

            int w1000 = Math.Min(temp / 1000, b1000);
            temp -= w1000 * 1000;

            int w500 = Math.Min(temp / 500, b500);
            temp -= w500 * 500;

            int w200 = Math.Min(temp / 200, b200);
            temp -= w200 * 200;

            int w100 = Math.Min(temp / 100, b100);
            temp -= w100 * 100;

            int w50 = Math.Min(temp / 50, b50);
            temp -= w50 * 50;

            int w20 = Math.Min(temp / 20, b20);
            temp -= w20 * 20;

            int w10 = Math.Min(temp / 10, b10);
            temp -= w10 * 10;

            if (temp != 0)
                return false;

            b1000 -= w1000;
            b500 -= w500;
            b200 -= w200;
            b100 -= w100;
            b50 -= w50;
            b20 -= w20;
            b10 -= w10;

            return true;
        }

        // Вивід
        public void Display()
        {
            Console.WriteLine(ToString());
        }

        // Перетворення в рядок
        public override string ToString()
        {
            return $"ATM ID: {id}\r\n" +
                   $"Total money: {GetTotal()} грн\r\n" +
                   $"10: {b10}\r\n" +
                   $"20: {b20}\r\n" +
                   $"50: {b50}\r\n" +
                   $"100: {b100}\r\n" +
                   $"200: {b200}\r\n" +
                   $"500: {b500}\r\n" +
                   $"1000: {b1000}";
        }
    }
}
