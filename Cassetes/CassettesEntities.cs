// This using line lets us add simple "labels" (attributes) like [Key] to our properties.
// We need [Key] below so Entity Framework knows which field is the main ID.
using System.ComponentModel.DataAnnotations;

// This namespace name must match the one used in CassettesContext.cs and Program.cs.
// A common mistake is to leave an old name here (for example CdsDetails) which stops the files working together.
namespace CassettesDetails;

// This class represents ONE row in the Cassettes table in the database.
// Earlier I accidentally gave this the wrong class name (VinylsDatabase), which was confusing,
// because the context class is also called CassettesDatabase. Here it should just describe a single cassette.
public class Cassettes
{
    // This property should match the CassetteID column in the Cassettes table in Cassettes.sql.
    // The [Key] label tells Entity Framework "this is the main ID column (the primary key)" for this table.
    // Without [Key], EF complained with the error you saw: it did not know which field was the primary key.
    [Key]
    public int CassetteID { get; set; }

    // This should match the Title column in the Cassettes table (the name of the cassette).
    public string Title { get; set; } = string.Empty;

    // This should match the Artist column in the Cassettes table (who made the cassette).
    public string Artist { get; set; } = string.Empty;

    // This should match the Year column in the Cassettes table (the year the cassette came out).
    public int Year { get; set; }

    // This should match the Genre column in the Cassettes table (the style of music, like Rock or Pop).
    public string Genre { get; set; } = string.Empty;
}

