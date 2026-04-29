namespace Events;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");
        
        Player player = new Player();
        PlayerHealthBar playerHealthBar = new PlayerHealthBar(player);
        player.Damage();
    }

    private class Player {

        public class OnPlayerDamagedEventArgs : EventArgs {
            public int previousHealth;
        }

        public event EventHandler<OnPlayerDamagedEventArgs> OnPlayerDamaged;

        public void Damage() {
            OnPlayerDamaged?.Invoke(this, new OnPlayerDamagedEventArgs {
                previousHealth = 56
            });
        }
    }

    private class PlayerHealthBar {
        public PlayerHealthBar(Player player) {
            player.OnPlayerDamaged += Player_OnPlayerDamaged;
        }

        private void Player_OnPlayerDamaged(object? sender, Player.OnPlayerDamagedEventArgs e) {
            Console.WriteLine($"{e.previousHealth} health damaged");
        }
    }
}