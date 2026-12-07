USE OrderManagementSystemDB
GO

SELECT Orders.Order_ID, Customers.Surname
FROM Orders
INNER JOIN Customers
     on Orders.Customer_ID = Customers.Customer_ID