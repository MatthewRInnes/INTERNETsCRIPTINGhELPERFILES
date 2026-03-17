// This line lets us use Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// This namespace must match the namespace used in the artists entity class so they live in the same "folder" in code.
// A common mistake (ERROR) is to leave an old name here when copying code from another project (for example CdsDetails).
namespace PodcastsDetails;

// This class name is used in Program.cs when we create the database connection, so the names must be the same.
// If Program.cs said a different context name than PodcastsDatabase, you would get a build ERROR.
public class PodcastsDatabase : DbContext
{
    // This takes the options that say how to connect to the artists database and passes them to the base class.
    public PodcastsDatabase(DbContextOptions<PodcastsDatabase> options) : base(options)
    {
        // no extra code is needed here for now
    }

    // The generic type here (Artist) must match the ENTITY CLASS name in artistsEntities.cs.
    // The property name "artists" is the DbSet on the context and should match the table name in artists.sql (artistsTable).
    // Earlier ERRORS in other projects came from using a type name here that did not exist.
    // By using DbSet<Artist> and property name artists, we line this up with the actual entity class and SQL table.
    public DbSet<Podcasts> Podcasts { get; set; } = null!;
}

