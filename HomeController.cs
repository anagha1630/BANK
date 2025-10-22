using BankModel;
using BankServices;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BANK.Controllers
{
    public class HomeController : Controller
    {

            private readonly AuthService dc = new AuthService();
            private readonly bankdbEntities db1 = new bankdbEntities();
        private readonly ManagerService db;

        public HomeController()
        {
            db1 = new bankdbEntities();
            dc = new AuthService();
            db = new ManagerService(db1);
        }

        [HttpGet]
            public ActionResult Login()
            {
                return View();
            }


        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var loginResult = dc.Login(username, password);

            if (loginResult.Success)
            {
                // Store essential information in the session
                Session["Username"] = username;
                Session["Role"] = loginResult.Role;
                Session["ReferenceId"] = loginResult.ReferenceId;

                // If the user is a "Customer", also store their CustomerId in the session
                if (loginResult.Role == "Customer")
                {
                    // Assuming ReferenceId is the CustomerId or you can map it to a CustomerId here
                    Session["CustomerId"] = loginResult.ReferenceId; // Store CustomerId in session
                    TempData["DebugMessage"] = "CustomerId stored: " + Session["CustomerId"].ToString(); // Debug line
                    return RedirectToAction("CustomerHome");
                }
                else if (loginResult.Role == "Employee")
                {
                    return RedirectToAction("EmployeeHome");
                }
                else if (loginResult.Role == "Manager")
                {
                    return RedirectToAction("ManagerHome");
                }
                else
                {
                    ViewBag.Message = "Unknown user role.";
                }
            }
            else
            {
                ViewBag.Message = loginResult.Message;
            }

            return View();
        }



        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string userType, string name, string dob, string pan, string mobile,
                                     string email, decimal? salary, string address, string gender, string password, int? deptId)
        {
            string result;

            // === VALIDATIONS START ===

            // 1. User Type
            if (string.IsNullOrEmpty(userType))
            {
                ViewBag.Message = "Please select a user type.";
                return View();
            }

            // 2. Full Name - Only letters and spaces
            if (!Regex.IsMatch(name ?? "", @"^[A-Za-z\s]+$"))
            {
                ViewBag.Message = "Name should contain only letters and spaces.";
                return View();
            }

            // 3. Mobile - Exactly 10 digits, no alphabets
            if (!Regex.IsMatch(mobile ?? "", @"^\d{10}$"))
            {
                ViewBag.Message = "Mobile number must be exactly 10 digits.";
                return View();
            }

            // 4. Date of Birth - Must be in the past
            if (!DateTime.TryParse(dob, out DateTime dobParsed))
            {
                ViewBag.Message = "Invalid Date of Birth.";
                return View();
            }
            if (dobParsed >= DateTime.Today)
            {
                ViewBag.Message = "Date of Birth cannot be today or a future date.";
                return View();
            }

            // 5. PAN - 4 letters followed by 4 digits
            if (!Regex.IsMatch(pan ?? "", @"^[A-Za-z]{4}\d{4}$"))
            {
                ViewBag.Message = "PAN must be 4 letters followed by 4 digits.";
                return View();
            }

            // === VALIDATIONS END ===

            if (userType == "Customer")
            {
                if (!salary.HasValue)
                {
                    ViewBag.Message = "Salary is required for customers.";
                    return View();
                }

                result = dc.RegisterCustomer(name, dob, pan, mobile, email, salary.Value, address, gender, password);

                var newCustomer = db1.Customers.FirstOrDefault(c => c.C_EMAIL == email);
                if (newCustomer != null)
                {
                    var savingsAccount = new Savings_Account
                    {
                        C_ID = newCustomer.ID,
                        BALANCE = 1000 // Initial balance
                    };

                    db1.Savings_Account.Add(savingsAccount);
                    db1.SaveChanges();

                    result += $" Savings account created with ID: {savingsAccount.SA_ACCOUNT_ID}";
                }
            }
            else if (userType == "Employee")
            {
                if (!deptId.HasValue)
                {
                    ViewBag.Message = "Department ID is required for employees.";
                    return View();
                }

                result = dc.RegisterEmployee(name, dobParsed, deptId.Value, pan, mobile, email, address, gender, password);
            }
            else
            {
                ViewBag.Message = "Invalid user type selected.";
                return View();
            }

            ViewBag.Message = result;
            return View();
        }


            public ActionResult CustomerHome()
            {
                ViewBag.Message = $"Welcome Customer {Session["Username"]}";
                return View();
            }

            public ActionResult EmployeeHome()
            {
                ViewBag.Message = $"Welcome Employee {Session["Username"]}";
                return View();
            }

            public ActionResult ManagerHome()
            {
                ViewBag.Message = $"Welcome Manager {Session["Username"]}";
                return View();
            }
        }
    }