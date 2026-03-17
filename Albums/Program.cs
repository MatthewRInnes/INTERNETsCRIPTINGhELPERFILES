// These lines let us use the Album entity class and Entity Framework Core.
// Lesson: this namespace name ("AlbumsDetails") must match the one at the top of the Albums context and entity files.
// In earlier code I left old names like VinylsDetails or CdsDetails here, which stopped the pieces talking to each other.
using AlbumsDetails;
using Microsoft.EntityFrameworkCore;

// This is the file name of the SQLite database.
// This text must match the real database file name on disk (for example Albums.db).
// If the text here does not match the real file name, the program will not find the database.
string databasePath = "Albums.db";

// This builds the rules for how to connect to the SQLite database.
// Here "AlbumsDatabase" must be spelt the same as the context class name in the Albums context file.
// A past mistake was to have one name in Program.cs and a different name in the context file, which causes build errors.
var options = new DbContextOptionsBuilder<AlbumsDatabase>()
    // "Data Source" must point to the same Albums.db file named above.
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// This actually makes the database context object we talk to.
// Again, "AlbumsDatabase" must match the class name in the Albums context file or this will not work.
using var db = new AlbumsDatabase(options);

// This gets all rows from the main Albums table and puts them into a list in memory.
// This pattern is the same as in the other projects:
// - The generic type (for example <Album>) is the ENTITY TYPE that maps to one row in the table.
// - The variable name that ends with "List" (for example albumsList) is a LOCAL VARIABLE holding many records.
// - The part after "db." (for example db.Albums) is the DbSet property on the context that points to the table.
// You can read this kind of line as: "make a list of Album objects by reading all rows from the Albums table".
List<Album> albumsList = db.Albums.ToList();

// This checks if the list called "albumsList" above has anything in it.
// The name "albumsList" here is the same list created on the line: List<Album> albumsList = db.Albums.ToList().
// A common mistake is to accidentally write the type name (Album) here instead of the list name (albumsList).
if (albumsList.Count == 0)
{
    // This shows a message if nothing came back, which may mean the table or data is missing.
    Console.WriteLine("No albums found. Please make sure Albums.db exists and has an Albums table.");
}
else
{
    // This goes through each item in the "albumsList" list.
    // The word "albumsList" here is again the same list made earlier: List<Album> albumsList = db.Albums.ToList().
    // "Album" with a capital A is the ENTITY TYPE (the shape of one album record, defined in AlbumsEntities.cs).
    // "album" with a small a is a LOCAL VARIABLE name we chose for one album while we loop.
    // You can read this line as: for each album (album) in the list of albums (albumsList).
    foreach (Album album in albumsList)
    {
        // This shows details for one album on the screen.
        // Your Albums table in Albums.sql has 5 columns: AlbumID, Title, Artist, Year, Genre.
        // You do NOT have to show all 5 here – you can pick which ones you want to print.
        // At the moment we are only printing 3: the ID, the title and the year.
        //
        // The bits like ":", " - ", ", " and the brackets are LITERALS:
        // these are fixed bits of text that are always the same.
        // The parts like album.AlbumID, album.Title and album.Year are VALUES:
        // these come from the database and change for each album.
        //
        // Rule of thumb (and past mistakes to avoid):
        // - use literals for fixed words/symbols that never change,
        // - use properties (like album.Title) for data that comes from the table,
        // - make sure these property names match the column names in Albums.sql
        //   (here: AlbumID ↔ album.AlbumID, Title ↔ album.Title, Year ↔ album.Year).
        Console.WriteLine($"{album.AlbumID}: {album.Title} ({album.Year})");
    }
}

// This waits for a key press so the window stays open until you press a key.
Console.ReadKey();
