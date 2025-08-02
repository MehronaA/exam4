using System;
using System.Dynamic;

namespace Infrastructure.Services;

public static class UtilityService
{
    public static string FormatDate(DateTime date)
    {
        var stringed = date.ToString("dd.MM.yyyy");
        return stringed;
    }
    public static bool ValidateEmail(string email)
    {
        var at = email.Contains('@');
        var dot = email.Contains('.');
        if (at == true && dot == true) return true;
        else return false;
    }
    public static string FormatCustomerName(string name)
    {
        name = name.ToLower();
        string newString = "";
        var firstLetter = name[0].ToString().ToUpper();
        newString += firstLetter;
        for (int i = 1; i < name.Length; i++)
        {
            newString += name[i];
        }
        return newString;

    }
}
