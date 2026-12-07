USE OrderManagementSystemDB
GO

CREATE PROCEDURE get_CustomerName
    @customerName NVARCHAR(50)
AS
BEGIN
     SELECT Name, Surname
     FROM Customers
     WHERE @customerName = Name
END;
