USE OrderManagementSystemDB
GO

CREATE PROCEDURE get_ProductName
    @productName NVARCHAR(50)
AS
BEGIN
     SELECT Name
     FROM Products
     WHERE @productName = Name
END;