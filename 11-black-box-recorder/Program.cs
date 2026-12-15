string path = "blackbox.txt";
string[] Lines={"The first Line","The Second Line","The Thired Line"};
if (!File.Exists(path))
{    
File.WriteAllLines(path,Lines);    
}

string[] linesFromFile=File.ReadAllLines(path);
foreach(string line in linesFromFile)
{
    Console.WriteLine(line);

}
// TODO: Hvis filen ikke finnes, skriv eksempeldata.
// TODO: Les så alle linjene og skriv dem ut.
