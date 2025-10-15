# Calculator Application - Laboratory Exercise 1

This is a Windows Forms Calculator application implementing generic delegates and events as per the IT1907 Laboratory Exercise requirements.

## Project Structure

- `CalculatorClass.cs` - Contains the calculator logic with generic delegates
- `FrmCalculator.cs` - Windows Forms UI and event handling
- `Program.cs` - Application entry point
- `CalculatorApplication.csproj` - Project file

## Features Implemented

### Basic Requirements:

1. ✅ Generic delegate `Formula<T>` declared above the class
2. ✅ CalculatorClass with delegate variable of type double
3. ✅ GetSum() and GetDifference() methods
4. ✅ Event accessor CalculateEvent with console messages
5. ✅ FrmCalculator form with proper controls and properties
6. ✅ Button click event handling with proper delegate usage

### Challenge Exercise:

7. ✅ GetProduct() method for multiplication
8. ✅ GetQuotient() method for division with zero-division handling
9. ✅ Complete validation for all arithmetic operators
10. ✅ Proper delegate add/remove pattern for each operation

## Controls and Properties

| Control  | Name            | Properties               |
| -------- | --------------- | ------------------------ |
| TextBox  | txtBoxInput1    | Font Size: 12            |
| ComboBox | cbOperator      | Font: Consolas, Size: 12 |
| TextBox  | txtBoxInput2    | Font Size: 12            |
| Label    | lblDisplayTotal | Display area for results |
| Button   | btnEqual        | Font: Consolas, Size: 14 |

## How to Use in Visual Studio

1. Create a new Windows Forms App (.NET) project named "CalculatorApplication"
2. Replace the generated files with the provided code files
3. Set the startup form to `FrmCalculator`
4. Build and run the application

## Key Implementation Details

- **Generic Delegate**: `public delegate T Formula<T>(T arg1, T arg2);`
- **Event Handling**: Proper add/remove delegate pattern with console logging
- **Error Handling**: Division by zero and input validation
- **UI Layout**: Manual control positioning matching the requirements

## Console Output

The application will display messages in the console when delegates are added or removed:

- "Added the Delegate for [Operation]"
- "Removed the Delegate for [Operation]"

## Supported Operations

- Addition (+)
- Subtraction (-)
- Multiplication (\*)
- Division (/) with zero-division error handling
