DROP TABLE IF EXISTS CDs;

CREATE TABLE CDs (
    CDID INTEGER PRIMARY KEY,
    Title VARCHAR(50),
    Artist VARCHAR(50),
    Year INTEGER,
    Genre VARCHAR(30)
);

INSERT INTO CDs (Title, Artist, Year, Genre) VALUES
    ('21', 'Adele', 2011, 'Pop'),
    ('The Eminem Show', 'Eminem', 2002, 'Hip-Hop'),
    ('Come Away With Me', 'Norah Jones', 2002, 'Jazz'),
    ('American Idiot', 'Green Day', 2004, 'Punk'),
    ('Confessions', 'Usher', 2004, 'R&B'),
    ('Back to Black', 'Amy Winehouse', 2006, 'Soul'),
    ('FutureSex/LoveSounds', 'Justin Timberlake', 2006, 'Pop'),
    ('Sam''s Town', 'The Killers', 2006, 'Rock'),
    ('Eyes Open', 'Snow Patrol', 2006, 'Alternative'),
    ('Take Care', 'Drake', 2011, 'Hip-Hop');