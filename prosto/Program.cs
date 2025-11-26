using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prosto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] sales =
            {
                "Январь-Ноутбуки-5-120000",
                "Февраль-Телефоны-12-360000",
                "Март-Наушники-8-240000",
                "Апрель-Планшеты-3-90000",
                "Май-Зарядка-15-45000"
            };
            foreach (string s in sales)
            {
                Console.WriteLine($"{s.Split('-')[0]} -- {s.Split('-')[1]} -- {s.Split('-')[2]} -- {s.Split('-')[3]}");
            }
            Console.WriteLine();
            var mouth = sales.OrderByDescending(s => Convert.ToInt32(s.Split('-')[3])).Take(1);
            foreach (string m in mouth)
            {
                Console.WriteLine($"{m.Split('-')[0]} -- {m.Split('-')[3]}");
            }
            Console.WriteLine();
            var tovar = sales.OrderByDescending(s => Convert.ToInt32(s.Split('-')[2])).Take(1);
            foreach (string m in mouth)
            {
                Console.WriteLine($"{m.Split('-')[1]} -- {m.Split('-')[2]}");
            }
            Console.WriteLine();
            for (int i = 0; i < sales.Length; i++)
            {
                var s = sales[i].Split('-');
                var moth = s[0];
                var tov = s[1];
                double sred = Convert.ToInt32(s[3]) / Convert.ToInt32(s[2]);
                Console.WriteLine($"{moth} -- {tov} -- {sred}");
            }
        }
    }
}
