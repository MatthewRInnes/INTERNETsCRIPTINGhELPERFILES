// This line lets us use Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// This namespace must match the namespace used in the Vinyls entity class so they live in the same "folder" in code.
// A common mistake is to leave an old name here when copying code from another project (for example CdsDetails).
namespace VinylsDetails;

// This class name is used in Program.cs when we create the database connection, so the names must be the same.
// If Program.cs says VinylsDatabase but this class had a different name, the app would not build.
public class VinylsDatabase : DbContext
{
    // This takes the options that say how to connect to the Vinyls database and passes them to the base class.
    public VinylsDatabase(DbContextOptions<VinylsDatabase> options) : base(options)
    {
        // no extra code is needed here for now
    }

    // The word "Vinyls" here must match the class name in VinylsEntities.cs, and "Vinyls" is used in Program.cs.
    // This also connects to the Vinyls table in the database so the data lines up.
    // Earlier versions of this code still talked about CDs and Films, which would be very confusing here.
    public DbSet<Vinyls> Vinyls { get; set; } = null!;
}

