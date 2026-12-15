public class ArtifactCatalog
{
    private List<Artifact> artifacts = new List<Artifact>();

    public void Add(Artifact artifact)
    {
        artifacts.Add(artifact);
        // TODO
    }

    
    public void PrintAll()
    {
        // TODO
        Console.WriteLine();
        Console.WriteLine("List of Artifacts:");

        foreach (var item in artifacts)
        {

         Console.WriteLine($"Artifact Name:{item.Name},Origin:{item.Origin} ");

        }
    }

    public Artifact? FindByName(string name)
    {
        foreach(var item in artifacts )
        {
            if (item.Name.Contains(name))
            {
                return item;

            }
        }
        return null;
    }


}
