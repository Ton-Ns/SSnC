## 1. Getting Started (After Cloning the Repo)

**Prerequisites:**
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- An IDE such as Visual Studio, Visual Studio Code, or Rider.

**Initial Setup:**
After you clone the repository to your local machine, open your terminal, navigate to the root directory of the project, and run the following commands to restore dependencies and build the solution:

```bash
# Restores all required .NET NuGet packages
dotnet restore

# Builds the entire solution to ensure everything compiles correctly
dotnet build
```

## 2. How to Run

**1. Configuration:**

The application uses an `appsettings.json` file inside the `TextFilterApp` folder to configure its working directories. By default, it will create and use:
- **Input Folder** (`Input/`): Drop your raw text files here for processing.
- **History Folder** (`History/`): The original file is moved here after it has been completely read.
- **Output Folder** (`Output/`): The system writes the final filtered text here as `<OriginalName>-result.txt`.

**2. Running the Application:**

Navigate to the project directory and start the application. It runs continuously, watching the input folder for new files. You do not need to pass any arguments!

```bash
cd TextFilterApp
dotnet run
```

Once the application is running:
1. Place a `.txt` file into the `Input` folder.
2. The application will automatically read the file, run the filters, and print the results to the console.
3. The original file is safely moved to the `History` folder.
4. The output result is saved precisely in the `Output` folder.

**3. Running the Tests:**

Navigate to the tests directory and run the `dotnet test` command to execute the unit tests.

```bash
cd TextFilterApp.Tests
dotnet test
```
