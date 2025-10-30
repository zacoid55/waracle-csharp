## Running the Tests

### 1. Install Dependencies

```bash
dotnet restore
```

### 2. Install Playwright Browsers

```bash
dotnet run --project . -- install
```

Or:

```bash
playwright install
```

### 3. Run Tests

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test class
dotnet test --filter "ClassName=LoginsTests"

# Run with specific browser
dotnet test -- --project=chromium
```