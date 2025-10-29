using System;
using System.Collections.Generic;
using SecureLoginApp.Models;

namespace SecureLoginApp.Services {

  public class UserService {

    private List<User> users;
    private SqlStorageService storage;

    public UserService() {
      storage = new SqlStorageService();
      users = storage.LoadUsers(); // Load users from file
    }

    public List<User> GetAllUsers() {
      return users;
    }

    public void AddUser(User user) {
    users.Add(user);
    storage.SaveUser(user); // save just the newly added user
    }




    public User? GetUserByUsername(string username)
    {
      foreach (var user in users)
      {
        if (user.username.Equals(username, StringComparison.OrdinalIgnoreCase))
        {
          return user;
        }
      }
      return null;
    }

    public void SaveUsers()
    {
      storage.SaveUsers(users); //save the entire list
    }
    
    public void UpdateUser(User user) {
    storage.UpdateUser(user);
}


    
  }
}
