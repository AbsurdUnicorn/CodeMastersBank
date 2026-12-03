using System;
using System.Collections.Generic;


namespace CodeMastersBank;

public abstract class User
{

    //liam requests
    //user.IsLocked - method so that the user can check if their account is locked or not.
    //user.FailedAttempts - method so that the user can check how many failed login attempts they have made.
    //user.CheckPincode - method  so that the user can check if their pincode is correct or not.
    //user.FailedAttempts++ - method so that the user can increment their failed login attempts by 1.

    public string Username { get; private set; }
    private string _pincode;
    private bool isLocked;
    private int failedAttempts;

    private static int _userIdCounter = 100;
    private int _userId;
    public int UserId
    {
        get { return _userId; }

    }
    protected User(string username, string pincode)
    {
        Username = username;
        _pincode = pincode;
        _userIdCounter++;
        _userId = _userIdCounter;
    }


    
    public void LogOut()
    {

    }
    public override string ToString()
    {
        return $"User ID: {_userId}\nAnvändarnamn: {Username}\nRoll: Användare\n";
    }
}



