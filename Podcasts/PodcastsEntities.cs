// This using line lets us add simple "labels" (attributes) like [Key] and [Table] to our properties/classes.
// We need [Key] below so Entity Framework knows which field is the main ID,
// and [Table] so it knows which SQL table name to use.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// THIS NAMESPACE NAME MUST MATCH THE ONE USED IN PodcastsContext.cs AND Program.cs.
// BIG ERROR TO AVOID: if these three do not match, C# gives you CS0246 (TYPE NOT FOUND).
namespace PodcastsDetails;

// THIS CLASS REPRESENTS ONE ROW IN THE Podcasts TABLE IN Podcasts.sql.
// VERY IMPORTANT: THE TABLE NAME IN Podcasts.sql IS "Podcasts" (CREATE TABLE Podcasts ...),
// SO THE [Table] ATTRIBUTE HERE MUST ALSO SAY "Podcasts" OR YOU GET RUNTIME ERROR: "NO SUCH TABLE".
[Table("Podcasts")]
// CLASS NAME MUST MATCH WHAT YOU USE IN THE CONTEXT AND Program.cs (HERE WE USE "Podcasts" EVERYWHERE).
// STYLE RULE: IN C# CLASS NAMES SHOULD START WITH A CAPITAL LETTER (PASCALCASE) LIKE "Podcasts".
public class Podcasts
{
    // THIS PROPERTY MUST MATCH THE PodcastID COLUMN IN THE Podcasts TABLE IN Podcasts.sql.
    // THE [Key] LABEL TELLS EF "THIS IS THE MAIN ID (PRIMARY KEY)" – WITHOUT IT YOU GET PRIMARY KEY ERRORS.
    [Key]
    public int PodcastID { get; set; }

    // THIS MUST MATCH THE Title COLUMN IN THE Podcasts TABLE (NAME OF THE PODCAST).
    // IT MUST BE STRING (NOT string[]) BECAUSE THE SQL TYPE IS VARCHAR, A SINGLE TEXT VALUE.
    public string Title { get; set; } = string.Empty;

    // THIS MUST MATCH THE Host COLUMN IN THE Podcasts TABLE (WHO PRESENTS THE PODCAST).
    // AGAIN, USE string, NOT string[] – THE CS0029 ERROR YOU SAW ("CANNOT CONVERT string TO string[]")
    // WAS CAUSED BY USING AN ARRAY TYPE WHERE ONLY A SINGLE STRING WAS NEEDED.
    public string Host { get; set; } = string.Empty;

    // THIS MUST MATCH THE Episodes COLUMN IN THE Podcasts TABLE (NUMBER OF EPISODES).
    public int Episodes { get; set; }

    // THIS MUST MATCH THE Category COLUMN IN THE Podcasts TABLE (THE TYPE OF PODCAST, LIKE "SPORT" OR "SCIENCE").
    // AGAIN, KEEP THIS AS string TO MATCH THE VARCHAR(50) TYPE IN SQL.
    public string Category { get; set; } = string.Empty;
}

