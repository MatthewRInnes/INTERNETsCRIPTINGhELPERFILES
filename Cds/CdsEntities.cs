// This name should match the namespace in CdsContext.cs so the classes work together.
namespace CdsDetails;

// This class name is used in CdsContext.cs and Program.cs, so the word "Film" must be spelt exactly the same everywhere.
// One object of this type is meant to match one row in the CDs table in the database.
public class Cds
{
    // This should match the ID column in the CDs table (for example CDID) so the right number is read and saved.
    public int CDID { get; set; }

    // This should match the Title column in the CDs table (the name of the CD).
    public string Title { get; set; } = string.Empty;

    // This should match the Year column in the CDs table (the year the CD came out).
    public string Artist { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
}

