using System;
using System.Collections.Generic;

public class Expense
{
    public int Amount { get; set; }
    public string Category { get; set; }
    public DateTime Date { get; set; }

    public Expense(int amount, string category, DateTime date)
    {
        Amount = amount;
        Category = category;
        Date = date;
    }
}

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }

    public User(int userId, string userName, string password)
    {
        UserId = userId;
        UserName = userName;
        Password = password;
    }

    public bool Authenticate(string username, string password)
    {
        return UserName == username && Password == password;
    }
}

public class ExpenseTracker
{
    private List<Expense> expenses = new List<Expense>();
    private List<User> users = new List<User>();
    private User loggedInUser = null;
    private int monthlyLimit = 10000; // Example limit

    public void Register(string username, string password)
    {
        int newId = users.Count + 1;
        users.Add(new User(newId, username, password));
        Console.WriteLine("Registration successful.");
    }

    public void Login(string username, string password)
    {
        foreach (var user in users)
        {
            if (user.Authenticate(username, password))
            {
                loggedInUser = user;
                Console.WriteLine("Login successful.");
                return;
            }
        }
        Console.WriteLine("Invalid credentials.");
    }

    public void AddExpense(int amount, string category, DateTime date)
    {
        if (loggedInUser == null)
        {
            Console.WriteLine("Please login first.");
            return;
        }
        expenses.Add(new Expense(amount, category, date));
        Console.WriteLine("Expense added successfully.");
    }

    public void ViewAllExpenses()
    {
        foreach (var expense in expenses)
        {
            Console.WriteLine($"Amount: ₹{expense.Amount}, Category: {expense.Category}, Date: {expense.Date.ToShortDateString()}");
        }
    }

    public void SearchByCategory(string category)
    {
        var filtered = expenses.FindAll(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        foreach (var expense in filtered)
        {
            Console.WriteLine($"Amount: ₹{expense.Amount}, Date: {expense.Date.ToShortDateString()}");
        }
    }

    public void SearchByDateRange(DateTime start, DateTime end)
    {
        var filtered = expenses.FindAll(e => e.Date >= start && e.Date <= end);
        foreach (var expense in filtered)
        {
            Console.WriteLine($"Amount: ₹{expense.Amount}, Category: {expense.Category}, Date: {expense.Date.ToShortDateString()}");
        }
    }

    public void CalculateMonthlyTotal(int month, int year)
    {
        int total = 0;
        foreach (var expense in expenses)
        {
            if (expense.Date.Month == month && expense.Date.Year == year)
            {
                total += expense.Amount;
            }
        }
        Console.WriteLine($"Total expenses for {new DateTime(year, month, 1).ToString("MMMM yyyy")}: ₹{total}");
        if (total > monthlyLimit)
        {
            Console.WriteLine("Warning: Monthly spending exceeded the limit!");
        }
    }
}
