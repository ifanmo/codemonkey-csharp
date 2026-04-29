using System.Collections;

namespace IEnumerable;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");
        
        PlayerStats playerStats = new  PlayerStats();
        foreach (Stat stat in playerStats) {
            Console.WriteLine(stat);
        }
    }

    public class PlayerStats : IEnumerable<Stat> {
        public Stat dexterity = new Stat { name = "Dexterity", value = 12};
        public Stat health =  new Stat { name = "Health", value = 20 };
        public Stat energy = new Stat { name = "Energy", value = 50 };
        
        public IEnumerator<Stat> GetEnumerator() {
            return new PlayerStatEnumerator(this);
        }

        IEnumerator System.Collections.IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }

        public class PlayerStatEnumerator : IEnumerator<Stat> {
            
            private PlayerStats playerStats;
            private int index;
            
            public PlayerStatEnumerator(PlayerStats playerStats) {
                this.playerStats = playerStats;
                index = -1; 
            }

            public Stat Current {
                get {
                    switch (index) {
                        default:
                        case 0: return playerStats.dexterity;
                        case 1: return playerStats.health;
                        case 2: return playerStats.energy;
                    }
                }
            }
            

            public bool MoveNext() {
                index++;
                if (index > 2) {
                    index = -1;
                }

                return index != -1;
            }

            public void Reset() {
                throw new NotImplementedException();
            }

            object? IEnumerator.Current => Current;


            public void Dispose() {
            }
        }
    }

    public class Stat {
        public string name;
        public int value;
        
        public override string ToString() {
            return "Name: " + name + ", Value: " + value;
        }
    }

    private class Player {
        
    }
}