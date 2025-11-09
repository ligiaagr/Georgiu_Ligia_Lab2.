CREATE TABLE [Members] (
    [ID] int NOT NULL IDENTITY,
    [FirstName] nvarchar(max),
    [LastName] nvarchar(max),
    [Adress] nvarchar(max),
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max),
    CONSTRAINT [PK_Members] PRIMARY KEY ([ID])
);

CREATE TABLE [Borrowings] (
    [ID] int NOT NULL IDENTITY,
    [MemberID] int,
    [BookID] int,
    [ReturnDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Borrowings] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Borrowings_Members_MemberID] FOREIGN KEY ([MemberID]) REFERENCES [Members] ([ID]),
    CONSTRAINT [FK_Borrowings_Books_BookID] FOREIGN KEY ([BookID]) REFERENCES [Book] ([ID])
);

CREATE INDEX [IX_Borrowings_MemberID] ON [Borrowings] ([MemberID]);
CREATE INDEX [IX_Borrowings_BookID] ON [Borrowings] ([BookID]);