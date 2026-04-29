namespace ExceptionHandling;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        try {
            Player player = new Player();
            player.TestFunction();

        } catch (DivideByZeroException e) {
            Console.WriteLine("Divide by zero Exception");
        } catch (Exception e) {
            Console.WriteLine("Message " + e.Message + ", Stack Trace" + e.StackTrace);
        } finally {
            Console.WriteLine("Finally always runs");
        }
    }

    private class Player {

        public class InvalidPlayerNameException : Exception {
            
        }

        public void TestFunction() {
            throw new InvalidPlayerNameException();
        }
    }
}