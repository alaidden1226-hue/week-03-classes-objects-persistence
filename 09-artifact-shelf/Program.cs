List<Artifact> artifacts =
         new List<Artifact>() {
             new Artifact("Coin","Gran",2),
             new Artifact("Old Clothing","Suldal",7),
             new Artifact("Ceramic","Stavanger",1),
             new Artifact("Sword","Lesja",4)
              };

PrintArtifacts(artifacts);

artifacts.Add(new Artifact("Skip","Gjellestad",3));

PrintArtifacts(artifacts);


static void PrintArtifacts(List<Artifact> artifacts)
{
    Console.WriteLine();
    Console.WriteLine($"The number of artifacts is :{artifacts.Count}");
    foreach (var item in artifacts)
    {
        Console.WriteLine($"Artifact Name:{item.Name} , Origin:{item.Origin} , Risk:{item.Risk}");
    }
}

// TODO: Opprett minst fire Artifact-objekter og legg dem i listen.
// TODO: Skriv Count og alle objektene.
// TODO: Legg til ett ekstra objekt og skriv Count igjen.
