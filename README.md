# Super Store POS (C# WinForms + SQL Server)

Cash & carry / superstore ke liye ready-to-use POS system. Admin panel aur Cashier panel
alag hain, role-based login se automatically sahi panel khulta hai.

## Kya shamil hai

- **Login** — role ke hisaab se Admin ya Cashier dashboard khulta hai
- **Admin Panel** (sidebar navigation): Billing, Products, Categories, Customers, Dealers,
  Bank Accounts, Expenses, Sales Report, Stock Report, Users
- **Cashier Panel**: sirf Billing screen (simplified, sirf sales karne ke liye)
- **Billing/POS screen**: barcode scan/entry, cart, per-item discount, overall discount,
  customer select (optional), payment method, change calculation, checkout — automatically
  stock kam karta hai aur invoice number generate karta hai
- **Inventory**: Products (Urdu name + pack size fields shamil) aur Categories ka full CRUD
- **Customers**: naam, shop, contact, balance (receivable) tracking
- **Dealers**: supplier records + running ledger (debit = purchase, credit = payment)
  jo automatically dealer ka balance update karta hai
- **Bank Accounts**: multiple accounts, deposit/withdraw transactions, running balance
- **Expenses**: category-wise expense tracking with date filter
- **Users**: Admin naye cashier/admin accounts bana sakta hai, role assign, password reset
- **Reports**: date-range sales report (customer included), low-stock highlight ke saath
  stock report — dono ko **PDF** (Windows ke "Microsoft Print to PDF" printer se) ya
  **Excel (CSV)** mein export kiya ja sakta hai
- **Security**: passwords ab PBKDF2 (salted hash) se store hote hain — plain text mein
  nahi
- **Receipt Printing**: har checkout ke baad receipt print karne ka option (kisi bhi
  printer ya "Microsoft Print to PDF" se PDF receipt bhi save ho sakti hai)

## Visual Studio 2022 mein run karna

1. Visual Studio Installer se **".NET Desktop Development"** workload install honi chahiye
   (ye .NET 6 SDK bhi saath le aata hai).
2. `SuperStorePOS.sln` ko double-click ya VS2022 → File → Open → Project/Solution se kholein.
3. Solution Explorer mein `SuperStorePOS` project ko right-click → **Set as Startup Project**
   (agar already nahi hai).
4. Database aur connection string upar wale steps ke mutabiq set karein.
5. **F5** dabayein ya green ▶️ Run button — Login screen khul jayega.

Agar build error aaye "System.Data.SqlClient not found" jaisa, to NuGet packages restore
karein: Solution right-click → **Restore NuGet Packages**.

## Setup

1. **Database banayein**: `Database.sql` file ko SQL Server Management Studio (SSMS) mein
   kholein aur run karein. Ye database, tables, aur thora sample data (2 users, 4 categories,
   5 products) bana dega.
   - Default Admin login: `admin` / `admin123`
   - Default Cashier login: `cashier1` / `cashier123`
   - **Aap in queries ko apni marzi se badal/customize kar sakte hain** — bas column names
     agar change karein to `DataAccess/*.cs` files mein corresponding SQL bhi update kar dein.

2. **Connection string set karein**: `SuperStorePOS/App.config` kholein aur apna SQL Server
   ka naam / login daalein:
   ```xml
   <add name="POSConnection"
        connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=SuperStorePOS;Integrated Security=True;TrustServerCertificate=True;" />
   ```

3. **Project kholein**: `SuperStorePOS.sln` ko Visual Studio 2022 mein open karein
   (.NET 6.0 Desktop Development workload chahiye), ya `dotnet run` command line se
   `SuperStorePOS` folder ke andar chalayein.

4. Build/Run karein — Login screen khulega.

## Project Structure

```
SuperStorePOS/
  Program.cs              -> entry point
  App.config               -> connection string
  Models/Models.cs         -> User, Product, Category, Customer, Dealer, DealerLedgerEntry,
                              BankAccount, BankTransaction, Expense, SaleItem, SaleTransaction, report rows
  DataAccess/
    DBHelper.cs             -> generic ADO.NET helper (ExecuteQuery/NonQuery/Scalar)
    UserDAL.cs              -> login + user CRUD
    ProductDAL.cs            -> products + categories CRUD
    CustomerDAL.cs            -> customer CRUD + balance
    DealerDAL.cs               -> dealer CRUD + ledger (transaction-safe balance updates)
    BankDAL.cs                  -> bank accounts + transactions (transaction-safe balance updates)
    ExpenseDAL.cs                 -> expense CRUD
    SalesDAL.cs                    -> checkout (transaction-safe), sales + stock reports
  Forms/
    LoginForm.cs
    AdminDashboardForm.cs     -> MDI sidebar with all admin panels
    CashierDashboardForm.cs    -> billing-only view
    BillingForm.cs               -> core POS/checkout screen (with customer select)
    ProductForm.cs, CategoryForm.cs, CustomerForm.cs, DealerForm.cs, BankForm.cs, ExpenseForm.cs
    UserManagementForm.cs
    SalesReportForm.cs, StockReportForm.cs
Database.sql               -> reference schema + seed data
```

## Notes

- SQL saare parameterized hain (SQL injection se safe) — aap DataAccess layer ki queries
  edit kar ke apni schema/logic customize kar sakte hain, C# side automatically kaam karega
  jab tak method signatures same rahein.
- Checkout ek hi SQL transaction mein sale + line items save karta hai aur stock decrement
  karta hai — agar beech mein error aaye to sab rollback ho jata hai.
- **Passwords ab hashed hain** (PBKDF2 + salt). `Database.sql` mein jo seed accounts hain
  (`admin`/`admin123`, `cashier1`/`cashier123`) wo abhi bhi plain text hain aur login
  automatically kaam karega (backward-compatible check hai), lekin unka password Users
  panel se ek dafa reset kar dena behtar hai taake wo bhi hash ho jayein.
- **PDF export** kisi bhi extra library ke bina Windows ke built-in **"Microsoft Print to
  PDF"** virtual printer se hota hai — Export PDF button dabate hi printer selection dialog
  khulega, us mein "Microsoft Print to PDF" choose karke file save kar dein.
- **Excel export** CSV format mein hota hai jo seedha Excel mein khulti hai.
