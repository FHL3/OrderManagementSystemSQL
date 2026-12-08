select Name, Quantity
from Products
right join OrderItems
on Products.Product_ID = OrderItems.Product_ID;

select Name, Quantity
from OrderItems
left join Products
on Products.Product_ID = OrderItems.Product_ID;

SELECT Name, Quantity
FROM Products
INNER JOIN OrderItems
    ON Products.Product_ID = OrderItems.Product_ID;