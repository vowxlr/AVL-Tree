using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace _180526_AVL_Tree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size = 10000;
            int[] numbers = new int[size];
            Random rnd = new Random(42);
            for (int i = 0; i < size; i++)
            {
                numbers[i] = rnd.Next(-50000, 50001);
            }

            AVLTree tree = new AVLTree();

            //Вставлка 1_000 чисел
            List<long> insertTimes = new List<long>();
            List<long> insertOps = new List<long>();

            for (int i = 0; i < size; i++)
            {
                long ops = 0;
                Stopwatch sw = Stopwatch.StartNew();
                tree.Add(numbers[i], ref ops);
                sw.Stop();
                insertTimes.Add(sw.ElapsedTicks * 1_000_000 / Stopwatch.Frequency);
                insertOps.Add(ops);
            }

            //Поиск 1_000 чисел
            List<long> searchTimes = new List<long>();
            List<long> searchOps = new List<long>();
            List<int> searchIndices = GetRandomIndices(size, 100);

            foreach (int idx in searchIndices)
            {
                long ops = 0;
                Stopwatch sw = Stopwatch.StartNew();
                tree.Find(numbers[idx], ref ops);
                sw.Stop();
                searchTimes.Add(sw.ElapsedTicks * 1_000_000 / Stopwatch.Frequency);
                searchOps.Add(ops);
            }
            //Удаление 1_000 чисел
            List<long> deleteTimes = new List<long>();
            List<long> deleteOps = new List<long>();
            List<int> deleteIndices = GetRandomIndices(size, 1000);

            foreach (int idx in deleteIndices)
            {
                long ops = 0;
                Stopwatch sw = Stopwatch.StartNew();
                tree.Remove(numbers[idx], ref ops);
                sw.Stop();
                deleteTimes.Add(sw.ElapsedTicks * 1_000_000 / Stopwatch.Frequency);
                deleteOps.Add(ops);
            }

            SaveToCSV("insert_data.csv", insertTimes, insertOps);
            SaveToCSV("search_data.csv", searchTimes, searchOps);
            SaveToCSV("delete_data.csv", deleteTimes, deleteOps);

            Console.WriteLine($"Вставка: время {Avg(insertTimes):F2} мкс, кол-во операций {Avg(insertOps):F2}");
            Console.WriteLine($"Поиск:   время {Avg(searchTimes):F2} мкс, кол-во операций {Avg(searchOps):F2}");
            Console.WriteLine($"Удаление: время {Avg(deleteTimes):F2} мкс, кол-во операций {Avg(deleteOps):F2}");
        }

        static List<int> GetRandomIndices(int max, int count)
        {
            Random rnd = new Random();
            List<int> result = new List<int>();
            while (result.Count < count)
            {
                int idx = rnd.Next(max);
                if (!result.Contains(idx))
                {
                    result.Add(idx);
                }
            }
            return result;
        }

        static void SaveToCSV(string filename, List<long> times, List<long> ops)
        {
            using (StreamWriter sw = new StreamWriter(filename))
            {
                sw.WriteLine("TimeMicroseconds,OperationCount");
                for (int i = 0; i < times.Count; i++)
                {
                    sw.WriteLine($"{times[i]},{ops[i]}");
                }
            }
        }

        static double Avg(List<long> list)
        {
            if (list.Count == 0)
            {
                return 0;
            }
            long sum = 0;
            for (int i = 0; i < list.Count; i++)
            {
                sum += list[i];
            }
            return (double)sum / list.Count;
        }
    }
}
