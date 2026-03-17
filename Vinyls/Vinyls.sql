-- This script creates and fills the Vinyls table for the Vinyls app.
-- Important matching rules (these are places where mistakes often happen):
-- - The table name "Vinyls" must match the DbSet name Vinyls in VinylsContext.cs.
-- - The column names VinylID, Title, Artist, Year, Genre should match the property
--   names VinylID, Title, Artist, Year, Genre in the Vinyls class in VinylsEntities.cs.
-- If these names do not match, Entity Framework will not line the data up correctly.

DROP TABLE IF EXISTS Vinyls;

CREATE TABLE Vinyls (
    VinylID INTEGER PRIMARY KEY,
    Title VARCHAR(50),
    Artist VARCHAR(50),
    Year INTEGER,
    Genre VARCHAR(30)
);

INSERT INTO Vinyls (Title, Artist, Year, Genre) VALUES
    ('Dark Side of the Moon', 'Pink Floyd', 1973, 'Rock'),
    ('Rumours', 'Fleetwood Mac', 1977, 'Rock'),
    ('Thriller', 'Michael Jackson', 1982, 'Pop'),
    ('Back in Black', 'AC/DC', 1980, 'Rock'),
    ('Nevermind', 'Nirvana', 1991, 'Grunge'),
    ('Abbey Road', 'The Beatles', 1969, 'Rock'),
    ('Purple Rain', 'Prince', 1984, 'Pop'),
    ('The Wall', 'Pink Floyd', 1979, 'Rock'),
    ('Born to Run', 'Bruce Springsteen', 1975, 'Rock'),
    ('Hotel California', 'Eagles', 1976, 'Rock');