// See https://aka.ms/new-console-template for more information

var greeter = new Greeter();

if (args.Length > 0)
{
    string name = args[0];
    Console.WriteLine(greeter.GetGreeting(name));
}
else
{
    Console.WriteLine(greeter.GetDefaultGreeting());
    Console.WriteLine("Usage: dotnet run <name>");
}

public class Greeter
{
    public string GetGreeting(string name)
    {
        return $"Hello, {name}!";
    }

    public string GetDefaultGreeting()
    {
        return "Hello, World!";
    }
}
