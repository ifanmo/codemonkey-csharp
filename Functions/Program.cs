namespace Functions;

class Program {
    static void Main(string[] args) {
        int age = 21;
        SayHello("David", age); // Some kind of comment
        
        // This is a single-line comment
        /*
         * This is
         * a
         * is
         * multi-line
         * comment
         */
    }
    static void SayHello(string playerName = "Ifan",  int age = 20) {
        Console.WriteLine($"Hello, {playerName} you are {age} years old.");
    }
    
    static int AddNumbers(int num1, int num2) {
        return num1 + num2;
    }

    static int AddNumbers(int num1, int num2, int num3) {
        return num1 + num2 + num3;
    }
    
    static bool IsPositive(int x) {
        return x >= 0;
    }
}