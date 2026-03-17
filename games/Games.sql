DROP TABLE IF EXISTS Games;

CREATE TABLE Games (
    GameID INTEGER PRIMARY KEY,
    Title VARCHAR(100),
    Platform VARCHAR(50),
    Year INTEGER,
    Genre VARCHAR(50)
);

INSERT INTO Games (Title, Platform, Year, Genre) VALUES
    ('The Legend of Zelda', 'Nintendo', 1986, 'Action-Adventure'),
    ('Minecraft', 'PC', 2011, 'Sandbox'),
    ('Halo: Combat Evolved', 'Xbox', 2001, 'Shooter'),
    ('Super Mario 64', 'Nintendo 64', 1996, 'Platformer'),
    ('Final Fantasy VII', 'PlayStation', 1997, 'RPG'),
    ('Grand Theft Auto V', 'Multi-Platform', 2013, 'Action'),
    ('The Witcher 3', 'Multi-Platform', 2015, 'RPG'),
    ('Pokémon Red', 'Game Boy', 1996, 'RPG'),
    ('Street Fighter II', 'SNES', 1991, 'Fighting'),
    ('Sonic the Hedgehog', 'Sega Genesis', 1991, 'Platformer');