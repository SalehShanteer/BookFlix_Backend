CREATE PROCEDURE [dbo].[sp_UpsertLookupData]
    @TableName NVARCHAR(128),
    @JsonData NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF OBJECT_ID(@TableName, 'U') IS NULL
    BEGIN
        RAISERROR('Table %s does not exist.', 16, 1, @TableName);
        RETURN;
    END

    DECLARE @SafeTableName NVARCHAR(258) = QUOTENAME(@TableName);
    DECLARE @SafeJson NVARCHAR(MAX) = REPLACE(@JsonData, N'''', N'''''');

    DECLARE @Sql NVARCHAR(MAX) = N'
    MERGE INTO [dbo].' + @SafeTableName + N' AS target
    USING (
        SELECT [id] AS [ID], [name] AS [Name]
        FROM OPENJSON(N''' + @SafeJson + N''')
        WITH (
            [id] INT ''$.id'',
            [name] NVARCHAR(100) ''$.name''
        )
    ) AS source
    ON target.[ID] = source.[ID]
    WHEN MATCHED THEN
        UPDATE SET target.[Name] = source.[Name]
    WHEN NOT MATCHED THEN
        INSERT ([ID], [Name]) VALUES (source.[ID], source.[Name]);';

    EXECUTE(@Sql);
END
GO
