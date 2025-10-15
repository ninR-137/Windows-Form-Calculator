# Calculator Application

## IT1907 - Laboratory Exercise 1
**Calculator Using Generic Delegate and Event**

### Description
A Windows Forms application that demonstrates the use of:
- Generic delegates
- Event accessors
- Basic arithmetic operations (+, -, *, /)

### How to Build
```bash
dotnet build
```

### How to Run
```bash
dotnet run
```

### Features
- Addition (+)
- Subtraction (-)
- Multiplication (*)
- Division (/)

### Project Structure
- **CalculatorClass.cs** - Contains the calculator logic with generic delegates and events
- **FrmCalculator.cs** - Main form with UI logic
- **FrmCalculator.Designer.cs** - Form designer code
- **Program.cs** - Application entry point

### Requirements
- .NET 6.0 or higher
- Windows OS (for Windows Forms)

### Usage
1. Enter the first number in the first textbox
2. Select an arithmetic operator (+, -, *, /) from the dropdown
3. Enter the second number in the second textbox
4. Click the "Calculate" button
5. The result will be displayed in the label

### Notes
- The application uses generic delegates (Formula<T>) to handle calculations
- Events are used to add/remove delegates before and after each calculation
- Console messages confirm when delegates are added or removed
