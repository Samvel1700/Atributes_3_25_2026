using System.Diagnostics;

namespace Atributes_3_25_2026;

[DebuggerDisplay("First Name = {FirstName} and Age In Years = {AgeInYears}")]
[DebuggerTypeProxy(typeof(ContactDebugDisplay))]
public class Contact
{
    public required string FirstName { get; set; }
    public int AgeInYears { get; set; }
}
