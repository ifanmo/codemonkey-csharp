namespace Records;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");
        
        Person person = new Person("John", "Doe");
        Console.WriteLine(person);
    }
    
    public record Person(string FirstName, string LastName);

    public record Unit(float Speed);
    
    public record Player(string PlayerName, float Speed) : Unit(Speed);
}