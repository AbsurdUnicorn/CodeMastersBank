using System;
using System.Collections.Generic;


namespace CodeMastersBank;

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

    // Method that returns a boolean value when the pincode input is right or wrong.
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
    // Method returns true to confirm the users decision to log out.
    public bool LogOut()
    {
        return true;
    }
    public override string ToString()
    {
        return $"User ID: {_userId}\nAnvändarnamn: {Username}\nRoll: Användare\n";
    }
}
    



