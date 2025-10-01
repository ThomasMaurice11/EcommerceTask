-- Stored Procedure: GetUserByCredentials
-- Description: Retrieves user by username and password
-- Parameters: @UserName - The username to search for
--             @Password - The password to verify

CREATE OR ALTER PROCEDURE GetUserByCredentials
    @UserName NVARCHAR(50),
    @Password NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        UserName,
        Password,
        Email,
        LastLoginTime,
        CreatedAt,
        UpdatedAt
    FROM Users 
    WHERE UserName = @UserName AND Password = @Password;
END
GO
