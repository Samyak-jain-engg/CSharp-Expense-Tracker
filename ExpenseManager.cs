using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Linq;

class ExpenseManager
{
    private List<Expense> expenses = new List<Expense>();

    public void AddExpense(Expense expense)
    {
        expenses.Add(expense);
        
    }

    public void DisplayExpense()
    {
        if(expenses.Count ==0)
        {
            Console.WriteLine("No Expenses found");
            return;
        }

        foreach(Expense  expenses in expenses)
        {
            Console.WriteLine(
                $"ID :{expenses.Id},"+
                $"Categary :{expenses.Category},"+
                $"Description :{expenses.Description},"+
                $"Amount :{expenses.Amount},"+
                $"Date :{expenses.Date:dd-MM-yyyy}"
            );
            
        }
    }

    public decimal CalculateTotal()
    {
        decimal total = 0;

        foreach(Expense expense in expenses)
        {
            total +=expense.Amount;
        }
        return total;
    }
    public void SearchByCategory(string Categary)
    {
        bool found  =false;

        foreach(Expense expense in expenses)
        {
            if(expense.Category.Equals(Categary,StringComparison.OrdinalIgnoreCase))
            {
                 Console.WriteLine(
                $"ID: {expense.Id}, " +
                $"Description: {expense.Description}, " +
                $"Amount: ₹{expense.Amount}, " +
                $"Date: {expense.Date:dd-MM-yyyy}");

            found = true;   
            }
        }

        if(!found)
        {
            Console.WriteLine("No Expenses found in this category");
        }
    }

    public void DeleteExpenses(int id)
    {
        Expense ? expenseToDelete = expenses.Find(e => e.Id == id);

        if(expenseToDelete == null)
        {
            Console.WriteLine("Expenses not Found ");
            return;
        }

        expenses.Remove(expenseToDelete);

        Console.WriteLine("Expenses deleted successfully");

    }

    private readonly string  filepath = "expenses.json";

    public void SaveExpenses()
    {
        try
        {
        string json = JsonSerializer.Serialize(expenses,new JsonSerializerOptions{WriteIndented = true});

        File.WriteAllText(filepath,json);

        Console.WriteLine("Expenses saved successfully");
            
        }
        catch(IOException ex)
        {
            Console.WriteLine($"File error : {ex.Message}");
        }
        catch(UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Access error :- {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");

        }

    }

    public void LoadExpenses()
    {
        try
        {
            if(!File.Exists(filepath))
            {
                Console.WriteLine("No saved expenses Found. starting fresh");
                return;
            }
            string json = File.ReadAllText(filepath);

            List<Expense>? loadedExpenses = JsonSerializer.Deserialize<List<Expense>>(json);

            if(loadedExpenses !=null)
            {
                expenses = loadedExpenses;
                Console.WriteLine("Expenses add successfully");
            }
        }
        catch(JsonException ex)
        {
            Console.WriteLine($"Invalid Json file : {ex.Message}");
        }

        catch(IOException ex)
        {
            Console.WriteLine($"File Error :{ex.Message}");
        }
        catch(UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Access error :{ex.Message}");
        }
    }

    public int GetNextId()
{
    if (expenses.Count == 0)
    {
        return 1;
    }

    return expenses.Max(e => e.Id) + 1;
}
}