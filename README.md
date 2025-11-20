# Student Management System

This repository contains a C# project for a simple student management system.

## Project Structure
- `stu_management_sys.csproj`: Project file with dependencies
- `stu_management_sys.sln`: Solution file
- `Program.cs`: Main entry point

## Dependencies
All dependencies are managed via NuGet and listed in `stu_management_sys.csproj`.

## Features
This project supports the following features:
- **Add Student:** Add a new student to the list.
- **List All Students:** View all students currently in the system.
- **Search Student:** Find a student by name or ID.
- **Delete Student:** Remove a student from the list.

## How to Build and Run

1. **Build the Project:**
   ```powershell
   dotnet new console -o stu_management_sys
   ```
2. **Run the Project:**
   ```powershell
   dotnet run
   ```

## Deployment
To deploy this project on GitHub:
- Include the following files:
  - `stu_management_sys.csproj`
  - `stu_management_sys.sln`
  - `Program.cs`
- Exclude the `bin/` and `obj/` folders from version control (see below).

## .gitignore
Add a `.gitignore` file with the following content:
```
# Ignore build output
bin/
obj/
*.user
*.suo
*.vs
.vscode/
```

## License
Specify your license here.
