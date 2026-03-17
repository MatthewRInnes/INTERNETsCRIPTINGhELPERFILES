DROP TABLE IF EXISTS Albums;

CREATE TABLE Albums (
    AlbumID INTEGER PRIMARY KEY,
    Title VARCHAR(50),
    Artist VARCHAR(50),
    Year INTEGER,
    Genre VARCHAR(30)
);

INSERT INTO Albums (Title, Artist, Year, Genre) VALUES
    ('Folklore', 'Taylor Swift', 2020, 'Indie Folk'),
    ('After Hours', 'The Weeknd', 2020, 'R&B'),
    ('Future Nostalgia', 'Dua Lipa', 2020, 'Pop'),
    ('Shoot for the Stars', 'Pop Smoke', 2020, 'Hip-Hop'),
    ('Evermore', 'Taylor Swift', 2020, 'Alternative'),
    ('Positions', 'Ariana Grande', 2020, 'Pop'),
    ('Whole Lotta Red', 'Playboi Carti', 2020, 'Rap'),
    ('Plastic Hearts', 'Miley Cyrus', 2020, 'Rock'),
    ('Fine Line', 'Harry Styles', 2019, 'Pop'),
    ('Chromatica', 'Lady Gaga', 2020, 'Dance');