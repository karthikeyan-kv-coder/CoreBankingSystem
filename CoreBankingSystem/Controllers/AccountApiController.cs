using CoreBankingSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace CoreBankingSystem.Controllers
{
    public class AccountApiController : ApiController
    {
        string connectionString =
        ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: api/accountapi
        [HttpGet]
        public IHttpActionResult GetAccounts()
        {
            List<object> accounts = new List<object>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT AccountNumber, CIFNumber, Balance FROM Account";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    accounts.Add(new
                    {
                        AccountNumber = reader["AccountNumber"],
                        CIFNumber = reader["CIFNumber"],
                        Balance = reader["Balance"]
                    });
                }
            }

            return Ok(accounts);
        }

        // POST: api/accountapi
        [HttpPost]
        public IHttpActionResult CreateAccount(Account account)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Account
                (CIFNumber,BranchId,AccountType,Balance)
                VALUES
                (@CIFNumber,@BranchId,@AccountType,@Balance)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CIFNumber", account.CIFNumber);
                cmd.Parameters.AddWithValue("@BranchId", account.BranchId);
                cmd.Parameters.AddWithValue("@AccountType", account.AccountType);
                cmd.Parameters.AddWithValue("@Balance", account.Balance);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Ok("Account Created Successfully");
        }
    }
}