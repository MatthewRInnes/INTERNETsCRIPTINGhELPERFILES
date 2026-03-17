DROP TABLE IF EXISTS Podcasts;

CREATE TABLE Podcasts (
    PodcastID INTEGER PRIMARY KEY,
    Title VARCHAR(100),
    Host VARCHAR(100),
    Episodes INTEGER,
    Category VARCHAR(50)
);

INSERT INTO Podcasts (Title, Host, Episodes, Category) VALUES
    ('Tech Talk', 'Alex Smith', 120, 'Technology'),
    ('History Hour', 'Emma Jones', 85, 'History'),
    ('Football Chat', 'Chris Brown', 60, 'Sport'),
    ('Science Weekly', 'David Wilson', 200, 'Science'),
    ('True Crime Stories', 'Sarah Davis', 150, 'Crime'),
    ('Comedy Corner', 'Mike Johnson', 95, 'Comedy'),
    ('Business Insider', 'Lisa Taylor', 75, 'Business'),
    ('Health & Wellness', 'Anna White', 110, 'Health'),
    ('Movie Reviews', 'Tom Harris', 130, 'Entertainment'),
    ('Philosophy 101', 'John Adams', 45, 'Education');