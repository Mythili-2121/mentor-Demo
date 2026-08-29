<<<<<<< Updated upstream
﻿using Microsoft.AspNetCore.Mvc;
=======
﻿using mentor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Reflection;
>>>>>>> Stashed changes

namespace mentor.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
<<<<<<< Updated upstream
=======

>>>>>>> Stashed changes
        public IActionResult Login()
        {
            return View();
        }
<<<<<<< Updated upstream
=======

>>>>>>> Stashed changes
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegisterPost()
        {
<<<<<<< Updated upstream
            return View();
        }
=======
            if (!ModelState.IsValid)
            {
                return View("Register", regModel);
            }
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = @"Data Source = NIRTHIK\SQLEXPRESS; Initial Catalog = MentorApplicationDB; Integrated Security = True; Persist Security Info = False; Encrypt = false; TrustServerCertificate = True;";
                conn.Open();
                string query = $"INSERT INTO Users (FirstName, LastName, Email,PhoneNumber ,PasswordHash) VALUES ('{regModel.FirstName}','{regModel.LastName}','{regModel.Email}','{regModel.Phone}','{regModel.Password}')";
                SqlCommand cmd = new SqlCommand(query, conn);
                int userId =1;
                HttpContext.Session.SetInt32("UserId", userId);

                HttpContext.Session.SetString(
                    "UserName",
                    regModel.FirstName);
    
                   
                return RedirectToAction("Profile");
                   
                }
            }
        
        
>>>>>>> Stashed changes
        public IActionResult ForgotPassword()
        {
            return View();
        }
        public IActionResult Logout()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Profile()
        {
            // Get logged-in user's ID from Session
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Profile profile = null;

            //string connectionString =
            //    _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(@"Data Source = NIRTHIK\SQLEXPRESS; Initial Catalog = MentorApplicationDB; Integrated Security = True; Persist Security Info = False; Encrypt = false; TrustServerCertificate = True;"))
            {
                con.Open();

                string query = @"
                    SELECT
                        UserId,
                        FirstName,
                        LastName,
                        Email,
                        PhoneNumber
                       
                    FROM Users
                    WHERE UserId = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            profile = new Profile
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),

                                FirstName =
                                    reader["FirstName"]?.ToString() ?? "",

                                LastName =
                                    reader["LastName"]?.ToString() ?? "",

                                Email =
                                    reader["Email"]?.ToString() ?? "",

                                PhoneNumber =
                                    reader["PhoneNumber"]?.ToString() ?? "",

                            };
                        }
                    }
                }
            }

            if (profile == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View(profile);    
        }
    }
}

        
    