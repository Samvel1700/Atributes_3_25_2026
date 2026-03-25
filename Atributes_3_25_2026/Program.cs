using Atributes_3_25_2026;

Contact sarah = new Contact
{
    FirstName = "Sarah",
    AgeInYears = 42
};

 var sarahWriter = new ContactConsoleWriter(sarah);

sarahWriter.Write();

Console.WriteLine("\n\nHit enter to exit...");
Console.ReadLine();
