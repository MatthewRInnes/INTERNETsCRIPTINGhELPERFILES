// This using line lets us add simple "labels" (attributes) like [Key] to our properties.
// We need [Key] below so Entity Framework knows which field is the main ID.
using System.ComponentModel.DataAnnotations;

// This namespace name must match the one used in VinylsContext.cs and Program.cs.
// A common mistake is to leave an old name here (for example CdsDetails) which stops the files working together.
namespace VinylsDetails;

// This class represents ONE row in the Vinyls table in the database.
// Earlier I accidentally gave this the wrong class name (VinylsDatabase), which was confusing,
// because the context class is also called VinylsDatabase. Here it should just describe a single vinyl record.
public class Vinyls
{
    // This property should match the VinylID column in the Vinyls table in Vinyls.sql.
    // The [Key] label tells Entity Framework "this is the main ID column (the primary key)" for this table.
    // Without [Key], EF complained with the error you saw: it did not know which field was the primary key.
    [Key]
    public int VinylID { get; set; }

    // This should match the Title column in the Vinyls table (the name of the vinyl record).
    public string Title { get; set; } = string.Empty;

    // This should match the Artist column in the Vinyls table (who made the record).
    public string Artist { get; set; } = string.Empty;

    // This should match the Year column in the Vinyls table (the year the record came out).
    public int Year { get; set; }

    // This should match the Genre column in the Vinyls table (the style of music, like Rock or Pop).
    public string Genre { get; set; } = string.Empty;
}

