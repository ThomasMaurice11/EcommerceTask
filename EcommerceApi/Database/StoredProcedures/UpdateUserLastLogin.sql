-- Stored Procedure: UpdateUserLastLogin
-- Description: Updates the last login time for a user
-- Parameters: @UserId - The ID of the user to update

CREATE OR ALTER PROCEDURE UpdateUserLastLogin
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Users 
    SET LastLoginTime = GETUTCDATE(),
        UpdatedAt = GETUTCDATE()
    WHERE Id = @UserId;
    
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
