using System;
using System.Collections.Generic;


namespace CodeMastersBank;
//liam requests
//user.IsLocked - method so that the user can check if their account is locked or not.
//user.FailedAttempts - method so that the user can check how many failed login attempts they have made.
//user.CheckPincode - method  so that the user can check if their pincode is correct or not.
//user.FailedAttempts++ - method so that the user can increment their failed login attempts by 1.

public abstract class User
{

    public string Username { get; private set; }
    private string _pincode;
    private bool _isLocked;

    public bool IsLocked
    {
        get { return _isLocked; }
        set { _isLocked = value; }
    }
    private int _failedAttempts;
    public int FailedAttempts
    {
        get { return _failedAttempts; }
        set { _failedAttempts = value; }
    }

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
    public bool CheckPincode(string pincode)
    {
        if(pincode != _pincode)
        {
            return false;
        }
        else
        {
            return true;
        }
        
    }

    public bool LogOut()
    {
        return true;
    }
    public override string ToString()
    {
        return $"User ID: {_userId}\nAnvändarnamn: {Username}\nRoll: Användare\n";
    }
}
    



