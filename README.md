# Budget Calculator

A simple Windows Forms application written in C# that demonstrates the use of a separate Class Library (DLL) to organize business logic.

## Description

The Budget Calculator allows users to enter monthly income and common expenses, then calculates:

- Total expenses
- Remaining income
- Savings percentage
- Budget status

Users are then able to export the data to a txt file.

## Screenshot

![Budget Calculator Screenshot](Images/Budget_Calculator_Screenshot.png)

## Solution Structure

```text
Budget_Calculator
│
├── Budget_Calculator_GUI
│   └── Windows Forms user interface
│
└── Budget_Calculator_Engine
    └── Class Library (DLL) containing budget calculations
```

## Features

- Monthly income tracking
- Expense tracking
- Automatic budget calculations
- Savings percentage calculation
- Budget status feedback

## Technologies Used

- C#
- .NET
- Windows Forms
- Class Libraries (DLLs)
- Visual Studio

## Purpose

This project was created for my MS539 Advanced Programming Concepts class at The University of Advancing Technology and demonstrates how a Windows Forms application can use a separate DLL to organize and reuse code.

## License

This project is licensed under the MIT License.
