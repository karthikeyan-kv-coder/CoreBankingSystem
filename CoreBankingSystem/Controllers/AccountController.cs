using CoreBankingSystem.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace CoreBankingSystem.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        private string connectionString =
             ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users WHERE Username=@Username AND PasswordHash=@Password AND IsActive=1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", model.Username);
                cmd.Parameters.AddWithValue("@Password", model.Password);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string role = reader["Role"].ToString();

                    Session["Username"] = model.Username;
                    Session["Role"] = role;

                    if (role == "Admin")
                        return RedirectToAction("AdminDashboard");

                    if (role == "Manager")
                        return RedirectToAction("ManagerDashboard");

                    if (role == "Teller")
                        return RedirectToAction("TellerDashboard","Teller");
                }
            }

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        public ActionResult AdminDashboard()
        {
            if (Session["Username"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        public ActionResult ManagerDashboard()
        {
            if (Session["Username"] == null || Session["Role"].ToString() != "Manager")
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }   
    }
}