// These lines let us use the Artist entity class and Entity Framework Core.
// The first time you write THIS FILE, remember to check for these common ERRORS:
// - this using line must match the namespace at the top of artistsContext.cs and artistsEntities.cs.
// - if these three do not match, the files will not work together (you get a CS0246 ERROR about missing types).
using PodcastsDetails;
using Microsoft.EntityFrameworkCore;

// This is the file name of the SQLite database.
// This text must match the real database file name on disk (for example artists.db).
// If the text here does not match the real file name, the program will not find the database (RUNTIME ERROR).
string databasePath = "Podcasts.db";

// This builds the rules for how to connect to the SQLite database.
// Here "PodcastsDatabase" must be spelt the same as the context class name in PodcastsContext.cs.
// If you create THIS FILE first, just pick a clear name (like PodcastsDatabase) and then use
// the same name when you later create the context class file to avoid a CS0246 ERROR.
var options = new DbContextOptionsBuilder<PodcastsDatabase>()
    // "Data Source" must point to the same Podcasts.db file named above.
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// This actually makes the database context object we talk to.
// Again, "PodcastsDatabase" must match the class name in PodcastsContext.cs or this will not work.
using var db = new PodcastsDatabase(options);

// This gets all rows from the main PodcastsTable table and puts them into a list in memory.
// This pattern is the same as in the other projects:
// - The generic type (here <Podcasts>) is the ENTITY TYPE that maps to one row in the table defined in Podcasts.sql.
// - The variable name that ends with "List" (here podcastsList) is a LOCAL VARIABLE holding many records.
// - The part after "db." (here db.Podcasts) is the DbSet property on the context that points at the PodcastsTable table.
// One of your earlier ERRORS ("The type or namespace name 'Artists' could not be found") came from
// using a type name Podcasts here that did not match the class name in PodcastsEntities.cs.
// The new RUNTIME ERROR you just saw ("no such table: Podcasts") happened because EF guessed the table name "Podcasts"
// from this DbSet, but the real SQL table is called "PodcastsTable". We fixed that by adding [Table("PodcastsTable")]
// above the Podcasts class in PodcastsEntities.cs so EF knows to use the PodcastsTable table.
// You can read this line as: "make a list of Podcasts objects by reading all rows from the PodcastsTable in Podcasts.sql".
List<Podcasts> podcastsList = db.Podcasts.ToList();

            // This checks if the list called "podcastsList" above has anything in it.
// The name "podcastsList" here is the same list created on the line: List<Podcasts> podcastsList = db.Podcasts.ToList().
// A common mistake (ERROR) is to accidentally write the TYPE name (Podcasts) here instead of the LIST name (podcastsList).
if (podcastsList.Count == 0)
{
    // This shows a message if nothing came back, which may mean the table or data is missing.
    Console.WriteLine("No podcasts found. Please make sure Podcasts.db exists and has a Podcasts table.");
}
else
{
    // This goes through each item in the "podcastsList" list.
    // The word "podcastsList" here is again the same list made earlier: List<Podcasts> podcastsList = db.Podcasts.ToList().
    // "Podcasts" with a capital P is the ENTITY TYPE (the shape of one podcast, defined in PodcastsEntities.cs).
    // "podcast" with a small p is a LOCAL VARIABLE name we chose for one podcast while we loop.
    // Earlier you saw an ERROR CS0030 involving "Podcasts" and "PodcastsDetails.Podcasts" because the type names
    // did not line up – keeping "Podcasts" as the class and "podcast" as the loop variable avoids that confusion.
    // You can read this line as: for each podcast (podcast) in the list of podcasts (podcastsList).
    foreach (Podcasts podcast in podcastsList)
    {
        // This shows details for one podcast on the screen.
        // Your Podcasts table in Podcasts.sql has 5 columns: PodcastID, Title, Host, Episodes, Category.
        // You do NOT have to show all 5 here – you can pick which ones you want to print.
        // At the moment we are only printing 3: the ID, the name and the debut year.
        //
        // The bits like ":", " - ", ", " and the brackets are LITERALS:
        // these are fixed bits of text that are always the same.
        // The parts like podcast.PodcastID, podcast.Title and podcast.Episodes are VALUES:
        // these come from the database and change for each podcast.
        //
        // Rule of thumb (and past ERRORS to avoid):
        // - use literals for fixed words/symbols that never change,
        // - use properties (like podcast.Title) for data that comes from the table,
        // - make sure these property names match the column names in Podcasts.sql
        //   (here: PodcastID ↔ podcast.PodcastID, Title ↔ podcast.Title, Episodes ↔ podcast.Episodes, Category ↔ podcast.Category).
        Console.WriteLine($"{podcast.PodcastID}: {podcast.Title} ({podcast.Episodes})");
    }
}

// This waits for a key press so the window stays open until you press a key.
Console.ReadKey();
