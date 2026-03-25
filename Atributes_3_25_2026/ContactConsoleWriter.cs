using System.Diagnostics;

namespace Atributes_3_25_2026;

public class ContactConsoleWriter(Contact contact)
{
    [Obsolete("This will be remuved in version2", false)]
    public void Write()
    {
        WriteFirstName();
        WriteAge();
    }

    private void WriteFirstName()
    {
        Console.WriteLine(contact.FirstName);
    }

    private void WriteAge()
    {
        OutputDebugInfo();
        OutputExtraInfo();
        Console.WriteLine(contact.AgeInYears);
    }

    [Conditional("DEBUG")]
    private void OutputDebugInfo()
    {
        Console.WriteLine("***DEBUG MODE***");
    }

    [Conditional("EXTRA")]
    private void OutputExtraInfo()
    {
        Console.WriteLine("***EXTRA MODE***");
    }
}




