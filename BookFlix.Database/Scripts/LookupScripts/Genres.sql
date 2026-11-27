-- =============================================
-- Genres Seed Data (via Stored Procedure)
-- =============================================
DECLARE @GenresJson NVARCHAR(MAX) = N'
[
  { "id": 1, "name": "Fiction" },
  { "id": 2, "name": "Nonfiction" },
  { "id": 3, "name": "Science Fiction" },
  { "id": 4, "name": "Fantasy" },
  { "id": 5, "name": "Mystery" },
  { "id": 6, "name": "Thriller" },
  { "id": 7, "name": "Romance" },
  { "id": 8, "name": "Historical Fiction" },
  { "id": 9, "name": "Biography" },
  { "id": 10, "name": "Autobiography" },
  { "id": 11, "name": "Self-Help" },
  { "id": 12, "name": "Business" },
  { "id": 13, "name": "Science" },
  { "id": 14, "name": "History" },
  { "id": 15, "name": "Young Adult" },
  { "id": 16, "name": "Children" },
  { "id": 17, "name": "Poetry" },
  { "id": 18, "name": "Horror" },
  { "id": 19, "name": "Adventure" },
  { "id": 20, "name": "Crime" },
  { "id": 21, "name": "Literary Criticism" },
  { "id": 22, "name": "Cooking" },
  { "id": 23, "name": "Travel" },
  { "id": 24, "name": "Philosophy" },
  { "id": 25, "name": "Religion" }
]';

EXEC [dbo].[sp_UpsertLookupData] @TableName = 'Genres', @JsonData = @GenresJson;
GO
