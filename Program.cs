using System;
using System.Collections.Generic;
using static GenericCollections2.Classes.SwapGeneric;


namespace GenericCollections2.Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== завдання 1 ===\n");
            int n1 = 15;
            int n2 = 1000;
            Console.WriteLine($"n1 = {n1}, n2 = {n2}");
            Swap<int>(ref n1, ref n2);
            Console.WriteLine($"n1 = {n1}, n2 = {n2}\n");

            int num1 = 10;
            int num2 = 2000;           
            Console.WriteLine($"num1 = {num1}, num2 = {num2}");
            Swap (ref num1, ref num2);
            Console.WriteLine($"num1 = {num1}, num2 = {num2}\n");

            string s1 = "Alex", s2 = "Stella";
            Console.WriteLine($"s1 = {s1}, s2 = {s2}");
            Swap<string> (ref s1, ref s2);
            Console.WriteLine($"s1 = {s1.ToUpper()}, s2 = {s2.ToLower()}");
            Console.WriteLine($"Длина строки s1: {s1} = " + s1.Length);
            Console.WriteLine($"Длина строки s2: {s2} = " + s2.Length);

            Console.WriteLine("\n--- Через создание объекта ---");
            var p1 = new SwapGeneric("Александр");
            var p2 = new SwapGeneric("Антонина");
            Console.WriteLine($"\np1.Name = {p1.Name}, p2.Name = {p2.Name}");
            Swap(ref p1, ref p2);
            Console.WriteLine($"p1.Name = {p1.Name}, p2.Name = {p2.Name}");
            Console.WriteLine("...press any key...");
            Console.ReadKey();

            //==================================

            Console.WriteLine("\n=== завдання 2 ===\n");
            var queue = new SimplePrioryty<string, int>();
            queue.Enqueue("Написать рабочий план",3);
            queue.Enqueue("Помыть авто", 5);
            queue.Enqueue("Сделать ремонт на кухне",1);
            queue.Enqueue("Купить продукты", 2);
            queue.Enqueue("Позвонить детям", 7);

            Console.WriteLine($"Количество задач: {queue.Count}");
            Console.WriteLine($"Следующая задача: {queue.Peek()}");

            while (!queue.IsEmpty)
            {
                string s = queue.Dequeue();
                Console.WriteLine($"порядок выполнения заданий:  {s}");
            }
            Console.WriteLine("...press any key...");
            Console.ReadKey();
            //==================================

            Console.WriteLine("\n=== завдання 3 ===\n");
            var circulque = new CirculQueue<string>(4);
            Console.WriteLine($"Емкость: {circulque.Capacity} , Количество: {circulque.Count}");
            circulque.Enqueue("План 1 ");
            circulque.Enqueue("План 2 ");
            circulque.Enqueue("План 3 ");
            circulque.Enqueue("План 4 ");
            Console.WriteLine($"Емкость: {circulque.Capacity} , Количество заданий: {circulque.Count}");
            Console.WriteLine($"Первое в очереди Peek задание: {circulque.Peek()}");
                        
            try
            {
                Console.WriteLine($"\nПопытка добавить задачу");
                circulque.Enqueue("План 5 ");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n");
            }

            Console.WriteLine("--- Выполнение заданий ---");
            while (!circulque.IsEmpty)
            {
                string sq = circulque.Dequeue();
                Console.WriteLine($"Выполнение заданий:  {sq}");
            }
            Console.WriteLine("...press any key...");
            Console.ReadKey();
            //==================================

            Console.WriteLine("\n=== завдання 4 ===\n");
            var list = new Linkedlist<string>();
            list.AddEndList("План 1");
            list.AddEndList("План 2");
            list.AddEndList("План 3");
            list.AddEndList("План 4");

            list.AddPrimum("План Б");
            Console.WriteLine($"Количество элементов: {list.Count}");
            Console.WriteLine($"Первый элемент: {list.GetAt(0)}");

            foreach(var item in list)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("\n--- удаление элементов --- ");
            string remov = list.RemovePrimum();
            Console.WriteLine($"Удален элемент: {remov}");

            Console.WriteLine($"\n--- Весь список {list.Count} элементов --- ");
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("...press any key...");
            Console.ReadKey();
            //==================================

            Console.WriteLine("\n=== завдання 5 ===\n");
            DoublyLinkedList<string> ints = new DoublyLinkedList<string>();
            ints.AddPrimumTwo("apple");
            ints.AddPrimumTwo("banan");
            ints.AddLast("chery");
            ints.AddLast("fig");

            Console.WriteLine("Список:");
            foreach (string item in ints)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();

            //foreach (string item in ints)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();

            ints.Remove("chery");
            Console.WriteLine("После удаления \"chery\":");
            Console.WriteLine("Список:");
            foreach (string item in ints)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
            Console.WriteLine($"Количество элементов: {ints.Count}");
            Console.WriteLine($"Пустой список: {ints.IsEmpty}");
            //==================================

            Console.WriteLine("\n=== завдання 6 ===\n");
            Median<int> med1 = new Median<int>();
            List<int> number1 = new List<int> { 5, 2, 9, 1, 6 };
            Console.WriteLine($"Медиана чисел: {med1.FindMedian(number1)}");

            Median<int> med2 = new Median<int>();
            List<int> number2 = new List<int> { 4, 1, 7, 9, 3, 8 };
            Console.WriteLine($"Медиана чисел: {med2.FindMedian(number2)}");

            Median<string> med3 = new Median<string>();
            List<string> stroka1 = new List<string> { "apple", "banana", "cherry", "date", "fig" };
            Console.WriteLine($"Медиана строк: {med3.FindMedian(stroka1)}");

            Median<string> med4 = new Median<string>();
            List<string> stroka2 = new List<string> { "apple", "banana", "cherry", "date", "fig" };
            Console.WriteLine($"Медиана строк: {med4.FindMedian(stroka2)}");




        }
    }
}
