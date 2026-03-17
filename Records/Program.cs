// These lines let us use the Record entity class and Entity Framework Core.
// The first time you write this file, just remember:
// - this using line must match the namespace at the top of RecordsContext.cs and RecordsEntities.cs.
// - if these three do not match, the files will not work together.
using RecordsDetails;
using Microsoft.EntityFrameworkCore;

// This is the file name of the SQLite database.
// This text must match the real database file name on disk (for example Records.db).
// If the text here does not match the real file name, the program will not find the database.
string databasePath = "Records.db";

// This builds the rules for how to connect to the SQLite database.
// Here "RecordsDatabase" must be spelt the same as the context class name in RecordsContext.cs.
// If you create this file first, just pick a clear name (like RecordsDatabase) and then use
// the same name when you later create the context class file.
var options = new DbContextOptionsBuilder<RecordsDatabase>()
    // "Data Source" must point to the same Records.db file named above.
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// This actually makes the database context object we talk to.
// Again, "RecordsDatabase" must match the class name in RecordsContext.cs or this will not work.
using var db = new RecordsDatabase(options);

// This gets all rows from the main Records table and puts them into a list in memory.
// This pattern is the same as in the other projects:
// - The generic type (here <Record>) is the ENTITY TYPE that maps to one row in the table defined in Records.sql.
// - The variable name that ends with "List" (here recordsList) is a LOCAL VARIABLE holding many records.
// - The part after "db." (here db.Records) is the DbSet property on the context that points at the Records table.
// You can read this line as: "make a list of Record objects by reading all rows from the Records table in Records.sql".
List<Records> recordsList = db.Records.ToList();

// This checks if the list called "recordsList" above has anything in it.
// The name "recordsList" here is the same list created on the line: List<Record> recordsList = db.Records.ToList().
// A common mistake is to accidentally write the TYPE name (Record) here instead of the LIST name (recordsList).
if (recordsList.Count == 0)
{
    // This shows a message if nothing came back, which may mean the table or data is missing.
    Console.WriteLine("No records found. Please make sure Records.db exists and has an Records table.");
}
else
{
    // This goes through each item in the "recordsList" list.
    // The word "recordsList" here is again the same list made earlier: List<Record> recordsList = db.Records.ToList().
    // "Record" with a capital R is the ENTITY TYPE (the shape of one record, defined in RecordsEntities.cs).
    // "record" with a small r is a LOCAL VARIABLE name we chose for one record while we loop.
    // You can read this line as: for each record (record) in the list of records (recordsList).
    foreach (Records records in recordsList)
    {
        // This shows details for one record on the screen.
        // Your Records table in Records.sql has 5 columns: RecordID, Title, Artist, Year, Label.
        // You do NOT have to show all 5 here – you can pick which ones you want to print.
        // At the moment we are only printing 3: the ID, the title and the year.
        //
        // The bits like ":", " - ", ", " and the brackets are LITERALS:
        // these are fixed bits of text that are always the same.
        // The parts like record.RecordID, record.Title and record.Year are VALUES:
        // these come from the database and change for each record.
        //
        // Rule of thumb (and past mistakes to avoid):
        // - use literals for fixed words/symbols that never change,
        // - use properties (like record.Title) for data that comes from the table,
        // - make sure these property names match the column names in Records.sql
        //   (here: RecordID ↔ record.RecordID, Title ↔ record.Title, Year ↔ record.Year).
        Console.WriteLine($"{records.RecordID}: {records.Title} ({records.Year})");
    }
}

// This waits for a key press so the window stays open until you press a key.
Console.ReadKey();
