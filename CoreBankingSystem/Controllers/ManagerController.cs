using CoreBankingSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace CoreBankingSystem.Controllers
{
    public class ManagerController : Controller
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public ActionResult CreateCustomer()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateCustomer(Customer customer)
        {
            int newCIF;

            using (SqlConnection con = new SqlConnection(connectionString))


            {
                con.Open();

                // Phone check
                string checkPhone = "SELECT COUNT(*) FROM Customer WHERE Phone=@Phone";

                SqlCommand checkCmd = new SqlCommand(checkPhone, con);
                checkCmd.Parameters.AddWithValue("@Phone", customer.Phone);

                int phoneExists = (int)checkCmd.ExecuteScalar();

                if (phoneExists > 0)
                {
                    ViewBag.Error = "Phone number already exists!";
                    return View();
                }


                // PAN check
                string checkPAN = "SELECT COUNT(*) FROM Customer WHERE PAN=@PAN";

                SqlCommand checkCmd2 = new SqlCommand(checkPAN, con);
                checkCmd2.Parameters.AddWithValue("@PAN", customer.PAN);

                int panExists = (int)checkCmd2.ExecuteScalar();

                if (panExists > 0)
                {
                    ViewBag.Error = "PAN already exists!";
                    return View();
                }

                con.Close();

                string query = @"INSERT INTO Customer
        (FullName, PAN, Aadhaar, Phone, Email, DateOfBirth, BranchId)
        VALUES
        (@FullName,@PAN,@Aadhaar,@Phone,@Email,@DateOfBirth,@BranchId);
        SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", customer.FullName);
                cmd.Parameters.AddWithValue("@PAN", customer.PAN);
                cmd.Parameters.AddWithValue("@Aadhaar", customer.Aadhaar);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@DateOfBirth", customer.DateOfBirth);
                cmd.Parameters.AddWithValue("@BranchId", customer.BranchId);

                con.Open();

                newCIF = Convert.ToInt32(cmd.ExecuteScalar());
            }

            ViewBag.CIF = newCIF;

            return View();
        }
        public ActionResult CreateAccount()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateAccount(Account account)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Account
        (CIFNumber, BranchId, AccountType, Balance, MinimumBalance, Status)
        VALUES
        (@CIFNumber, @BranchId, @AccountType, @Balance, 1000, 'Active')";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CIFNumber", account.CIFNumber);
                cmd.Parameters.AddWithValue("@BranchId", account.BranchId);
                cmd.Parameters.AddWithValue("@AccountType", account.AccountType);
                cmd.Parameters.AddWithValue("@Balance", account.Balance);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("ManagerDashboard", "Account");
        }

        public ActionResult Deposit()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Deposit(int accountNumber, decimal amount)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Update balance
                string updateQuery = "UPDATE Account SET Balance = Balance + @Amount WHERE AccountNumber=@AccountNumber";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                cmd.ExecuteNonQuery();

                // Transaction record
                string insertQuery = "INSERT INTO Transactions (FromAccount, ToAccount, Amount, TransactionType) VALUES (NULL,@ToAccount,@Amount,'Deposit')";
                SqlCommand cmd2 = new SqlCommand(insertQuery, con);
                cmd2.Parameters.AddWithValue("@ToAccount", accountNumber);
                cmd2.Parameters.AddWithValue("@Amount", amount);
                cmd2.ExecuteNonQuery();
            }

            return RedirectToAction("ManagerDashboard", "Account");
        }
        public ActionResult withdraw()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Withdraw(int accountNumber, decimal amount)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // STEP 1: Get current balance
                string checkQuery = "SELECT Balance FROM Account WHERE AccountNumber=@AccountNumber";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@AccountNumber", accountNumber);

                decimal balance = Convert.ToDecimal(checkCmd.ExecuteScalar());

                // STEP 2: Check minimum balance
                if (balance - amount < 1000)
                {
                    ViewBag.Error = "Minimum balance must be 1000";
                    return View();
                }

                // STEP 3: Withdraw money
                string updateQuery = "UPDATE Account SET Balance = Balance - @Amount WHERE AccountNumber=@AccountNumber";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                cmd.ExecuteNonQuery();

                // STEP 4: Save transaction
                string insertQuery = "INSERT INTO Transactions (FromAccount, ToAccount, Amount, TransactionType) VALUES (@FromAccount,NULL,@Amount,'Withdraw')";
                SqlCommand cmd2 = new SqlCommand(insertQuery, con);
                cmd2.Parameters.AddWithValue("@FromAccount", accountNumber);
                cmd2.Parameters.AddWithValue("@Amount", amount);
                cmd2.ExecuteNonQuery();
            }

            return RedirectToAction("ManagerDashboard", "Account");
        }

        public ActionResult Transfer()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Transfer(int fromAccount, int toAccount, decimal amount)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Withdraw from sender
                string withdrawQuery = "UPDATE Account SET Balance = Balance - @Amount WHERE AccountNumber=@FromAccount";
                SqlCommand cmd1 = new SqlCommand(withdrawQuery, con);
                cmd1.Parameters.AddWithValue("@Amount", amount);
                cmd1.Parameters.AddWithValue("@FromAccount", fromAccount);
                cmd1.ExecuteNonQuery();

                // Deposit to receiver
                string depositQuery = "UPDATE Account SET Balance = Balance + @Amount WHERE AccountNumber=@ToAccount";
                SqlCommand cmd2 = new SqlCommand(depositQuery, con);
                cmd2.Parameters.AddWithValue("@Amount", amount);
                cmd2.Parameters.AddWithValue("@ToAccount", toAccount);
                cmd2.ExecuteNonQuery();

                // Transaction record
                string insertQuery = "INSERT INTO Transactions (FromAccount, ToAccount, Amount, TransactionType) VALUES (@FromAccount,@ToAccount,@Amount,'Transfer')";
                SqlCommand cmd3 = new SqlCommand(insertQuery, con);
                cmd3.Parameters.AddWithValue("@FromAccount", fromAccount);
                cmd3.Parameters.AddWithValue("@ToAccount", toAccount);
                cmd3.Parameters.AddWithValue("@Amount", amount);
                cmd3.ExecuteNonQuery();
            }

            return RedirectToAction("ManagerDashboard", "Account");
        }
        public ActionResult TransactionHistory(int? accountNumber)
        {
            List<CoreBankingSystem.Models.Transaction> list =
                new List<CoreBankingSystem.Models.Transaction>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query;

                if (accountNumber == null)
                    query = "SELECT * FROM Transactions";
                else
                    query = "SELECT * FROM Transactions WHERE FromAccount=@Account OR ToAccount=@Account";

                SqlCommand cmd = new SqlCommand(query, con);

                if (accountNumber != null)
                    cmd.Parameters.AddWithValue("@Account", accountNumber);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    CoreBankingSystem.Models.Transaction t =
                        new CoreBankingSystem.Models.Transaction();

                    t.TransactionId = Convert.ToInt32(reader["TransactionId"]);

                    if (reader["FromAccount"] != DBNull.Value)
                        t.FromAccount = Convert.ToInt32(reader["FromAccount"]);

                    if (reader["ToAccount"] != DBNull.Value)
                        t.ToAccount = Convert.ToInt32(reader["ToAccount"]);

                    t.TransactionType = reader["TransactionType"].ToString();
                    t.Amount = Convert.ToDecimal(reader["Amount"]);
                    t.TransactionDate = Convert.ToDateTime(reader["TransactionDate"]);

                    list.Add(t);
                }
            }

            return View(list);
        }



        public ActionResult CheckBalance()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CheckBalance(int accountNumber)
        {
            decimal balance = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Balance FROM Account WHERE AccountNumber=@AccountNumber";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);

                con.Open();

                var result = cmd.ExecuteScalar();

                if (result != null)
                    balance = Convert.ToDecimal(result);
            }

            ViewBag.Balance = balance;

            return View();
        }
    }
}
