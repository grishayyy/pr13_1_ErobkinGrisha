using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13_Erobkin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ArrayList list = new ArrayList();
                list.Add(4.5);
                list.Add(18);
                list.AddRange(new string[] { "Студент", "Петров" });
                ArrayList newList = new ArrayList();
                newList.Add("а");
                newList.Add(100);
                newList.Add("б");
                Console.Write("Введите индекс n1 для вставки новой коллекции: ");
                int n1 = int.Parse(Console.ReadLine());

                if (n1 >= 0 && n1 <= list.Count)
                {
                    list.InsertRange(n1, newList);
                }
                else
                {
                    Console.WriteLine("Некорректный индекс!");
                    return;
                }
                int n = n1 / 2;
                Console.Write("Введите количество элементов k для удаления: ");
                int k = int.Parse(Console.ReadLine());

                if (n >= 0 && n + k <= list.Count)
                {
                    list.RemoveRange(n, k);
                }
                else
                {
                    Console.WriteLine("Некорректные параметры удаления!");
                }
                Console.WriteLine("Новый список");
                foreach (object i in list)
                {
                    Console.WriteLine(i);
                }

                Console.ReadLine();
            }
            catch { Console.WriteLine("Неккоректный ввод данных"); }
        }
    }
}
