// This using line lets us add simple "labels" (attributes) like [Key] and [Table] to our properties/classes.
// We need [Key] below so Entity Framework knows which field is the main ID,
// and [Table] so it knows which SQL table name to use.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

                                                // THIS NAMESPACE NAME MUST MATCH THE ONE USED IN SongsContext.cs AND Program.cs.
// BIG ERROR TO AVOID: if these three do not match, C# gives you CS0246 (TYPE NOT FOUND).
namespace BooksDetails;

// THIS CLASS REPRESENTS ONE ROW IN THE Songs TABLE IN Songs.sql.
// VERY IMPORTANT: THE TABLE NAME IN Games.sql IS "Games" (CREATE TABLE Games ...),
// SO THE [Table] ATTRIBUTE HERE MUST ALSO SAY "Games" OR YOU GET RUNTIME ERROR: "NO SUCH TABLE".
[Table("Books")]
// CLASS NAME MUST MATCH WHAT YOU USE IN THE CONTEXT AND Program.cs (HERE WE USE "Songs" EVERYWHERE).
// STYLE RULE: IN C# CLASS NAMES SHOULD START WITH A CAPITAL LETTER (PASCALCASE) LIKE "Podcasts".
public class Books
{
    // THIS PROPERTY MUST MATCH THE SongID COLUMN IN THE Songs TABLE IN Songs.sql.
    // THE [Key] LABEL TELLS EF "THIS IS THE MAIN ID (PRIMARY KEY)" – WITHOUT IT YOU GET PRIMARY KEY ERRORS.
    [Key]
    public int BookID { get; set; }

    // THIS MUST MATCH THE Title COLUMN IN THE Songs TABLE (NAME OF THE SONG).
    // IT MUST BE STRING (NOT string[]) BECAUSE THE SQL TYPE IS VARCHAR, A SINGLE TEXT VALUE.
    public string Title { get; set; } = string.Empty;

    // THIS MUST MATCH THE Author COLUMN IN THE Books TABLE (THE AUTHOR OF THE BOOK).
    // IT MUST BE STRING (NOT string[]) BECAUSE THE SQL TYPE IS VARCHAR, A SINGLE TEXT VALUE.
    public string Author { get; set; } = string.Empty;

    // THIS MUST MATCH THE Year COLUMN IN THE Games TABLE (THE YEAR THE GAME WAS RELEASED).
    // AGAIN, USE string, NOT string[] – THE CS0029 ERROR YOU SAW ("CANNOT CONVERT string TO string[]")
    // WAS CAUSED BY USING AN ARRAY TYPE WHERE ONLY A SINGLE STRING WAS NEEDED.
    public string Genre { get; set; } = string.Empty;

    public int Year { get; set; }
}


