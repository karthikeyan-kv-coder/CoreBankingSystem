using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;



namespace CoreBankingSystem.Controllers
{
    public class TellerController : Controller
    {
        public ActionResult TellerDashboard()
        {
            return View();
        }

        public ActionResult Deposit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Deposit(int accountNumber, decimal amount)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "UPDATE Account SET Balance = Balance + @Amount WHERE AccountNumber=@AccountNumber";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                cmd.ExecuteNonQuery();

                string insertQuery = "INSERT INTO Transactions (FromAccount, ToAccount, Amount, TransactionType) VALUES (NULL,@ToAccount,@Amount,'Deposit')";

                SqlCommand cmd2 = new SqlCommand(insertQuery, con);
                cmd2.Parameters.AddWithValue("@ToAccount", accountNumber);
                cmd2.Parameters.AddWithValue("@Amount", amount);
                cmd2.ExecuteNonQuery();
            }

            ViewBag.Message = "Deposit Successful";
            return View();
        }

        public ActionResult Withdraw()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Withdraw(int accountNumber, decimal amount)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "UPDATE Account SET Balance = Balance - @Amount WHERE AccountNumber=@AccountNumber";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                cmd.ExecuteNonQuery();

                string insertQuery = "INSERT INTO Transactions (FromAccount, ToAccount, Amount, TransactionType) VALUES (@FromAccount,NULL,@Amount,'Withdraw')";

                SqlCommand cmd2 = new SqlCommand(insertQuery, con);
                cmd2.Parameters.AddWithValue("@FromAccount", accountNumber);
                cmd2.Parameters.AddWithValue("@Amount", amount);
                cmd2.ExecuteNonQuery();
            }

            ViewBag.Message = "Withdraw Successful";
            return View();
        }
        public ActionResult CheckBalance()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CheckBalance(int accountNumber)
        {
            decimal balance = 0;

            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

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

        public ActionResult TransactionHistory()
        {
            List<CoreBankingSystem.Models.Transaction> list = new List<CoreBankingSystem.Models.Transaction>();

            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Transactions";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    CoreBankingSystem.Models.Transaction t = new CoreBankingSystem.Models.Transaction();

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
    }
}