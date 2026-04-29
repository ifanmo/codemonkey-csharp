namespace Multithreading;

class Program {
    
    private static int resourceAmount;
    private static object resourceLock = new object();
    
    static void Main(string[] args) {
        Thread[]  workerThreads = new Thread[10];
        
        for (int i = 0; i < workerThreads.Length; i++) {
            workerThreads[i] = new Thread(AddResources);
        }
        for (int i = 0; i < workerThreads.Length; i++) {
            workerThreads[i].Start();
        }
        for (int i = 0; i < workerThreads.Length; i++) {
            workerThreads[i].Join();
        }
        Console.WriteLine("resourceAmount: " + resourceAmount);
        
        // Thread workerThread = new Thread(new ThreadStart(CalculatePathFinding));
        // workerThread.Start();
        //
        // Console.WriteLine("Main thread started!");
        // for (int i = 0; i < 10; i++) {
        //     Console.WriteLine("Main thread work");
        //     Thread.Sleep(500);
        // }
        // workerThread.Join();
        //
        // Console.WriteLine("Main thread finished!");
        
    }

    private static void CalculatePathFinding() {
        for (int i = 0; i < 10; i++) {
            Console.WriteLine("Calculating pathfinding...");
            Thread.Sleep(60);
        }
        Console.WriteLine("Pathfinding finished!");
    }
    
    private static void AddResources() {
        for (int i = 0; i < 10000; i++) {
            lock (resourceLock) {
                int tempResourceAmount = resourceAmount;
                tempResourceAmount++;
                resourceAmount = tempResourceAmount;
            }
        }
    }
}