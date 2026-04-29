namespace DataBoxing;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        int i = 56;
        object o = i;
        
        i = (int)o;
        Console.WriteLine(i);
    }
}