using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SecureLoginApp.Models;
using SecureLoginApp.Config;
using Microsoft.Identity.Client;

namespace SecureLoginApp.Services
{
  
  public class SqlStorageService
  {
    private readonly DbConfig dbconfig = new DbConfig();

    public List<User> LoadUsers()
    {

      var users = new List<User>();

      using (var conn = dbconfig.GetConnection())
      {
        conn.Open();

        string query = "SELECT Id, Usename, Passwords, IsLocked, FailedAttempt,UserType FROM Users ";

        using (var cmd = new SqlCommand(query, conn))

        using (var reader = cmd.ExecuteReader())
        {
          while (reader.Read())
          {
            string username = reader.GetString(1);
            string password = reader.GetString(2);
            bool isLocked = reader.GetBoolean(3);
            int failedAttempts = reader.GetInt32(4);
            string type = reader.GetString(5);

            User user;
            if (type.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
              user = new AdminUser(username, password);
            }
            else
            {
              user = new RegularUser(username, password);
            }

            user.islocked = isLocked;
            user.failedattempts = failedAttempts;
            users.Add(user);

          }

        }

      }
      return users;

    }
    public void SaveUser(User user)
    {
      using (var conn = dbconfig.GetConnection())
      {
        conn.Open();

        string query = @"INSERT INTO USERS(Usename, Passwords, IsLocked, FailedAttempt, UserType) VALUES(@username, @password, @isLocked, @failedAttempts,@userType)";

        using (var cmd = new SqlCommand(query, conn))
        {
          cmd.Parameters.AddWithValue("@username", user.username);
          cmd.Parameters.AddWithValue("@password", user.password);
          cmd.Parameters.AddWithValue("@isLocked", user.islocked);
          cmd.Parameters.AddWithValue("@failedAttempts", user.failedattempts);
          cmd.Parameters.AddWithValue("@userType", user is AdminUser ? "Admin" : "Regular");

          cmd.ExecuteNonQuery();


        }

      }

    }

    public void UpdateUser(User user)
        {
            using (var conn = dbconfig.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE Users 
                                SET Passwords = @password, 
                                    IsLocked = @isLocked, 
                                    FailedAttempt = @failedAttempts, 
                                    UserType = @userType
                                WHERE Usename = @username";
                
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", user.username);
                    cmd.Parameters.AddWithValue("@password", user.password);
                    cmd.Parameters.AddWithValue("@isLocked", user.islocked);
                    cmd.Parameters.AddWithValue("@failedAttempts", user.failedattempts);
                    cmd.Parameters.AddWithValue("@userType", user is AdminUser ? "Admin" : "Regular");
                    cmd.ExecuteNonQuery();
                }
            }
        }
    
    public void SaveUsers(List<User> users)
    {
      using(var conn = dbconfig.GetConnection())
      {

        conn.Open();
        foreach(var user in users)
        {
          string query = @"INSERT INTO USERS(Usename, Passwords, IsLocked, FailedAttempt, UserType) VALUES(@username, @password, @isLocked, @failedAttempts,@userType)";
          
          using (var cmd = new SqlCommand(query, conn))
        {
          cmd.Parameters.AddWithValue("@username", user.username);
          cmd.Parameters.AddWithValue("@password", user.password);
          cmd.Parameters.AddWithValue("@isLocked", user.islocked);
          cmd.Parameters.AddWithValue("@failedAttempts", user.failedattempts);
          cmd.Parameters.AddWithValue("@userType", user is AdminUser ? "Admin" : "Regular");

          cmd.ExecuteNonQuery();


        }
        }
      }
    }

  }
}
