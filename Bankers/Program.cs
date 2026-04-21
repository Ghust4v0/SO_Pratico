using System;
using System.Threading;

class BankersAlgorithm
{
    const int NUMBER_OF_CUSTOMERS = 5;
    static int NUMBER_OF_RESOURCES;

    static int[] available;
    static int[,] maximum;
    static int[,] allocation;
    static int[,] need;

    static object lockObj = new object();
    static Random rand = new Random();

    static void Main(string[] args)
    {
        // Entrada dos recursos
        NUMBER_OF_RESOURCES = args.Length;
        available = new int[NUMBER_OF_RESOURCES];

        for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
            available[i] = int.Parse(args[i]);

        maximum = new int[NUMBER_OF_CUSTOMERS, NUMBER_OF_RESOURCES];
        allocation = new int[NUMBER_OF_CUSTOMERS, NUMBER_OF_RESOURCES];
        need = new int[NUMBER_OF_CUSTOMERS, NUMBER_OF_RESOURCES];

        // Inicializando valores
        for (int i = 0; i < NUMBER_OF_CUSTOMERS; i++)
        {
            for (int j = 0; j < NUMBER_OF_RESOURCES; j++)
            {
                maximum[i, j] = rand.Next(1, available[j] + 1);
                allocation[i, j] = 0;
                need[i, j] = maximum[i, j];
            }
        }

        // Criando threads
        for (int i = 0; i < NUMBER_OF_CUSTOMERS; i++)
        {
            int customerId = i;
            new Thread(() => Customer(customerId)).Start();
        }
    }

    static void Customer(int customerId)
    {
        while (true)
        {
            int[] request = new int[NUMBER_OF_RESOURCES];

            lock (rand)
            {
                for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
                    request[i] = rand.Next(0, need[customerId, i] + 1);
            }

            if (RequestResources(customerId, request) == 0)
            {
                Thread.Sleep(1000);

                int[] release = new int[NUMBER_OF_RESOURCES];
                for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
                    release[i] = rand.Next(0, allocation[customerId, i] + 1);

                ReleaseResources(customerId, release);
            }

            Thread.Sleep(1000);
        }
    }

    static int RequestResources(int customer, int[] request)
    {
        lock (lockObj)
        {
            Console.WriteLine($"Cliente {customer} solicitando: {string.Join(",", request)}");

            for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
            {
                if (request[i] > need[customer, i])
                    return -1;

                if (request[i] > available[i])
                    return -1;
            }

            // Simulação
            for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
            {
                available[i] -= request[i];
                allocation[customer, i] += request[i];
                need[customer, i] -= request[i];
            }

            if (IsSafe())
            {
                Console.WriteLine("-> Aprovado");
                return 0;
            }
            else
            {
                // Desfaz
                for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
                {
                    available[i] += request[i];
                    allocation[customer, i] -= request[i];
                    need[customer, i] += request[i];
                }

                Console.WriteLine("-> Negado (estado inseguro)");
                return -1;
            }
        }
    }

    static void ReleaseResources(int customer, int[] release)
    {
        lock (lockObj)
        {
            Console.WriteLine($"Cliente {customer} liberando: {string.Join(",", release)}");

            for (int i = 0; i < NUMBER_OF_RESOURCES; i++)
            {
                available[i] += release[i];
                allocation[customer, i] -= release[i];
                need[customer, i] += release[i];
            }
        }
    }

    static bool IsSafe()
    {
        int[] work = new int[NUMBER_OF_RESOURCES];
        bool[] finish = new bool[NUMBER_OF_CUSTOMERS];

        Array.Copy(available, work, NUMBER_OF_RESOURCES);

        while (true)
        {
            bool found = false;

            for (int i = 0; i < NUMBER_OF_CUSTOMERS; i++)
            {
                if (!finish[i])
                {
                    bool possible = true;

                    for (int j = 0; j < NUMBER_OF_RESOURCES; j++)
                    {
                        if (need[i, j] > work[j])
                        {
                            possible = false;
                            break;
                        }
                    }

                    if (possible)
                    {
                        for (int j = 0; j < NUMBER_OF_RESOURCES; j++)
                            work[j] += allocation[i, j];

                        finish[i] = true;
                        found = true;
                    }
                }
            }

            if (!found)
                break;
        }

        foreach (bool f in finish)
            if (!f) return false;

        return true;
    }
}