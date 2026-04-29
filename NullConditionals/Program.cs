namespace NullConditionals;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        Player player = new Player();
        Console.WriteLine(player?.GetPlayerName());

        List<string> playerNameList = null;
        Console.WriteLine(playerNameList?[0]);
    }

    public class Player {
        public string GetPlayerName() {
            return "Player";
        }
    }
}