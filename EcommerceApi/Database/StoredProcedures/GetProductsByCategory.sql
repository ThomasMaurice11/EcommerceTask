-- Stored Procedure: GetProductsByCategory
-- Description: Retrieves all products filtered by category
-- Parameters: @Category - The category to filter by

CREATE OR ALTER PROCEDURE GetProductsByCategory
    @Category NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        Category,
        ProductCode,
        Name,
        ImagePath,
        Price,
        MinimumQuantity,
        DiscountRate,
        CreatedAt,
        UpdatedAt
    FROM Products 
    WHERE Category = @Category
    ORDER BY Name;
END
GO
