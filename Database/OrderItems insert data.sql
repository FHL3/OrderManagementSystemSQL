USE OrderManagementSystemDB
GO

/* Inserting data into Orders*/
INSERT INTO OrderItems (Order_ID, Product_ID, Quantity)
VALUES(1001,1,1),
      (1001,2,2),
      (1002,3,1),
      (1002,2,1),
      (1003,1,1),
      (1003,3,1);