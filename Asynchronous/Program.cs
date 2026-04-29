namespace Asynchronous;

class Program {

    private static string serverReturnData;
    
    static async Task Main(string[] args) {
        Console.WriteLine("Hello, World!");
        
        string serverReturnData =  await ContactWebServer();
        Console.WriteLine(serverReturnData);
        
        Task eggsTask =  CookEggs();
        Task baconTask = CookBacon();
        Task toastTask = CookToast();
        
        await Task.WhenAll(eggsTask, baconTask, toastTask);
        
        Console.WriteLine("Breakfast Done");
    }

    public static async Task<string> ContactWebServer() {
        Console.WriteLine("Contacting web server...");
        await Task.Delay(3000);
        return "Data";
    }
    
    public static async Task CookEggs() {
        Console.WriteLine("Cooking eggs...");
        await Task.Delay(3000);
        Console.WriteLine("Eggs cooked!");
    }
    
    public static async Task CookBacon() {
        Console.WriteLine("Cooking bacon...");
        await Task.Delay(4000);
        Console.WriteLine("Bacon cooked!");
    }
    
    public static async Task CookToast() {
        Console.WriteLine("Cooking toast...");
        await Task.Delay(1000);
        Console.WriteLine("Toast cooked!");
    }
}