// These lines let us use the Artist entity class and Entity Framework Core.
// The first time you write THIS FILE, remember to check for these common ERRORS:
// - this using line must match the namespace at the top of artistsContext.cs and artistsEntities.cs.
// - if these three do not match, the files will not work together (you get a CS0246 ERROR about missing types).
using artistsDetails;
using Microsoft.EntityFrameworkCore;

// This is the file name of the SQLite database.
// This text must match the real database file name on disk (for example artists.db).
// If the text here does not match the real file name, the program will not find the database (RUNTIME ERROR).
string databasePath = "artists.db";

// This builds the rules for how to connect to the SQLite database.
// Here "artistsDatabase" must be spelt the same as the context class name in artistsContext.cs.
// If you create THIS FILE first, just pick a clear name (like artistsDatabase) and then use
// the same name when you later create the context class file to avoid a CS0246 ERROR.
var options = new DbContextOptionsBuilder<artistsDatabase>()
    // "Data Source" must point to the same Records.db file named above.
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// This actually makes the database context object we talk to.
// Again, "artistsDatabase" must match the class name in artistsContext.cs or this will not work.
using var db = new artistsDatabase(options);

// This gets all rows from the main artistsTable table and puts them into a list in memory.
// This pattern is the same as in the other projects:
// - The generic type (here <Artist>) is the ENTITY TYPE that maps to one row in the table defined in artists.sql.
// - The variable name that ends with "List" (here artistsList) is a LOCAL VARIABLE holding many records.
// - The part after "db." (here db.artists) is the DbSet property on the context that points at the artistsTable table.
// One of your earlier ERRORS ("The type or namespace name 'Artists' could not be found") came from
// using a type name Artists here that did not match the class name in artistsEntities.cs.
// The new RUNTIME ERROR you just saw ("no such table: artists") happened because EF guessed the table name "artists"
// from this DbSet, but the real SQL table is called "artistsTable". We fixed that by adding [Table("artistsTable")]
// above the Artist class in artistsEntities.cs so EF knows to use the artistsTable table.
// You can read this line as: "make a list of Artist objects by reading all rows from the artistsTable in artists.sql".
List<Artist> artistsList = db.artists.ToList();

// This checks if the list called "artistsList" above has anything in it.
// The name "artistsList" here is the same list created on the line: List<Artist> artistsList = db.artists.ToList().
// A common mistake (ERROR) is to accidentally write the TYPE name (Artist) here instead of the LIST name (artistsList).
if (artistsList.Count == 0)
{
    // This shows a message if nothing came back, which may mean the table or data is missing.
    Console.WriteLine("No artists found. Please make sure artists.db exists and has an artists table.");
}
else
{
    // This goes through each item in the "artistsList" list.
    // The word "artistsList" here is again the same list made earlier: List<Artist> artistsList = db.artists.ToList().
    // "Artist" with a capital A is the ENTITY TYPE (the shape of one artist, defined in artistsEntities.cs).
    // "artist" with a small a is a LOCAL VARIABLE name we chose for one artist while we loop.
    // Earlier you saw an ERROR CS0030 involving "Artists" and "artistsDetails.artists" because the type names
    // did not line up – keeping "Artist" as the class and "artist" as the loop variable avoids that confusion.
    // You can read this line as: for each artist (artist) in the list of artists (artistsList).
    foreach (Artist artist in artistsList)
    {
        // This shows details for one artist on the screen.
        // Your artists table in artists.sql has 5 columns: ArtistID, Name, Country, DebutYear, Genre.
        // You do NOT have to show all 5 here – you can pick which ones you want to print.
        // At the moment we are only printing 3: the ID, the name and the debut year.
        //
        // The bits like ":", " - ", ", " and the brackets are LITERALS:
        // these are fixed bits of text that are always the same.
        // The parts like artist.ArtistID, artist.Name and artist.DebutYear are VALUES:
        // these come from the database and change for each artist.
        //
        // Rule of thumb (and past ERRORS to avoid):
        // - use literals for fixed words/symbols that never change,
        // - use properties (like artist.Name) for data that comes from the table,
        // - make sure these property names match the column names in artists.sql
        //   (here: ArtistID ↔ artist.ArtistID, Name ↔ artist.Name, DebutYear ↔ artist.DebutYear).
        Console.WriteLine($"{artist.ArtistID}: {artist.Name} ({artist.DebutYear})");
    }
}

// This waits for a key press so the window stays open until you press a key.
Console.ReadKey();
