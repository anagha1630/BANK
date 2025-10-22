using BankModel;
using BankServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BANK.Controllers
{
    public class CustomerController : Controller
    {
        
            private readonly CustomerService _customerService;

            public CustomerController()
            {
                _customerService = new CustomerService(new bankdbEntities());
            }

        // Deposit Page
        public ActionResult DepositForm(string customerId)
        {
            var savingsAccount = _customerService.GetAccountDetails(customerId); // Ensure this is not null

            if (savingsAccount == null)
            {
                TempData["ErrorMessage"] = "Savings account not found.";
                return RedirectToAction("CustomerHome");
            }

            return View(savingsAccount); // Pass the Savings_Account object to the view
        }


        [HttpPost]
        public ActionResult Deposit(int customerId, decimal amount)
        {
            if (amount <= 0)
            {
                TempData["ErrorMessage"] = "Amount must be greater than zero.";
                return RedirectToAction("DepositForm", "Customer", new { customerId });
            }

            // Convert customerId to string since the C_ID in the model is of type string
            string customerIdString = customerId.ToString();

            // Now pass the string version of customerId to the service method
            var success = _customerService.Deposit(customerIdString, amount);

            if (success)
            {
                TempData["SuccessMessage"] = "Deposit successful!";
                return RedirectToAction("CustomerHome");
            }

            TempData["ErrorMessage"] = "Deposit failed. Please try again.";
            return RedirectToAction("DepositForm", new { customerId });
        }

        //[HttpPost]
        //public ActionResult Withdraw(int customerId, decimal amount)
        //{
        //    if (amount <= 0)
        //    {
        //        TempData["ErrorMessage"] = "Amount must be greater than zero.";
        //        return RedirectToAction("WithdrawForm", new { customerId });
        //    }

        //    // Convert customerId to string since the C_ID in the model is of type string
        //    string customerIdString = customerId.ToString();

        //    // Now pass the string version of customerId to the service method
        //    var success = _customerService.Withdraw(customerIdString, amount);

        //    if (success)
        //    {
        //        TempData["SuccessMessage"] = "Withdrawal successful!";
        //        return RedirectToAction("CustomerHome");
        //    }

        //    TempData["ErrorMessage"] = "Withdrawal failed. Please try again.";
        //    return RedirectToAction("WithdrawForm", new { customerId });
        //}

        //// View Account Details
        public ActionResult ViewAccountDetails(string customerId)
        {
            var account = _customerService.GetAccountDetails(customerId);
            return View(account);
        }

        // Customer Home Page
        public ActionResult CustomerHome()
        {
            return View();
        }
    }
}
