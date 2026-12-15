using System.ComponentModel;

string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};
//save data to the file 
List<string> fileSaveLines=new List<string>();
foreach (Creature creature in creatures)
{
    fileSaveLines.Add(ToFileLine(creature));
}
File.WriteAllLines(path,fileSaveLines);

//Read data from the file
string[] fileReadLines=File.ReadAllLines(path);
List<Creature> CreaturesFromFile=new List<Creature>();
foreach(string line in fileReadLines)
{
    CreaturesFromFile.Add(FromFileLine(line));
}

Console.WriteLine($"List of creatures in {path} ");

foreach(Creature creature in CreaturesFromFile)
{
   Console.WriteLine($"Creature Name:{creature.Name} , Spiecies={creature.Species},Energy={creature.Energy}");
}



static string ToFileLine(Creature creature)
{
    return $"{creature.Name}|{creature.Species}|{creature.Energy.ToString()}";
}

static Creature FromFileLine(string fileLine)
{

string[] data=fileLine.Split("|");
string name=data[0];
string species =data[1];
int energy=0;

int.TryParse(data[2],out energy);
    return new Creature(name,species,energy);
}

//foreach (string s in temp) Console.WriteLine(s);




// TODO: Konverter objektene til linjer og skriv dem til fil.
// TODO: Les filen.
// TODO: Rekonstruer gyldige Creature-objekter i en ny liste.
// TODO: Skriv resultatet.
