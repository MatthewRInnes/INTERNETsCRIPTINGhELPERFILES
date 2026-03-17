// This line lets us use Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// This namespace must match the namespace used in the Albums entity class so they live in the same "folder" in code.
// A common mistake is to leave an old name here when copying code from another project (for example CdsDetails).
namespace RecordsDetails;

// This class name is used in Program.cs when we create the database connection, so the names must be the same.
// If Program.cs says RecordsDatabase but this class had a different name, the app would not build.
public class RecordsDatabase : DbContext
{
    // This takes the options that say how to connect to the Records database and passes them to the base class.
    public RecordsDatabase(DbContextOptions<RecordsDatabase> options) : base(options)
    {
        // no extra code is needed here for now
    }

    // The generic type here (Record) must match the ENTITY CLASS name in RecordsEntities.cs.
    // The property name "Records" is the DbSet on the context and should match the table name in Records.sql.
        // The error you saw ("The type or namespace name 'Records' could not be found") happened
    // because there was no class called Records – only the DbSet line used that name.
    // By using DbSet<Record> instead, we line this up with the actual entity class.
    public DbSet<Records> Records { get; set; } = null!;
}

