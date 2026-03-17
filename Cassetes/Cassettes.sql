DROP TABLE IF EXISTS Cassettes;

CREATE TABLE Cassettes (
    CassetteID INTEGER PRIMARY KEY,
    Title VARCHAR(50),
    Artist VARCHAR(50),
    Year INTEGER,
    Genre VARCHAR(30)
);

INSERT INTO Cassettes (Title, Artist, Year, Genre) VALUES
    ('Appetite for Destruction', 'Guns N'' Roses', 1987, 'Rock'),
    ('Hysteria', 'Def Leppard', 1987, 'Rock'),
    ('Master of Puppets', 'Metallica', 1986, 'Metal'),
    ('Licensed to Ill', 'Beastie Boys', 1986, 'Hip-Hop'),
    ('So', 'Peter Gabriel', 1986, 'Pop'),
    ('Control', 'Janet Jackson', 1986, 'Pop'),
    ('The Queen Is Dead', 'The Smiths', 1986, 'Alternative'),
    ('True Blue', 'Madonna', 1986, 'Pop'),
    ('Graceland', 'Paul Simon', 1986, 'World'),
    ('Slippery When Wet', 'Bon Jovi', 1986, 'Rock');