USE OrderManagementSystemDB
GO

/*Creating an Orders items Table*/
CREATE TABLE OrderItems (
OrderItem_ID INT IDENTITY PRIMARY KEY,
Order_ID INT NOT NULL,
Product_ID INT NOT NULL,

FOREIGN KEY (Order_ID) REFERENCES Orders (Order_ID),

FOREIGN KEY (Product_ID) REFERENCES Products (Product_ID),

Quantity INT NOT NULL
);