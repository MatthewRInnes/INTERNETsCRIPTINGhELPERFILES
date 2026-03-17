// These lines let us use the Vinyls classes and Entity Framework Core.
// Lesson: this namespace name ("VinylsDetails") must match the one at the top of VinylsEntities.cs and VinylsContext.cs.
// In earlier code I left old names like CdsDetails here, which stopped the pieces talking to each other.
using VinylsDetails;
using Microsoft.EntityFrameworkCore;

// This is the file name of the SQLite database.
// This text must match the real database file name on disk (for example Vinyls.db).
// If the text here does not match the real file name, the program will not find the database.
string databasePath = "Vinyls.db";

// This builds the rules for how to connect to the SQLite database.
// "VinylsDatabase" here must be spelt the same as the context class name in VinylsContext.cs.
// A past mistake was to have one name in Program.cs and a different name in the context file, which causes build errors.
var options = new DbContextOptionsBuilder<VinylsDatabase>()
    // "Data Source" must point to the same Vinyls.db file named above.
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// This actually makes the database object we talk to.
// Again, "VinylsDatabase" must match the class name in VinylsContext.cs or this will not work.
using var db = new VinylsDatabase(options);

// This gets all rows from the main table and puts them into a list in memory.
// Here is how each name works (this pattern is the same in your other projects):
// - "Vinyls" with a capital V is the ENTITY TYPE (the C# class that matches one row in the table).
// - "vinylsList" (small v, ends with List) is a LOCAL VARIABLE holding many records in a list.
// - "db.Vinyls" is the DbSet property on the context, which points at the table in the database.
// You can read this line as: "make a list of Vinyls objects by reading all rows from the Vinyls table".
List<Vinyls> vinylsList = db.Vinyls.ToList();

// This checks if the list called "vinylsList" above has anything in it.
// The name "vinylsList" here is the same list created on the line: List<Vinyls> vinylsList = db.Vinyls.ToList().
// A common mistake is to accidentally write the type name (Vinyls) here instead of the list name (vinylsList).
if (vinylsList.Count == 0)
{
    // This shows a message if nothing came back, which may mean the table or data is missing.
    Console.WriteLine("No Vinyls found. Please make sure Vinyls.db exists and has a Vinyls table.");
}
else
{
    // This goes through each item in the "vinylsList" list.
    // The word "vinylsList" here is again the same list made earlier: List<Vinyls> vinylsList = db.Vinyls.ToList().
    // "Vinyls" with a capital V is the TYPE (the shape of one vinyl record, defined in VinylsEntities.cs).
    // "vinyl" with a small v is a LOCAL VARIABLE name we chose for one vinyl while we loop.
    // Earlier versions used the type name again here by mistake, which confused C#.
    // You can read this line as: for each vinyl (vinyl) in the list of vinyls (vinylsList).
    foreach (Vinyls vinyl in vinylsList)
    {
        // This shows details for one vinyl on the screen.
        // Your Vinyls table in Vinyls.sql has 5 columns: VinylID, Title, Artist, Year, Genre.
        // You do NOT have to show all 5 here – you can pick which ones you want to print.
        // At the moment we are only printing 3: the ID, the title and the year.
        //
        // The bits like ":", " - ", ", " and the brackets are LITERALS:
        // these are fixed bits of text that are always the same.
        // The parts like vinyl.VinylID, vinyl.Title and vinyl.Year are VALUES:
        // these come from the database and change for each vinyl.
        //
        // Rule of thumb (and past mistakes to avoid):
        // - use literals for fixed words/symbols that never change,
        // - use properties (like vinyl.Title) for data that comes from the table,
        // - make sure these property names match the column names in Vinyls.sql
        //   (here: VinylID ↔ vinyl.VinylID, Title ↔ vinyl.Title, Year ↔ vinyl.Year).
        // It is OK that the table is called "Vinyls" (plural) and the class is also called "Vinyls":
        // - the table name "Vinyls" comes from the CREATE TABLE Vinyls line in Vinyls.sql,
        // - the class name "Vinyls" and the DbSet name Vinyls come from your C# code,
        // - what really matters is that VinylID, Title and Year line up between the table and the class.
        Console.WriteLine($"{vinyl.VinylID}: {vinyl.Title} ({vinyl.Year})");
    }
}

// This waits for a key press so the window stays open until you press a key.
Console.ReadKey();
