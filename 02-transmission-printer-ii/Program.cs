enum  ExtraOptions
{isPriority,repeat}
class Program
{
    static void Main()
    {
        PrintTransmission("System ready");
        PrintTransmission("Dock", "Gate unlocked");
        PrintTransmission("Dock", "Gate locked",ExtraOptions.isPriority);
        PrintTransmission("Dock", "Gate is ready",ExtraOptions.repeat);


        // TODO: Kall også din tredje overload.
    }

    static void PrintTransmission(string message)
    {
        Console.WriteLine($"[UNKNOWN] {message}");
    }

    static void PrintTransmission(string sender, string message)
    {
        Console.WriteLine($"[{sender}] {message}");
    }
 static void PrintTransmission(string sender, string message,ExtraOptions extraOptions)
    {

        if (extraOptions==ExtraOptions.isPriority)
        {
        Console.WriteLine($"[{sender}] [prioritet] {message}");
        }else if (extraOptions==ExtraOptions.repeat)
        {
            for (int repeat=1;repeat<=3;repeat++)
            {
             Console.WriteLine($"[{sender}] {message}");
            }

        }

    }

    // TODO: Lag tredje overload.
}