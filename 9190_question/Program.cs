using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace _9190_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OrderedList orderedList = new OrderedList();

            // Test cases as shown in the question
            Console.WriteLine("Inserting 9...");
            orderedList.InsertNum(9);
            orderedList.PrintList();

            Console.WriteLine("Inserting 2...");
            orderedList.InsertNum(2);
            orderedList.PrintList();

            Console.WriteLine("Inserting 5...");
            orderedList.InsertNum(5);
            orderedList.PrintList();

            Console.WriteLine("Inserting 5 again...");
            orderedList.InsertNum(5);
            orderedList.PrintList();

            Console.WriteLine("Inserting 4...");
            orderedList.InsertNum(4);
            orderedList.PrintList();

            // --- Part B Testing ---
            Console.WriteLine("--- Testing ValueN ---");

            // The sequence is: 2, 4, 5, 5, 9
            // Index 1: 2
            // Index 2: 4
            // Index 3: 5
            // Index 4: 5
            // Index 5: 9

            Console.WriteLine($"Position 1 (Expect 2): {orderedList.ValueN(1)}");
            Console.WriteLine($"Position 2 (Expect 4): {orderedList.ValueN(2)}");
            Console.WriteLine($"Position 3 (Expect 5): {orderedList.ValueN(3)}");
            Console.WriteLine($"Position 4 (Expect 5): {orderedList.ValueN(4)}");
            Console.WriteLine($"Position 5 (Expect 9): {orderedList.ValueN(5)}");

            // Edge case: Testing at the very end
            Console.WriteLine("Inserting 10...");
            orderedList.InsertNum(10);
            Console.WriteLine($"Position 6 (Expect 10): {orderedList.ValueN(6)}");


        }
    }

    public class NumCount
    {
        private int num;
        private int count;

        public int GetNum() { return num; }
        public int GetCount() { return count; }

        public void SetNum(int num) { this.num = num; }
        public void SetCount(int count) { this.count = count; }

        public NumCount(int num, int count)
        {
            this.num = num;
            this.count = count;
        }

        public override string ToString()
        {
            return $"NumCount(num: {num}, count: {count})";
        }
    }

    public class OrderedList
    {
        Node<NumCount> lst;

        public void PrintList()
        {
            Node<NumCount> current = lst;
            while (current != null)
            {
                Console.WriteLine(current.GetValue().ToString());
                current = current.GetNext();
            }
            Console.WriteLine("null\n"); // Representing the end of the list
        }

        //O(n)
        public void InsertNum(int x) //סעיף א
        {

        }

        public int ValueN(int n) //סעיף ב
        {
            return 0;
        }

    }
}
