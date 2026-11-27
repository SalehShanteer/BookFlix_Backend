-- =============================================
-- AuthProviders Seed Data (via Stored Procedure)
-- =============================================
DECLARE @AuthProvidersJson NVARCHAR(MAX) = N'
[
  { "id": 1, "name": "Google" }
]';

EXEC [dbo].[sp_UpsertLookupData] @TableName = 'AuthProviders', @JsonData = @AuthProvidersJson;
GO
