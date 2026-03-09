using CoreBankingSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Http;

namespace CoreBankingSystem.Controllers
{
    public class TransactionApiController : ApiController
    {
        string connectionString =
        ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        [HttpPost]
        [Route("api/transactionapi/withdraw")]
        public IHttpActionResult Withdraw(int accountNumber, decimal amount)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Update balance
                string updateQuery = "UPDATE Account SET Balance = Balance - @Amount WHERE AccountNumber=@AccountNumber";

                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                cmd.ExecuteNonQuery();

                // Insert transaction record
                string insertQuery = "INSERT INTO Transactions (FromAccount,ToAccount,Amount,TransactionType) VALUES (@Account,NULL,@Amount,'Withdraw')";

                SqlCommand cmd2 = new SqlCommand(insertQuery, con);
                cmd2.Parameters.AddWithValue("@Account", accountNumber);
                cmd2.Parameters.AddWithValue("@Amount", amount);
                cmd2.ExecuteNonQuery();
            }

            return Ok("Withdraw Successful");
        }
        [HttpPost]
        [Route("api/transactionapi/deposit")]
        public IHttpActionResult Deposit(int accountNumber, decimal amount)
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

                // Insert transaction record
                string insertQuery = "INSERT INTO Transactions (FromAccount,ToAccount,Amount,TransactionType) VALUES (@Account,NULL,@Amount,'Deposit')";

                SqlCommand cmd2 = new SqlCommand(insertQuery, con);
                cmd2.Parameters.AddWithValue("@Account", accountNumber);
                cmd2.Parameters.AddWithValue("@Amount", amount);
                cmd2.ExecuteNonQuery();
            }

            return Ok("Deposit Successful");
        }   
        [HttpPost]
        [Route("api/transactionapi/transfer")]
        public IHttpActionResult Transfer(int fromAccount, int toAccount, decimal amount)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string withdrawQuery = "UPDATE Account SET Balance = Balance - @Amount WHERE AccountNumber=@FromAccount";

                    SqlCommand cmd1 = new SqlCommand(withdrawQuery, con, transaction);
                    cmd1.Parameters.AddWithValue("@Amount", amount);
                    cmd1.Parameters.AddWithValue("@FromAccount", fromAccount);
                    cmd1.ExecuteNonQuery();

                    string depositQuery = "UPDATE Account SET Balance = Balance + @Amount WHERE AccountNumber=@ToAccount";

                    SqlCommand cmd2 = new SqlCommand(depositQuery, con, transaction);
                    cmd2.Parameters.AddWithValue("@Amount", amount);
                    cmd2.Parameters.AddWithValue("@ToAccount", toAccount);
                    cmd2.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    return BadRequest("Transfer Failed");
                }
            }

            return Ok("Transfer Successful");
        }
        [HttpGet]
        [Route("api/transactionapi/history")]
        public IHttpActionResult GetHistory(int accountNumber)
        {
            List<Transaction> list = new List<Transaction>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Transactions WHERE FromAccount=@Account OR ToAccount=@Account";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Account", accountNumber);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Transaction t = new Transaction();

                    t.TransactionId = Convert.ToInt32(reader["TransactionId"]);
                    t.FromAccount = reader["FromAccount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["FromAccount"]);
                    t.ToAccount = reader["ToAccount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ToAccount"]);
                    t.Amount = Convert.ToDecimal(reader["Amount"]);
                    t.TransactionType = reader["TransactionType"].ToString();

                    list.Add(t);
                }
            }

            return Ok(list);
        }
    }
}