// This using line lets us add simple "labels" (attributes) like [Key] and [Table] to our properties/classes.
// We need [Key] below so Entity Framework knows which field is the main ID,
// and [Table] so it knows which SQL table name to use.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// This namespace name must match the one used in artistsContext.cs and Program.cs.
// A common mistake (ERROR) is to leave an old or different name here, which stops the files working together.
namespace artistsDetails;

// This class represents ONE row in the artistsTable table in artists.sql.
// The [Table("artistsTable")] label is IMPORTANT here: without it, EF looks for a table called "artists"
// (based on the DbSet name) and you saw the RUNTIME ERROR: "no such table: artists".
// By pointing it at "artistsTable", we tell EF to use the actual table name from artists.sql.
[Table("artistsTable")]
// WARNING CS8981 (from the build output) was caused because the class name was all lower case ("artists").
// To follow normal C# rules and avoid that WARNING, we use "Artist" with a capital A here.
public class Artist
{
    // This property should match the ArtistID column in the artistsTable table in artists.sql.
    // The [Key] label tells Entity Framework "this is the main ID column (the primary key)" for this table.
    // One of your ERRORS ("'artists' does not contain a definition for 'ArtistID'") happened
    // because the property was called artistID (small a) but the code in Program.cs used ArtistID (capital A).
    // Renaming this to ArtistID fixes that mismatch.
    [Key]
    public int ArtistID { get; set; }

    // This should match the Name column in the artistsTable table (the name of the artist).
    public string Name { get; set; } = string.Empty;

    // This should match the Country column in the artistsTable table.
    public string Country { get; set; } = string.Empty;

    // This should match the DebutYear column in the artistsTable table (when the artist started).
    public int DebutYear { get; set; }

    // This should match the Genre column in the artistsTable table (the style of music, like Rock or Pop).
    public string Genre { get; set; } = string.Empty;
}

