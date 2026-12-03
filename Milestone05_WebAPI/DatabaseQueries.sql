-- Replace 1 with the Id of a registered user.
DECLARE @OwnerId int = 1;

-- Filter: list only one user's notes and include the category name.
SELECT Notes.Id, Notes.Title, Notes.Content, Categories.Name AS Category
FROM Notes
INNER JOIN Categories ON Notes.CategoryId = Categories.Id
WHERE Notes.OwnerId = @OwnerId
ORDER BY Notes.CreatedAt DESC;

-- Join: show notes with their owner and category.
SELECT AspNetUsers.UserName, Notes.Title, Categories.Name AS Category
FROM Notes
INNER JOIN AspNetUsers ON Notes.OwnerId = AspNetUsers.Id
INNER JOIN Categories ON Notes.CategoryId = Categories.Id
ORDER BY AspNetUsers.UserName, Notes.Title;

-- Aggregate: count this user's notes in each category.
SELECT Categories.Name AS Category, COUNT(Notes.Id) AS NoteCount
FROM Categories
LEFT JOIN Notes
    ON Notes.CategoryId = Categories.Id
    AND Notes.OwnerId = @OwnerId
GROUP BY Categories.Name
ORDER BY Categories.Name;
