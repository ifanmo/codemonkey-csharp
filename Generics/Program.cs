namespace Generics;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello, World!");

        MyList<int> myIntList = new MyList<int>();
        myIntList.field = 5;
        
        MyList<bool> myBoolList = new MyList<bool>();
        myBoolList.field = true;
        Console.WriteLine(myBoolList.MyFunction());
        Console.WriteLine(myIntList.MyFunction());
        
        MyTestFunction(false);
    }

    private static void MyTestFunction<T>(T p) {
        Console.WriteLine(p);
    }

    private class MyList<T> {

        public T field;

        public T MyFunction() {
            return default;
        }
    }
}