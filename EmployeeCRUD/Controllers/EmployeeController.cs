using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;


using System.Data;
using EmployeeCRUD.Models;

namespace EmployeeCRUD.Controllers
{

    //added comment to ckeck in githib
    public class EmployeeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public EmployeeController(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        // READ: List of Employees
        public IActionResult Employee()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Employee", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    employees.Add(new Employee
                    {
                        Id = (int)rdr["Id"],
                        Name = rdr["Name"].ToString(),
                        Email = rdr["Email"].ToString(),
                        Department = rdr["Department"].ToString(),
                        Salary = Convert.ToDecimal(rdr["Salary"])
                    });
                }
            }
            return View(employees);
        }

        // CREATE: GET
        public IActionResult Create() => View();

        // CREATE: POST
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Employee (Name, Email, Department, Salary) VALUES (@Name, @Email, @Department, @Salary)", con);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Employee");
        }

        // EDIT: GET
        public IActionResult Edit(int id)
        {
            Employee emp = new Employee();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Employee WHERE Id = @Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    emp.Id = (int)rdr["Id"];
                    emp.Name = rdr["Name"].ToString();
                    emp.Email = rdr["Email"].ToString();
                    emp.Department = rdr["Department"].ToString();
                    emp.Salary = Convert.ToDecimal(rdr["Salary"]);
                }
            }
            return View(emp);
        }

        // EDIT: POST
        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Employee SET Name=@Name, Email=@Email, Department=@Department, Salary=@Salary WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", emp.Id);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        // DELETE: GET
        public IActionResult Delete(int id)
        {
            Employee emp = new Employee();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Employee WHERE Id = @Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    emp.Id = (int)rdr["Id"];
                    emp.Name = rdr["Name"].ToString();
                    emp.Email = rdr["Email"].ToString();
                    emp.Department = rdr["Department"].ToString();
                    emp.Salary = Convert.ToDecimal(rdr["Salary"]);
                }
            }
            return View(emp);
        }

        // DELETE: POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE Id = @Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}
