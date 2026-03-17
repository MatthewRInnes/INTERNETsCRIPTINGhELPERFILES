DROP TABLE IF EXISTS Songs;

CREATE TABLE Songs (
    SongID INTEGER PRIMARY KEY,
    Title VARCHAR(100),
    Artist VARCHAR(100),
    LengthSeconds INTEGER,
    Genre VARCHAR(50)
);

INSERT INTO Songs (Title, Artist, LengthSeconds, Genre) VALUES
    ('Imagine', 'John Lennon', 183, 'Rock'),
    ('Shape of You', 'Ed Sheeran', 233, 'Pop'),
    ('No Woman No Cry', 'Bob Marley', 257, 'Reggae'),
    ('Bohemian Rhapsody', 'Queen', 354, 'Rock'),
    ('Hotel California', 'Eagles', 390, 'Rock'),
    ('Sweet Child o'' Mine', 'Guns N'' Roses', 356, 'Rock'),
    ('Like a Rolling Stone', 'Bob Dylan', 373, 'Folk'),
    ('Billie Jean', 'Michael Jackson', 294, 'Pop'),
    ('Smells Like Teen Spirit', 'Nirvana', 301, 'Grunge'),
    ('What a Wonderful World', 'Louis Armstrong', 138, 'Jazz');