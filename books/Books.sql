DROP TABLE IF EXISTS Books;

CREATE TABLE Books (
    BookID INTEGER PRIMARY KEY,
    Title VARCHAR(100),
    Author VARCHAR(100),
    Year INTEGER,
    Genre VARCHAR(50)
);

INSERT INTO Books (Title, Author, Year, Genre) VALUES
    ('1984', 'George Orwell', 1949, 'Dystopian'),
    ('To Kill a Mockingbird', 'Harper Lee', 1960, 'Classic'),
    ('The Hobbit', 'J.R.R. Tolkien', 1937, 'Fantasy'),
    ('Pride and Prejudice', 'Jane Austen', 1813, 'Romance'),
    ('The Catcher in the Rye', 'J.D. Salinger', 1951, 'Literary Fiction'),
    ('Dune', 'Frank Herbert', 1965, 'Sci-Fi'),
    ('The Great Gatsby', 'F. Scott Fitzgerald', 1925, 'Tragedy'),
    ('Moby Dick', 'Herman Melville', 1851, 'Adventure'),
    ('War and Peace', 'Leo Tolstoy', 1869, 'Historical'),
    ('The Odyssey', 'Homer', 1726, 'Epic');