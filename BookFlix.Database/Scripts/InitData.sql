MERGE INTO [dbo].[Roles] AS target
USING (VALUES
    ('32684285-5ff9-486d-a2a4-de00bdea2d20', N'Admin'),
    ('2abd05f3-fc73-4a5f-a3b5-01291030851f', N'User')
) AS source ([ID], [Name])
ON target.[ID] = source.[ID]
WHEN NOT MATCHED THEN
    INSERT ([ID], [Name]) VALUES (source.[ID], source.[Name]);
GO

MERGE INTO [dbo].[Users] AS target
USING (VALUES
    ('3dba3903-21a6-413d-a479-eb807eb5e6ed', N'admin', N'admin@example.com',
     N'$2a$11$IAzmX9gT.qkqm45lMnyh/uE0PZ793GOyIKEEn3dNdbAC1cfxcbFVa',
     '2025-08-05T10:00:00.000')
) AS source ([ID], [Username], [Email], [PasswordHash], [CreatedAt])
ON target.[ID] = source.[ID]
WHEN NOT MATCHED THEN
    INSERT ([ID], [Username], [Email], [PasswordHash], [CreatedAt])
    VALUES (source.[ID], source.[Username], source.[Email], source.[PasswordHash], source.[CreatedAt]);
GO

MERGE INTO [dbo].[UserRoles] AS target
USING (VALUES
    ('3dba3903-21a6-413d-a479-eb807eb5e6ed', '32684285-5ff9-486d-a2a4-de00bdea2d20')
) AS source ([UserID], [RoleID])
ON target.[UserID] = source.[UserID] AND target.[RoleID] = source.[RoleID]
WHEN NOT MATCHED THEN
    INSERT ([UserID], [RoleID]) VALUES (source.[UserID], source.[RoleID]);
GO
