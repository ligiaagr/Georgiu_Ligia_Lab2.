-- Exportă toate datele într-un format care poate fi reimportat

-- Publishers
SELECT 'INSERT INTO Publisher (PublisherName, Adress) VALUES (''' + PublisherName + ''', ''' + ISNULL(Adress, '') + ''');'
FROM Publisher;

-- Authors  
SELECT 'INSERT INTO Author (FirstName, LastName, BirthDate) VALUES (''' + ISNULL(FirstName, '') + ''', ''' + ISNULL(LastName, '') + ''', ''' + CONVERT(VARCHAR, BirthDate, 23) + ''');'
FROM Author;

-- Categories
SELECT 'INSERT INTO Category (CategoryName) VALUES (''' + CategoryName + ''');'
FROM Category;

-- Books
SELECT 'INSERT INTO Book (Title, Price, PublishingDate, PublisherID) VALUES (''' + Title + ''', ' + CAST(Price AS VARCHAR) + ', ''' + CONVERT(VARCHAR, PublishingDate, 23) + ''', ' + CAST(PublisherID AS VARCHAR) + ');'
FROM Book;