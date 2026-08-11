namespace SuperStorePOS.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "Cashier"; // Admin, Cashier, Manager
        public bool IsActive { get; set; } = true;
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string ProductNameUrdu { get; set; } = "";
        public string PackSize { get; set; } = "";
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public int QuantityInStock { get; set; }
        public int ReorderLevel { get; set; } = 10;
        public bool IsActive { get; set; } = true;
    }

    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string ShopName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Contact { get; set; } = "";
        public decimal Balance { get; set; } // positive = customer owes us (receivable)
    }

    public class Dealer
    {
        public int DealerId { get; set; }
        public string DealerName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Contact { get; set; } = "";
        public decimal Balance { get; set; } // positive = we owe the dealer (payable)
    }

    public class DealerLedgerEntry
    {
        public int LedgerId { get; set; }
        public int DealerId { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = "";
        public decimal Debit { get; set; }   // amount we received/purchased (increases payable)
        public decimal Credit { get; set; }  // amount we paid the dealer (decreases payable)
    }

    public class BankAccount
    {
        public int AccountId { get; set; }
        public string BankName { get; set; } = "";
        public string AccountNo { get; set; } = "";
        public string AccountType { get; set; } = "Current";
        public decimal Balance { get; set; }
    }

    public class BankTransaction
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public string BankName { get; set; } = "";
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string TransactionType { get; set; } = "Deposit"; // Deposit or Withdraw
        public decimal Amount { get; set; }
        public string Description { get; set; } = "";
    }

    public class Expense
    {
        public int ExpenseId { get; set; }
        public DateTime ExpenseDate { get; set; } = DateTime.Now;
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public class SaleItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Discount { get; set; }
        public decimal Total => (UnitPrice * Quantity) - Discount;

        /// <summary>Stock on hand for this product at the time it was scanned. Used by the
        /// billing cart to stop quantity from exceeding what is actually available.</summary>
        public int AvailableStock { get; set; }
    }

    public class SaleTransaction
    {
        public int SaleId { get; set; }
        public string InvoiceNo { get; set; } = "";
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public int CashierId { get; set; }
        public string CashierName { get; set; } = "";
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = "Walk-in Customer";
        public decimal SubTotal { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal ChangeReturned { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
    }

    public class StockLevelReportRow
    {
        public string ProductName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public int QuantityInStock { get; set; }
        public int ReorderLevel { get; set; }
        public decimal StockValue { get; set; }
    }

    public class SalesReportRow
    {
        public string InvoiceNo { get; set; } = "";
        public DateTime SaleDate { get; set; }
        public string CashierName { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public decimal GrandTotal { get; set; }
        public string PaymentMethod { get; set; } = "";
    }
}
