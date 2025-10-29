using System;
using SecureLoginApp.Models;

namespace SecureLoginApp.Services{
  public class LoginService{
  private UserService userservice;
  private const int maxattempts = 3;

  public LoginService(UserService service){
  userservice = service;
  }

  public User Login(){
    Console.WriteLine("---------LOGIN----------");
    try{
      //take user input for username and password

      Console.WriteLine("Enter username:");
      string username = Console.ReadLine();
              
      Console.WriteLine("Enter password:");
        string password = Console.ReadLine();
      

      //find user
      User user = null;
      foreach(var u in userservice.GetAllUsers()){
        if(u.username.ToLower() == username.ToLower()){
        user = u;
        break;
        }
      }

      if(user == null){
      throw new Exception("User not found!");
      }

      //check if locked
      if(user.islocked){
      throw new Exception("Account is LOCKED! Contact admin.");
      }

      //verify password 
      if(user.password == password){

      //successful login
      user.failedattempts = 0;
      userservice.UpdateUser(user); 
      Console.WriteLine($"Login successful! Welcome {user.username}");
      return user;
      }
      
      else{

      //failed login
      user.failedattempts++;
      if(user.failedattempts >= maxattempts){
        user.islocked = true;
        userservice.UpdateUser(user); 
        throw new Exception($"Account LOCKED after {maxattempts} failed attempts!");
        }
      else{

          int remaining = maxattempts - user.failedattempts;
          userservice.UpdateUser(user); 
          throw new Exception($"Wrong password! Attempts remaining: {remaining}");
          }
       }
    }
    catch(Exception ex){
      Console.WriteLine($"Error: {ex.Message}");
      return null;
      
      
    }
      }
  }
}