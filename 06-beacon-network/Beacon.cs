public class Beacon
{
    private static int count =0;
    public int Frequency { get; set; }
    public static int CreatedCount { 
        get{return count;} 
        private set {count=value;} }

    public Beacon(int frequency)
    {
        CreatedCount++;
        Frequency = frequency;
        // TODO: Oppdater CreatedCount.
    }
   
}

/* Hver beacon har sin egen frekvens, men systemet skal også vite hvor mange beacon-objekter som totalt har blitt konstruert.

Krav:

Frequency skal være instance-data.
CreatedCount skal være static.
Constructoren skal øke CreatedCount.
Opprett tre objekter og skriv både deres individuelle frekvenser og den delte counten.
Diskuter gjerne: hvorfor ville Frequency vært feil som static?
 */
