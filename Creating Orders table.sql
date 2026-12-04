USE OrderManagementSystemDB
GO

/*Creating OrderItems Table*/

CREATE TABLE Orders (
Order_ID INT IDENTITY(1001,1) PRIMARY KEY,
Customer_ID INT NOT NULL,

FOREIGN KEY (Customer_ID) 
    REFERENCES Customers (Customer_ID)
);