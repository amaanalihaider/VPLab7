# Lab 7 - Menu Demonstrations

This project demonstrates all the menu concepts covered in Lab 7, including:

## Features Implemented

### 7.1 Main Menu (MenuStrip)
- **Modern approach using MenuStrip class**
- File menu with New, Open, and Exit options
- Format menu with Color, Font, and Style submenus
- About menu
- Keyboard shortcuts (Ctrl+N, Ctrl+O, Ctrl+X, F1)
- Access keys using ampersand (&) notation
- Menu separators
- Checkable menu items

### 7.2 Context Menu (ContextMenuStrip)
- Right-click context menu with formatting options
- Bold, Italic, Underline toggles
- Reset font option
- Demonstrates context-sensitive functionality

### 7.3 Programmatic Menu Creation
- **Legacy approach using MainMenu class**
- Demonstrates creating menus entirely in code
- Shows how to add event handlers programmatically
- Includes keyboard shortcuts and separators

### 7.4 Context Menu Programming
- Programmatic creation of context menus
- Checkable menu items with state management
- Event handling for popup menu items

## Project Structure

- `LauncherForm.cs` - Main launcher to choose demonstration type
- `MainForm.cs` - Modern MenuStrip demonstration
- `ProgrammaticMenuForm.cs` - Legacy MainMenu demonstration
- `Program.cs` - Application entry point

## How to Run

1. Open the solution in Visual Studio
2. Build and run the project
3. Choose between:
   - **Modern Menu**: Uses MenuStrip (recommended approach)
   - **Programmatic Menu**: Uses MainMenu (legacy approach)

## Key Learning Points

### Menu Enhancements Demonstrated:
1. **Check marks** - Used to show selected colors and fonts
2. **Shortcut keys** - Keyboard commands for quick access
3. **Access keys** - Underlined letters for keyboard navigation
4. **Separator bars** - Visual grouping of related commands

### Modern vs Legacy Approaches:
- **MenuStrip** (Modern): Better visual styling, easier designer support
- **MainMenu** (Legacy): Programmatic creation, older .NET Framework style

## Exercise 7.1 Solution

The project includes a complete implementation of Exercise 7.1, featuring:
- Color selection menu (Black, Blue, Red, Green)
- Font selection menu (Times New Roman, Courier New, Comic Sans MS)
- Style toggles (Bold, Italic)
- Proper checkmark management
- Font style toggling using XOR operations

## Usage Instructions

1. **Main Menu**: Use the menu bar to change text formatting
2. **Context Menu**: Right-click anywhere on the form for quick formatting options
3. **Keyboard Shortcuts**: Use Ctrl+N, Ctrl+O, etc. for quick access
4. **Access Keys**: Press Alt + underlined letter to access menu items

The sample text will update in real-time to show the selected formatting options.