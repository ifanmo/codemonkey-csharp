namespace Interfaces;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");
        
        IAttackable attackable = new Player() {
            health = 20
        };

        switch (attackable) {
            case Player player when player.health > 50:
                Console.WriteLine("Player is dead");
                player.PlayerSayHello();
                break;
            case Player player:
                player.PlayerSayHello();
                break;
            case Enemy enemy:
                Console.WriteLine("Hello enemy");
                break;
            default:
                break;
        }
    }

    private static void AttackObject(IAttackable attackable) {
        attackable.Damage();
    }

    public interface IAttackable {
        public void Damage();
    }

    public interface IMovable {
    }
    
    public interface IHasInventory {
    }

    public class Player : IAttackable, IMovable, IHasInventory {
        
        public int health;
        public void Damage() {
            Console.WriteLine("Player damaged");
        }
        
        public void PlayerSayHello() {
            Console.WriteLine("Player say hello");
        }
    }
    
    public class Enemy : IAttackable, IMovable, IHasInventory {
        public void Damage() {
            Console.WriteLine("Enemy damaged");
        }
    }
}