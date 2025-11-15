
CREATE TABLE TblProductListing (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Product_Name NVARCHAR(100),
    Price DECIMAL(10,2),
    Quantity INT,
    Serial_Number NVARCHAR(50),
    Size NVARCHAR(50),
    Exp_Date DATE,
    Supplier NVARCHAR(100)
);

CREATE TABLE TblTransactionproduct (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT,
    Quantity_Sold INT,
    Total_Sales DECIMAL(10,2),
    Transaction_Date DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ProductID) REFERENCES TblProductListing(ProductID)
);
