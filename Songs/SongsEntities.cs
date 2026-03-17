// This using line lets us add simple "labels" (attributes) like [Key] and [Table] to our properties/classes.
// We need [Key] below so Entity Framework knows which field is the main ID,
// and [Table] so it knows which SQL table name to use.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

                                                // THIS NAMESPACE NAME MUST MATCH THE ONE USED IN SongsContext.cs AND Program.cs.
// BIG ERROR TO AVOID: if these three do not match, C# gives you CS0246 (TYPE NOT FOUND).
namespace SongsDetails;

// THIS CLASS REPRESENTS ONE ROW IN THE Songs TABLE IN Songs.sql.
// VERY IMPORTANT: THE TABLE NAME IN Songs.sql IS "Songs" (CREATE TABLE Songs ...),
// SO THE [Table] ATTRIBUTE HERE MUST ALSO SAY "Songs" OR YOU GET RUNTIME ERROR: "NO SUCH TABLE".
[Table("Songs")]
// CLASS NAME MUST MATCH WHAT YOU USE IN THE CONTEXT AND Program.cs (HERE WE USE "Songs" EVERYWHERE).
// STYLE RULE: IN C# CLASS NAMES SHOULD START WITH A CAPITAL LETTER (PASCALCASE) LIKE "Podcasts".
public class Songs
{
    // THIS PROPERTY MUST MATCH THE SongID COLUMN IN THE Songs TABLE IN Songs.sql.
    // THE [Key] LABEL TELLS EF "THIS IS THE MAIN ID (PRIMARY KEY)" – WITHOUT IT YOU GET PRIMARY KEY ERRORS.
    [Key]
    public int SongID { get; set; }

    // THIS MUST MATCH THE Title COLUMN IN THE Songs TABLE (NAME OF THE SONG).
    // IT MUST BE STRING (NOT string[]) BECAUSE THE SQL TYPE IS VARCHAR, A SINGLE TEXT VALUE.
    public string Title { get; set; } = string.Empty;

    // THIS MUST MATCH THE Artist COLUMN IN THE Songs TABLE (WHO PRESENTS THE SONG).
    // AGAIN, USE string, NOT string[] – THE CS0029 ERROR YOU SAW ("CANNOT CONVERT string TO string[]")
    // WAS CAUSED BY USING AN ARRAY TYPE WHERE ONLY A SINGLE STRING WAS NEEDED.
    public string Artist { get; set; } = string.Empty;

    // THIS MUST MATCH THE Album COLUMN IN THE Songs TABLE (THE ALBUM THE SONG IS ON).
}

