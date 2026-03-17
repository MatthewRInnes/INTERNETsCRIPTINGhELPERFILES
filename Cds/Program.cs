// These lines let us use the CD classes and Entity Framework Core.
// The name "FilmDetails" must be the same as the namespace in CdsContext.cs and CdsEntities.cs.
using CdsDetails;
using Microsoft.EntityFrameworkCore;

// This is the file name of the SQLite database.
// This text must match the real database file name on disk (for example Cds.db).
string databasePath = "Cds.db";

// This builds the rules for how to connect to the SQLite database.
// The word "FilmsDatabase" must be spelt the same as the class name in CdsContext.cs.
var options = new DbContextOptionsBuilder<CdsDatabase>()
    // "Data Source" must point to the same Cds.db file named above.
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// This actually makes the database object we talk to.
// Again, "FilmsDatabase" must match the class name in CdsContext.cs or this will not work.
using var db = new CdsDatabase(options);

// This gets all rows from the CDs table using the Cds DbSet in CdsContext.cs.
// The word "Cds" here must match the class name in CdsEntities.cs, and "Cds" must match the DbSet name in CdsContext.cs.
List<Cds> cdsList = db.Cds.ToList();

// This checks if the list called "cdsList" above has anything in it.
// The name "cdsList" here is the same list created on the line: List<Cds> cdsList = db.Cds.ToList();
if (cdsList.Count == 0)
{
    // This shows a message if nothing came back, which may mean the table or data is missing.
    Console.WriteLine("No CDs found. Please make sure Cds.db exists and has a CDs table.");
}
else
{
    // This goes through each item in the "cdsList" list.
    // The word "cdsList" here is again the same list made earlier: List<Cds> cdsList = db.Cds.ToList();
    // "Cds" with a capital C is the type (the shape of one CD record, defined in CdsEntities.cs).
    // "cd" with a small c is a local variable name we chose for one CD while we loop.
    // You can think of it as: for each CD (cd) in the list of CDs (cdsList).
    foreach (Cds cd in cdsList)
    {
        // This shows details for one CD on the screen.
        // Your CDs table in Cds.sql has 5 columns: CDID, Title, Artist, Year, Genre.
        // You do NOT have to show all 5 here – you can pick which ones you want to print.
        // At the moment we are only printing 3: the ID, the title and the year.
        //
        // The bits like ":", " - ", ", " and the brackets are LITERALS:
        // these are fixed bits of text that are always the same.
        // The parts like cd.CDID, cd.Title and cd.Year are VALUES:
        // these come from the database and change for each CD.
        //
        // Rule of thumb:
        // - use literals for fixed words/symbols that never change,
        // - use properties (like cd.Title) for data that comes from the table.
        // Here we are printing 3 values: the CDID, the Title and the Year.
        // CDID, Title and Year must match the property names in the Cds class,
        // and those property names should match the column names in the CDs table (CDID, Title, Year) in Cds.sql.
        Console.WriteLine($"{cd.CDID}: {cd.Title} ({cd.Year})");
    }
}

// This waits for a key press so the window stays open until you press a key.
Console.ReadKey();
