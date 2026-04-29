namespace Classes;

public class Program {
    
    private static void Main(string[] args) {
        
        Unit unit = new Unit();
        Player player = new Player("Ifan");
        Enemy enemy = new Enemy();

        Unit unit2 = unit;
        unit2.Move();
        unit.Move();
        player.Move();
        enemy.Move();
        
        Console.WriteLine(player.ToString());
        
    }

    public class Player : Unit {
        private string playerName;
        public Player(string playerName) {
            speed = 5f;
            this.playerName = playerName;
        }

        public override void Move() {
            Console.WriteLine("Move player");
        }

        public override string ToString() {
            return "Player: " + playerName;
        }
    }

    public class Enemy : Unit {
        protected int enemyHealth;

        public override void Move() {
            Console.WriteLine("Move Enemy");
        }
    }

    public class Unit {
        public float speed;

        public virtual void Move() {
            Console.WriteLine("Move unit");
        }
    }
}
    
