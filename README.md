#  C# File-Based Expense Tracker

A console-based Expense Tracker built using **C# and .NET** that helps users manage daily expenses and store data persistently using JSON file handling.

This project was developed to practice object-oriented programming, collections, file handling, JSON serialization, exception handling, and input validation in C#.

##  Features

- **Add Expenses** — Record expenses with an ID, amount, category, description, and date.
- **View All Expenses** — Display all recorded expenses.
- **Calculate Total** — Calculate total spending across expenses.
- **Search by Category** — Find expenses by category, such as Food, Travel, or Shopping.
- **Delete Expenses** — Remove an expense using its ID.
- **JSON Data Persistence** — Save and load expense records using `expenses.json`.
- **Input Validation** — Handle invalid amounts and IDs.
- **Exception Handling** — Handle file-related errors and invalid JSON data.

## 🛠️ Technologies Used

- C#
- .NET Console Application
- `List<T>` Collections
- File Handling (`System.IO`)
- JSON Serialization and Deserialization (`System.Text.Json`)
- Exception Handling
- Object-Oriented Programming (OOP)

## 📁 Project Structure

```text
CSharp-Expense-Tracker/
├── Program.cs
├── Expense.cs
├── ExpenseManager.cs
├── ExpenseTracker.csproj
├── expenses.json
├── .gitignore
└── README.md
```

**File descriptions:**

- `Program.cs` — Contains the interactive console menu and user input handling.
- `Expense.cs` — Defines the Expense class and its properties.
- `ExpenseManager.cs` — Manages expenses, including adding, displaying, searching, deleting, calculating totals, and saving/loading data.
- `expenses.json` — Stores expense data in JSON format.
- `ExpenseTracker.csproj` — Contains project configuration.

##  Prerequisites

Before running the project, install the [.NET SDK](https://dotnet.microsoft.com/download).

Verify your installation:

```bash
dotnet --version
```

##  How to Run

**1. Clone the repository**

```bash
git clone https://github.com/Samyak-jain-engg/CSharp-Expense-Tracker.git
```

**2. Navigate to the project directory**

```bash
cd CSharp-Expense-Tracker
```

**3. Restore dependencies**

```bash
dotnet restore
```

**4. Build the project**

```bash
dotnet build
```

**5. Run the application**

```bash
dotnet run
```

##  Application Menu

The application provides an interactive command-line menu similar to the following:

```text
========== EXPENSE TRACKER ==========

1. Add Expense
2. View All Expenses
3. Calculate Total Expenses
4. Search by Category
5. Delete Expense
6. Exit

Enter your choice:
```

Select an option and follow the prompts to manage expenses.

##  Data Storage

The application uses JSON serialization to convert expense objects into JSON and save them in `expenses.json`.

When the application starts, it can load previously saved expenses from the file. This allows expense records to persist after the program closes.

Example JSON structure:

```json
[
  {
    "Id": 1,
    "Category": "Food",
    "Description": "Lunch",
    "Amount": 150.50,
    "Date": "2026-12-20T00:00:00"
  }
]
```

The example is illustrative; the exact JSON format depends on the application's serialization settings.

##  Key Learning Outcomes

Through this project, I practised:

- Creating classes, objects, and properties in C#.
- Managing collections using `List<T>`.
- Implementing reusable methods.
- Reading and writing files.
- Working with JSON serialization and deserialization.
- Validating user input.
- Handling exceptions and common runtime errors.
- Building a persistent console application.

##  Future Improvements

- Add monthly and category-wise expense reports.
- Support editing existing expenses.
- Add date-range filtering.
- Integrate a database such as SQL Server or MySQL.
- Build a graphical user interface using Windows Forms or WPF.

##  Author

**Samyak Rajendra Jain**

B.Tech Computer Science and Engineering Student

- GitHub: [Samyak-jain-engg](https://github.com/Samyak-jain-engg)
- LinkedIn: [Connect with me](https://www.linkedin.com/in/samyak-jain-981a72357/)

---

⭐ If you find this project useful, feel free to explore the repository and share your feedback.

*Built as part of my journey to learn C# and .NET through hands-on projects.*
