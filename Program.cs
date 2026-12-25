ExpenseManager manager = new ExpenseManager();

manager.LoadExpenses();

bool running = true;

while (running)
{
    Console.WriteLine("\n ========== Expenses Tracker =======");
    Console.WriteLine("1.Add Expenses");
    Console.WriteLine("2. view All Expenses");
    Console.WriteLine("3. calculate total expenses");
    Console.WriteLine("4. search by category");
    Console.WriteLine("5. Delete Expenses");
    Console.WriteLine("6. Exit");

    Console.WriteLine("Enter Your choice");
    string ? choice = Console.ReadLine();

    switch(choice)
    {
        case "1":
            
            Console.Write("Enter amount: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount)
                || amount <= 0)
            {
                Console.WriteLine("Please enter a valid amount greater than zero.");
                break;
            }

            Console.Write("Enter category: ");
            string categoryInput = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(categoryInput))
            {
                Console.WriteLine("Category cannot be empty.");
                break;
            }

            Console.Write("Enter description: ");
            string description = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Description cannot be empty.");
                break;
            }

            Expense newExpense = new Expense
            {
                Id = manager.GetNextId(),
                Amount = amount,
                Category = categoryInput.Trim(),
                Description = description.Trim(),
                Date = DateTime.Today
            };

            manager.AddExpense(newExpense);
            manager.SaveExpenses();
            break;
            

        case "2":
            manager.DisplayExpense();
            break;

        case "3":
            Console.WriteLine($"Total expenses are :{manager.CalculateTotal()}");
            break;

        case "4":
            Console.Write("Enter the category");
            string category =Console.ReadLine() ?? " ";
            manager.SearchByCategory(category);
            break;

        case "5":
            Console.Write("Enter expenses ID to delete");

            if(int.TryParse(Console.ReadLine(),out int id))
            {
                manager.DeleteExpenses(id);
                manager.SaveExpenses();
            }
            else
            {
                Console.WriteLine("Invalid Id");
            }
            break;

        case "6":
            manager.SaveExpenses();
            running = false;
            Console.WriteLine("Thanku  for using expenses Tracker!");
            break;

        default:
            Console.WriteLine("Invalid choice, Try again");
            break;
    }

}