CREATE TABLE Users (
    UserID INTEGER PRIMARY KEY,
    Username TEXT UNIQUE NOT NULL,
    Salt TEXT NOT NULL,
    PasswordHash TEXT NOT NULL
);

CREATE TABLE Transactions (
    TransactionID INTEGER PRIMARY KEY,
    Amount INTEGER NOT NULL CHECK (Amount > 0),
    Date TEXT NOT NULL,
    Type TEXT NOT NULL CHECK (Type IN ('Income', 'Expense')),
    Category TEXT NOT NULL,
    Description TEXT
);

CREATE TABLE Budgets (
    BudgetID INTEGER PRIMARY KEY,
    Amount INTEGER NOT NULL CHECK (Amount > 0),
    Month INTEGER NOT NULL CHECK (Month BETWEEN 1 AND 12),
    Year INTEGER NOT NULL,
    UNIQUE (Month, Year)
);