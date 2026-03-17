DROP TABLE IF EXISTS artistsTable;

CREATE TABLE artistsTable (
    ArtistID INTEGER PRIMARY KEY,
    Name VARCHAR(100),
    Country VARCHAR(50),
    DebutYear INTEGER,
    Genre VARCHAR(50)
);

INSERT INTO artistsTable (Name, Country, DebutYear, Genre) VALUES
    ('The Beatles', 'UK', 1960, 'Rock'),
    ('Beyoncé', 'USA', 1997, 'R&B'),
    ('Bob Marley', 'Jamaica', 1963, 'Reggae'),
    ('Taylor Swift', 'USA', 2006, 'Pop'),
    ('Miles Davis', 'USA', 1944, 'Jazz'),
    ('Daft Punk', 'France', 1993, 'Electronic'),
    ('Johnny Cash', 'USA', 1954, 'Country'),
    ('Nina Simone', 'USA', 1954, 'Jazz'),
    ('U2', 'Ireland', 1976, 'Rock'),
    ('Shakira', 'Colombia', 1990, 'Latin Pop');