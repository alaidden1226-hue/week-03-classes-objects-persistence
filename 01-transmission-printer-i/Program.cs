

class Program
{
    static void Main()
    {
        PrintTransmission("the system is running");
        PrintTransmission("Route 1", "Signal received");
    }
    static void PrintTransmission(string message)
    {
            Console.WriteLine($"[UNKNOWN] {message}");

    }

    static void PrintTransmission(string sender, string message)
    {
                Console.WriteLine($"[{sender}] {message}");

    }
}