USE OrderManagementSystemDB
GO

CREATE PROCEDURE getAll_Customers
AS
BEGIN
     SELECT * FROM Customers
END;