// See https://aka.ms/new-console-template for more information

bool isPlaying = false;
string name = "Ifan";

if (true) {
    Console.WriteLine("Inside If");
} else {
    Console.WriteLine("Inside Else");
}

switch (name) {
    case "Ifan":
        Console.WriteLine("Name is Ifan");
        break;
    case "Hanna":
        Console.WriteLine("Name is Hanna");
        break;
    case "Rhys":
        Console.WriteLine("Name is Rhys");
        break;
    default:
        Console.WriteLine("Unknown");
        break;
    
}