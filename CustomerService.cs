using BankModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankServices
{

    
        public class CustomerService
        {
            private readonly bankdbEntities _context;

            public CustomerService(bankdbEntities context)
            {
                _context = context;
            }

        // Deposit money into Savings Account
        public bool Deposit(string customerId, decimal amount)
        {
            // Find the customer and their savings account using string-based Include
            var customer = _context.Customers
                                   .Include("Savings_Account")  // Use string-based Include
                                   .FirstOrDefault(c => c.C_ID == customerId);  // Compare customerId (string)

            if (customer == null || amount <= 0) return false;

            // Assuming each customer has only one savings account
            var savingsAccount = customer.Savings_Account.FirstOrDefault();  // If collection, this gets the first item
            if (savingsAccount == null) return false;

            // Update balance
            savingsAccount.BALANCE = savingsAccount.BALANCE.GetValueOrDefault() + amount;
            _context.SaveChanges();

            // Create transaction record
            var transaction = new Savings_Transaction
            {
                ST_TRANSACTION_ID = Guid.NewGuid().ToString(),
                ST_TRANSACTION_DATE = DateTime.Now,
                ST_ACCOUNT_ID = savingsAccount.ID,
                ST_DEPOSIT = amount
            };
            _context.Savings_Transaction.Add(transaction);
            _context.SaveChanges();

            return true;
        }

        //// Withdraw money from Savings Account
        //public bool Withdraw(int customerId, decimal amount)
        //    {
        //         var customer = _context.Customers
        //                           .Include("Savings_Account")  // Use string-based Include
        //                           .FirstOrDefault(c => c.C_ID == customerId); 

        //        if (customer == null || amount <= 0) return false;

        //        // Assuming each customer has only one savings account
        //        var savingsAccount = customer.Savings_Account.FirstOrDefault();  // If collection, this gets the first item
        //        if (savingsAccount == null || savingsAccount.BALANCE < amount) return false;

        //        // Update balance
        //        savingsAccount.BALANCE -= amount;
        //        _context.SaveChanges();

        //        // Create transaction record
        //        var transaction = new Savings_Transaction
        //        {
        //            ST_TRANSACTION_ID = Guid.NewGuid().ToString(),
        //            ST_TRANSACTION_DATE = DateTime.Now,
        //            ST_ACCOUNT_ID = savingsAccount.ID,
        //            ST_WITHDRAWL = amount
        //        };
        //        _context.Savings_Transaction.Add(transaction);
        //        _context.SaveChanges();

        //        return true;
        //    }

        //    // Get Savings Account Details
        public Savings_Account GetAccountDetails(string customerId)
        {
            var customer = _context.Customers
                                   .Include("Savings_Account")  // Use string-based Include
                                   .FirstOrDefault(c => c.C_ID == customerId);  // Compare customerId (string)

            return customer?.Savings_Account.FirstOrDefault();
        }

        // Get Transaction History
        public IQueryable<Savings_Transaction> GetTransactionHistory(int accountId)
        {
            return _context.Savings_Transaction.Where(t => t.ST_ACCOUNT_ID == accountId);
        }
    }
}

