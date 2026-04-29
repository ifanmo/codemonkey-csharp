using System.Diagnostics;

namespace Asserts;

class Program {
    static void Main(string[] args) {
        Player player = new Player("Ifan");
        Console.WriteLine(player.GetPlayerNameLength());
    }
    
    public class Player {
        private string name;

        public Player(string name) {
            this.name = name;
        }
        
        public int GetPlayerNameLength() => name.Length;
    }
}