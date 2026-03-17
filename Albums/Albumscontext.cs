// This line lets us use Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// This namespace must match the namespace used in the Albums entity class so they live in the same "folder" in code.
// A common mistake is to leave an old name here when copying code from another project (for example CdsDetails).
namespace AlbumsDetails;

// This class name is used in Program.cs when we create the database connection, so the names must be the same.
// If Program.cs says AlbumsDatabase but this class had a different name, the app would not build.
public class AlbumsDatabase : DbContext
{
    // This takes the options that say how to connect to the Albums database and passes them to the base class.
    public AlbumsDatabase(DbContextOptions<AlbumsDatabase> options) : base(options)
    {
        // no extra code is needed here for now
    }

    // The generic type here (Album) must match the ENTITY CLASS name in AlbumsEntities.cs.
    // The property name "Albums" is the DbSet on the context and should match the table name in Albums.sql.
    // The error you saw ("The type or namespace name 'Albums' could not be found") happened
    // because there was no class called Albums – only the DbSet line used that name.
    // By using DbSet<Album> instead, we line this up with the actual entity class.
    public DbSet<Album> Albums { get; set; } = null!;
}

