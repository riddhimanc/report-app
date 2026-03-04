// Data/DbInitializer.cs
using Microsoft.Data.Sqlite;
using Dapper;

namespace ReportingService.Data
{
    public static class DbInitializer
    {
        public static void Initialize(string connectionString)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // 1. Create Tables (Using 'IF NOT EXISTS' is safe)
            connection.Execute(@"
        CREATE TABLE IF NOT EXISTS ReportDefinitions (Id TEXT PRIMARY KEY, Name TEXT NOT NULL, SqlQuery TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS GL_Transactions (Id INTEGER PRIMARY KEY AUTOINCREMENT, GL_Code TEXT, GL_Name TEXT, Debit REAL, Credit REAL, Date TEXT);
        CREATE TABLE IF NOT EXISTS FX_Trades (Id INTEGER PRIMARY KEY AUTOINCREMENT, Currency TEXT, Buy_Amount REAL, Sell_Amount REAL, TradeDate TEXT);
        CREATE TABLE IF NOT EXISTS Casa_Accounts (Id INTEGER PRIMARY KEY AUTOINCREMENT, AccountNumber TEXT, CustomerName TEXT, AccountType TEXT, Balance REAL, LastTransactionDate TEXT, Status TEXT);
        CREATE TABLE IF NOT EXISTS Branch_Registry (Id INTEGER PRIMARY KEY AUTOINCREMENT, BranchCode TEXT, BranchName TEXT, Manager TEXT, OpenTime TEXT, CloseTime TEXT, Status TEXT);
        CREATE TABLE IF NOT EXISTS SalesData (Id INTEGER PRIMARY KEY AUTOINCREMENT, Product TEXT, Category TEXT, Amount REAL, Date TEXT);");

            // 2. Clear existing definitions to ensure the latest queries are used
            connection.Execute("DELETE FROM ReportDefinitions");

            // 3. Insert all Report Definitions
            connection.Execute(@"
        INSERT INTO ReportDefinitions (Id, Name, SqlQuery) VALUES 
        ('sales_summary', 'Monthly Sales Summary', 'SELECT Category, SUM(Amount) as Total, COUNT(*) as Count FROM SalesData GROUP BY Category'),
        ('GL_Summary', 'General Ledger Summary', 'SELECT GL_Code, GL_Name, SUM(Debit) as Total_Debit, SUM(Credit) as Total_Credit, (SUM(Credit) - SUM(Debit)) as Net_Balance FROM GL_Transactions GROUP BY GL_Code'),
        ('FX_positions', 'Foreign Exchange Positions', 'SELECT Currency, SUM(Buy_Amount) as Total_Buy, SUM(Sell_Amount) as Total_Sell, (SUM(Buy_Amount) - SUM(Sell_Amount)) as Net_Position FROM FX_Trades GROUP BY Currency'),
        ('Casa_Statements', 'CASA Account Statements', 'SELECT AccountNumber, CustomerName, AccountType, Balance, LastTransactionDate FROM Casa_Accounts WHERE Status = ""Active""'),
        ('Branch_Status', 'Branch Open/Close Status', 'SELECT BranchCode, BranchName, Manager, OpenTime, CloseTime, Status FROM Branch_Registry')");

            // 4. Seed Data only if tables are empty
            var hasData = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM GL_Transactions");
            if (hasData == 0)
            {
                connection.Execute(@"INSERT INTO SalesData (Product, Category, Amount, Date) VALUES ('Laptop', 'Electronics', 1200, '2024-01-01'), ('Mouse', 'Electronics', 25, '2024-01-02'), ('Chair', 'Furniture', 150, '2024-01-03')");
                connection.Execute(@"INSERT INTO GL_Transactions (GL_Code, GL_Name, Debit, Credit, Date) VALUES ('1001', 'Cash in Vault', 5000, 0, '2024-03-01'), ('1001', 'Cash in Vault', 0, 1200, '2024-03-02'), ('2001', 'Accounts Payable', 200, 1500, '2024-03-01')");
                connection.Execute(@"INSERT INTO FX_Trades (Currency, Buy_Amount, Sell_Amount, TradeDate) VALUES ('USD', 100000, 50000, '2024-03-01'), ('EUR', 75000, 30000, '2024-03-01')");
                connection.Execute(@"INSERT INTO Casa_Accounts (AccountNumber, CustomerName, AccountType, Balance, LastTransactionDate, Status) VALUES ('ACT001', 'John Doe', 'Savings', 12500.50, '2024-02-28', 'Active'), ('ACT002', 'Jane Smith', 'Current', 45000.00, '2024-03-01', 'Active')");
                connection.Execute(@"INSERT INTO Branch_Registry (BranchCode, BranchName, Manager, OpenTime, CloseTime, Status) VALUES ('B001', 'Downtown Main', 'Alice Wong', '08:00', '17:00', 'Open'), ('B002', 'Airport Sub', 'Charlie Day', '06:00', '22:00', 'Open')");
            }
        }
    }
}