namespace LINQ;

using System.Linq;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        List<Player> players = new List<Player> {
            new Player{playerName = "Iron Man", teamName = "Red"},
            new Player{playerName = "Spiderman", teamName = "Blue"},
            new Player{playerName = "Black Widow", teamName = "Red"},
            new Player{playerName = "Captain America", teamName = "Blue"},
        };
        players.Where(p => p.teamName == "Blue").ToList().ForEach(p => Console.WriteLine(p));
        
        IEnumerable<Player> bluePlayerIEnumerable = 
            from player in players
            where player.teamName == "Blue"
            select  player;

        foreach (Player player in bluePlayerIEnumerable) {
            Console.WriteLine(player);
        }
        
    }
    
    public class Player {
        public string playerName;
        public string teamName;

        public override string ToString() {
            return playerName + " " + teamName;
        }
    }
}