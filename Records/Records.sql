DROP TABLE IF EXISTS Records;

CREATE TABLE Records (
    RecordID INTEGER PRIMARY KEY,
    Title VARCHAR(50),
    Artist VARCHAR(50),
    Year INTEGER,
    Label VARCHAR(30)
);

INSERT INTO Records (Title, Artist, Year, Label) VALUES
    ('Hey Jude', 'The Beatles', 1968, 'Apple'),
    ('Bohemian Rhapsody', 'Queen', 1975, 'EMI'),
    ('Like a Rolling Stone', 'Bob Dylan', 1965, 'Columbia'),
    ('Respect', 'Aretha Franklin', 1967, 'Atlantic'),
    ('Good Vibrations', 'The Beach Boys', 1966, 'Capitol'),
    ('Satisfaction', 'The Rolling Stones', 1965, 'London'),
    ('What''d I Say', 'Ray Charles', 1959, 'Atlantic'),
    ('Johnny B. Goode', 'Chuck Berry', 1958, 'Chess'),
    ('Blue Suede Shoes', 'Carl Perkins', 1956, 'Sun'),
    ('Heartbreak Hotel', 'Elvis Presley', 1956, 'RCA');