namespace Atributes_3_25_2026;

internal class ContactDebugDisplay(Contact contact)
{
    public string UpperName =>
        contact.FirstName.ToUpperInvariant();

    public string AgeInHex =>
        contact.AgeInYears.ToString("X");
}