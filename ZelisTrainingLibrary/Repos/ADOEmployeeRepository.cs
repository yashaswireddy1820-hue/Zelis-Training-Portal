using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;
using Microsoft.Data.SqlClient;

namespace ZelisTrainingLibrary.Repos
{
    public class ADOEmployeeRepository : IEmployeeRepository
    {
        SqlConnection con;
        SqlCommand cmd;
        public ADOEmployeeRepository()
        {
            con = new SqlConnection();
            con.ConnectionString = @"data source=(localdb)\MSSQLLocalDB;database=ZelisTrainingDB;integrated security=true";
            cmd = new SqlCommand();
            cmd.Connection = con;
        }

        public void DeleteEmployee(int EmployeeId)
        {
            cmd.CommandText = "DELETE FROM Employee WHERE EmployeeId = @Id";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@Id", EmployeeId);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<Employee> GetAllEmployees()
        {
            cmd.CommandText = $"SELECT * FROM Employee";
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Employee> employees = new List<Employee>();
            while (reader.Read())
            {
                Employee emp = new Employee();
                emp.EmployeeId = (int)reader["EmployeeId"];
                emp.EmployeeName = (string)reader["EmployeeName"];
                emp.EmployeeDesignation = (string)reader["EmployeeDesignation"];
                emp.EmployeeEmail = (string)reader["EmployeeEmail"];
                emp.EmployeePhone = (string)reader["EmployeePhone"];
                employees.Add(emp);
            }
            con.Close();
            return employees;
        }

        public Employee GetEmployeeById(int eid)
        {
            cmd.CommandText = "SELECT * FROM Employee WHERE EmployeeId = @Id";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@Id", eid);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                Employee emp = new Employee();
                emp.EmployeeId = (int)reader["EmployeeId"];
                emp.EmployeeName = (string)reader["EmployeeName"];
                emp.EmployeeDesignation = (string)reader["EmployeeDesignation"];
                emp.EmployeeEmail = (string)reader["EmployeeEmail"];
                emp.EmployeePhone = (string)reader["EmployeePhone"];
                con.Close();
                return emp;
            }
            else
            {
                con.Close();
                throw new ZelisTrainingException("No such employee Id");
            }
        }

        private int GetNextEmployeeId()
        {
            cmd.CommandText = "SELECT ISNULL(MAX(EmployeeId), 0) + 1 FROM Employee";
            cmd.Parameters.Clear();
            con.Open();
            int nextId = (int)cmd.ExecuteScalar();
            con.Close();
            return nextId;
        }

        public void InsertEmployee(Employee employee)
        {
            employee.EmployeeId = GetNextEmployeeId();
            cmd.CommandText = "INSERT INTO Employee (EmployeeId, EmployeeName, EmployeeDesignation, EmployeeEmail, EmployeePhone) VALUES (@Id, @Name, @Desg, @Email, @Phone)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@Id", employee.EmployeeId);
            cmd.Parameters.AddWithValue("@Name", employee.EmployeeName);
            cmd.Parameters.AddWithValue("@Desg", employee.EmployeeDesignation);
            cmd.Parameters.AddWithValue("@Email", employee.EmployeeEmail);
            cmd.Parameters.AddWithValue("@Phone", employee.EmployeePhone);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateEmployee(int eid, Employee employee)
        {
            cmd.CommandText = "UPDATE Employee SET EmployeeName = @Name, EmployeeDesignation = @Desg, EmployeeEmail = @Email, EmployeePhone = @Phone WHERE EmployeeId = @Id";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@Name", employee.EmployeeName);
            cmd.Parameters.AddWithValue("@Desg", employee.EmployeeDesignation);
            cmd.Parameters.AddWithValue("@Email", employee.EmployeeEmail);
            cmd.Parameters.AddWithValue("@Phone", employee.EmployeePhone);
            cmd.Parameters.AddWithValue("@Id", eid);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}

