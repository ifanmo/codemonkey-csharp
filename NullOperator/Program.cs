namespace NullOperator;

class Program {

    private static string playerName;
    
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        int playerNameLength;

        playerNameLength = GetStringLength(playerName ?? "");
        Console.WriteLine(playerNameLength);
    }
    
    private static int GetStringLength(string s) {
        return s.Length;
    }
}