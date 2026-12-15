public class Creature
{
    public string Name { get; set; } = "";
    public string Species { get; set; } = "";
    public int Energy { get; set; }


public Creature()
    {
    }

    public Creature(string name,string species,int energy)
    {
        Name=name;
        Species=species;
        Energy=energy;
        
    }

    
    public void print()
    {
       Console.WriteLine($"Name:{Name} ,Species:{Species},Energy:{Energy}");
    }

    }
