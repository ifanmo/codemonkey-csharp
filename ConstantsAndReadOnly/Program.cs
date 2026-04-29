namespace ConstantsAndReadOnly;

class Program {
    
    private const float PLAYER_SPEED = 1.5f;
    private static readonly Player player = new Player(45);
    
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        Console.WriteLine(PLAYER_SPEED);
        Console.WriteLine(player.getHealthMax());
    }
    
    public class Player {
        public Player(int healthMax) {
            this.healthMax = healthMax;
        }

        private readonly int healthMax;

        public int getHealthMax() {
            return healthMax;
        }
    }
}