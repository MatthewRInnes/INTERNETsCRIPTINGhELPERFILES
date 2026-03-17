// This line lets us use Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// This name must match the namespace used in the CD entity class so they live in the same "folder" in code.
namespace CdsDetails;

// This class name is used in Program.cs when we create the database connection, so the names must be the same.
public class CdsDatabase : DbContext
{
    // This takes the options that say how to connect to the CDs database and passes them to the base class.
    public CdsDatabase(DbContextOptions<CdsDatabase> options) : base(options)
    {
        // no extra code is needed here for now
    }

    // The word "Film" here must match the class name in CdsEntities.cs, and "Films" is used in Program.cs.
    // This should also match the name of the CDs table in the database (or be mapped to it) so the data lines up.
    public DbSet<Cds> Cds { get; set; } = null!;
}

