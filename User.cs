using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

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

    static int _userIdCounter = 100;
    private int _userId;
    public int UserId
    {
        get { return _userId; }
        private set;

    }
    protected User(string username, string pincode)
    {
        Username = username;
        _pincode = pincode;
        _userIdCounter++;
        _userId = _userIdCounter;
    }

    public override string ToString()
    {
        return $"User ID: {_userId}\nAnvändarnamn: {Username}\nRoll: Användare\n";
    }
}



