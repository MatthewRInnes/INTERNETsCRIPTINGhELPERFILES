// These lines let us use the Cassettes entity class and Entity Framework Core.
// Lesson: this namespace name ("CassettesDetails") must match the one at the top of the Cassettes context and entity files.
// In earlier code I left old names like VinylsDetails or CdsDetails here, which stopped the pieces talking to each other.
using CassettesDetails;
using Microsoft.EntityFrameworkCore;

// This is the file name of the SQLite database.
// This text must match the real database file name on disk (for example Cassettes.db).
// If the text here does not match the real file name, the program will not find the database.
string databasePath = "Cassettes.db";

// This builds the rules for how to connect to the SQLite database.
// Here "CassettesDatabase" must be spelt the same as the context class name in the Cassettes context file.
// A past mistake was to have one name in Program.cs and a different name in the context file, which causes build errors.
var options = new DbContextOptionsBuilder<CassettesDatabase>()
    // "Data Source" must point to the same Cassettes.db file named above.
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// This actually makes the database context object we talk to.
// Again, "CassettesDatabase" must match the class name in the Cassettes context file or this will not work.
using var db = new CassettesDatabase(options);

// This gets all rows from the main Cassettes table and puts them into a list in memory.
// This pattern is the same as in the other projects:
// - The generic type (for example <Cassettes>) is the ENTITY TYPE that maps to one row in the table.
// - The variable name that ends with "List" (for example cassettesList) is a LOCAL VARIABLE holding many records.
// - The part after "db." (for example db.Cassettes) is the DbSet property on the context that points to the table.
// You can read this kind of line as: "make a list of Cassettes objects by reading all rows from the Cassettes table".
List<Cassettes> cassettesList = db.Cassettes.ToList();

// This checks if the list called "cassettesList" above has anything in it.
// The name "cassettesList" here is the same list created on the line: List<Cassettes> cassettesList = db.Cassettes.ToList().
// A common mistake is to accidentally write the type name (Cassettes) here instead of the list name (cassettesList).
if (cassettesList.Count == 0)
{
    // This shows a message if nothing came back, which may mean the table or data is missing.
    Console.WriteLine("No Cassettes found. Please make sure Cassettes.db exists and has a Cassettes table.");
}
else
{
    // This goes through each item in the "cassettesList" list.
    // The word "cassettesList" here is again the same list made earlier: List<Cassettes> cassettesList = db.Cassettes.ToList().
    // "Cassettes" with a capital C is the ENTITY TYPE (the shape of one cassette record, defined in CassettesEntities.cs).
    // "cassette" with a small c is a LOCAL VARIABLE name we chose for one cassette while we loop.
    // You can read this line as: for each cassette (cassette) in the list of cassettes (cassettesList).
    foreach (Cassettes cassette in cassettesList)
    {
        // This shows details for one cassette on the screen.
        // Your Cassettes table in Cassettes.sql will have columns like CassetteID, Title, Artist, Year, Genre.
        // You do NOT have to show all of them here – you can pick which ones you want to print.
        // At the moment we are only printing 3: the ID, the title and the year.
        //
        // The bits like ":", " - ", ", " and the brackets are LITERALS:
        // these are fixed bits of text that are always the same.
        // The parts like cassette.CassetteID, cassette.Title and cassette.Year are VALUES:
        // these come from the database and change for each cassette.
        //
        // Rule of thumb (and past mistakes to avoid):
        // - use literals for fixed words/symbols that never change,
        // - use properties (like cassette.Title) for data that comes from the table,
        // - make sure these property names match the column names in Cassettes.sql
        //   (for example: CassetteID ↔ cassette.CassetteID, Title ↔ cassette.Title, Year ↔ cassette.Year).
        Console.WriteLine($"{cassette.CassetteID}: {cassette.Title} ({cassette.Year})");
    }
}

// This waits for a key press so the window stays open until you press a key.
Console.ReadKey();
