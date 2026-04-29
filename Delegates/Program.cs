using System.Numerics;

namespace Delegates;

class Program {

    private delegate void AttackDelegate();
    private delegate int MyDelegate(string str);

    private static AttackDelegate attackAction;
    private static Func<string , int> myFunc;
    
    private static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        attackAction = MeleeAttack;
        attackAction += RangedAttack;
        attackAction();
        
        Unit unit = new Unit();
        unit.MoveTo(new Vector3(1, 2, 3), (() 
            => Console.WriteLine("Reached Target")));
        
        unit.Update();
    }

    public class Unit {
        public Action onReachedTarget;

        public void MoveTo(Vector3 position, Action onReachedTarget) {
            // Assign target
            this.onReachedTarget = onReachedTarget;
        }
        
        public void Update() {
            // Move towards the target
            Thread.Sleep(2000);
            onReachedTarget();
        }
    }

    private static void MeleeAttack() {
        Console.WriteLine("Melee Attack");
    }
    
    private static void RangedAttack() {
        Console.WriteLine("Ranged Attack");
    }
    
    
    private static int MyTestFunction(string str) {
        return 0;
    }
}