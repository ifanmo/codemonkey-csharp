namespace SingletonDemo;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        Console.WriteLine(GameManager.Instance);
        GameManager.Instance.TestFunction();
    }

    public class GameManager {
        
        private static GameManager instance;

        public static GameManager Instance {
            get {
                if (instance == null) {
                    instance = new GameManager();
                }
                return instance;
            }
            private set {
                instance = value;
            }
        }

        private GameManager() {
            
        }
        
        public void TestFunction() {
            Console.WriteLine("Hello, GameManager!");
        }
    }
}