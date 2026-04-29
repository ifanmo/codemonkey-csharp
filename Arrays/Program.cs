namespace Arrays;

class Program {
    static void Main(string[] args) {
        int[] numbersArray = new int[] {2, 3, 4 , 5 , 6};
        Console.WriteLine($"There are {numbersArray.Length} numbers in the array");
        
        List<int> numbersList = new List<int>();
        numbersList.Add(1);
        numbersList.Add(2);
        numbersList.Add(3);
        numbersList.Add(4);
        numbersList.Insert(1, 5);
        numbersList.Insert(2, 6);
        Console.WriteLine(numbersList.Contains(10));
        Console.WriteLine(numbersList.IndexOf(2));
        Console.WriteLine($"There are {numbersList.Count} numbers in the list.");

        foreach (int item in numbersList) {
            Console.WriteLine(item);
        }
        
        foreach (int number in numbersArray) {
            Console.WriteLine(number + 1);
        }
    }
}