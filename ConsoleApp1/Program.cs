using System;
using System.Threading;

namespace parLab4
{
    public class Table
    {
        private readonly Semaphore[] forks = new Semaphore[5];
        private readonly Semaphore waiter = new Semaphore(2, 2);
        public Table()
        {
            for (int i = 0; i < 5; i++)
            {
                forks[i] = new Semaphore(1, 1);
            }
        }
        public void AskWaiter() => waiter.WaitOne();
        public void LeaveTable() => waiter.Release();
        public void GetFork(int id) => forks[id].WaitOne();
        public void PutFork(int id) => forks[id].Release();
        
    }

    public class Philosopher
    {
        private readonly Table table;
        private readonly int leftFork;
        private readonly int rightFork;
        private readonly int id;

        public Philosopher(int id, Table table)
        {
            this.id = id;
            this.table = table;
            this.leftFork = id;
            this.rightFork = (id + 1) % 5;
            Thread thread = new Thread(Run);
            thread.Start();
        }

        private void Run()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Philosopher" + id + " is thinking " + (i + 1) + " times");
                table.AskWaiter();
                table.GetFork(rightFork);
                table.GetFork(leftFork);
                Console.WriteLine("Philosopher" + id + " is eating " + (i + 1) + " times");
                table.PutFork(leftFork);
                table.PutFork(rightFork);
                table.LeaveTable();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Table table = new Table();
            for (int i = 0; i < 5; i++)
            {
                new Philosopher(i, table);
            }
        }
    }
}