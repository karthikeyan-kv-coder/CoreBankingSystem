using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Http;
using CoreBankingSystem.Models;

namespace CoreBankingSystem.Controllers
{
    public class CustomerApiController : ApiController
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: api/customerapi
        public IHttpActionResult GetCustomers()
        {
            List<object> list = new List<object>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT CIFNumber, FullName, Phone FROM Customer";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new
                    {
                        CIFNumber = reader["CIFNumber"],
                        Name = reader["FullName"],
                        Phone = reader["Phone"]
                    });
                }
            }

            return Ok(list);
        }

        // POST: api/customerapi
        [HttpPost]
        public IHttpActionResult CreateCustomer(Customer customer)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Customer
                (FullName,PAN,Aadhaar,Phone,Email,DateOfBirth,BranchId)
                VALUES
                (@FullName,@PAN,@Aadhaar,@Phone,@Email,@DateOfBirth,@BranchId)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", customer.FullName);
                cmd.Parameters.AddWithValue("@PAN", customer.PAN);
                cmd.Parameters.AddWithValue("@Aadhaar", customer.Aadhaar);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@DateOfBirth", customer.DateOfBirth);
                cmd.Parameters.AddWithValue("@BranchId", customer.BranchId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Ok("Customer Created Successfully");
        }
    }
}