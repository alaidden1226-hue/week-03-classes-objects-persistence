

class Program
{
    static void Main()
    {
        PrintTransmission("The system is running");
        PrintTransmission("Router 1", "Signal received");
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