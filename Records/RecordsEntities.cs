// This using line lets us add simple "labels" (attributes) like [Key] to our properties.
// We need [Key] below so Entity Framework knows which field is the main ID.
using System.ComponentModel.DataAnnotations;

// This namespace name must match the one used in Albumscontext.cs and Program.cs.
// A common mistake is to leave an old name here (for example VinylsDetails or CdsDetails) which stops the files working together.
namespace RecordsDetails;

// This class represents ONE row in the Records table in the database.
// Earlier versions of this file still talked about Vinyls, which did not match the Records project.
public class Records
{
    // This property should match the AlbumID column in the Albums table in Albums.sql.
    // The [Key] label tells Entity Framework "this is the main ID column (the primary key)" for this table.
    [Key]
    public int RecordID { get; set; }

    // This should match the Title column in the Albums table (the name of the album).
    public string Title { get; set; } = string.Empty;

    // This should match the Artist column in the Albums table (who made the album).
    public string Artist { get; set; } = string.Empty;

    // This should match the Year column in the Albums table (the year the album came out).
    public int Year { get; set; }

    // This should match the Genre column in the Albums table (the style of music, like Rock or Pop).
    public string Label { get; set; } = string.Empty;
}

