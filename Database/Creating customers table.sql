USE OrderManagementSystemDB
GO

/*Creating a Customer Table*/
CREATE TABLE Customers (
Customer_ID INT IDENTITY PRIMARY KEY,
Name VARCHAR(50) NOT NULL,
Surname VARCHAR(50) NOT NULL
);