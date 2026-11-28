# AutomationExercise Test Framework

A simple Playwright .NET + NUnit framework with Page Object Model for UI tests and RestSharp for API tests.

## Prerequisites

- Git
- .NET 10 SDK
- Node.js and npm
- Internet access
- Microsoft Edge or Chromium

## Setup

**Clone the public repository and open the project directory:**
---------------------------------------------------------------------

git clone https://github.com/srini1502/Srini_AutomationAssessment.git

cd AutomationExercise
----------------------------------------------------------------------
Restore/build and install the Playwright browser from PowerShell:

```powershell
dotnet restore
dotnet build
& bin\Debug\net10.0\playwright.ps1 install
------------------------------------------------------------------------

**Command Prompt** (the script runs in PowerShell internally):

powershell -NoProfile -ExecutionPolicy Bypass -File ".\run-tests.ps1" -ProductName "Jeans"
powershell -NoProfile -ExecutionPolicy Bypass -File ".\run-tests.ps1" -ApiOnly -ProductName "Jeans"
powershell -NoProfile -ExecutionPolicy Bypass -File ".\run-tests.ps1" -UiOnly -ProductName "Blue Top"
------------------------------------------------------------------------------------------------------------
**Direct NUnit execution:**

dotnet test
dotnet test --filter "FullyQualifiedName~AutomationExercise.Tests.ApiTests"
dotnet test --filter "FullyQualifiedName~AutomationExercise.Tests.UiTests"
----------------------------------------------------------------------------------------------------------

The Allure HTML generator runs through `npx`, so no global Allure installation is required.

VS Code automatically saves changed project files 1 second after editing through `.vscode/settings.json` (`files.autoSave: afterDelay`).

## Configuration

The default URLs are stored in `appsettings.json`:

```json
{
  "BaseUrl": "https://automationexercise.com",
  "ApiBaseUrl": "https://automationexercise.com/api"
}
```

Edit this file to change an environment URL. Environment variables are optional overrides:

```powershell
$env:BASE_URL="https://automationexercise.com"
$env:API_BASE_URL="https://automationexercise.com/api"
```

## Run

The recommended script cleans old outputs, runs .NET/NUnit tests, creates a TRX report and Allure HTML report, and opens Allure in the browser.

**PowerShell** (from the project directory):

```powershell
# Interactive Y/N prompt. Answer Y to enter a new product name.
.\run-tests.ps1

# Pass the product directly; no Y/N prompt and no source-file edit
.\run-tests.ps1 -ProductName "Jeans"
.\run-tests.ps1 -ApiOnly -ProductName "Jeans"
.\run-tests.ps1 -UiOnly -ProductName "Jeans"
.\run-tests.ps1 -NoOpenReport -UiOnly -ProductName "Jeans"

# Custom NUnit filter remains available
.\run-tests.ps1 -Filter "FullyQualifiedName~AutomationExercise.Tests.ApiTests" -ProductName "Jeans"
.\run-tests.ps1 -Filter "FullyQualifiedName~AutomationExercise.Tests.UiTests" -ProductName "Jeans"
```

`-ProductName` is optional. If omitted, the script asks:

```text
Do you want to update the product name from the default 'Blue Top'? (Y/N)
```

- Answer `Y` to enter a replacement product name.
- Answer `N`, press Enter, or enter any other value to keep `Blue Top`.
- Exact API class name: `AutomationExercise.Tests.ApiTests` (`APITests` is normalized automatically).
- Exact UI class name: `AutomationExercise.Tests.UiTests` (`uiTests` and `AutomationExercise.Test.UiTests` are normalized automatically).
- Passing `-ProductName "Jeans"` bypasses the Y/N prompt.

The selected value is passed to both API/UI product tests through the `PRODUCT_NAME` environment variable.



If `PRODUCT_NAME` is not set, direct NUnit runs default to `Blue Top`.

## Reports and screenshots

Every run closes any previous Allure report window and removes old `TestResults`, `Screenshots`, `allure-results`, `allure-report`, and Playwright report directories before testing.

| Output | Location |
|---|---|
| NUnit/TRX log | `TestResults\automationexercise-tests.trx` |
| Allure raw results | `allure-results\` |
| Allure HTML report | `allure-report\index.html` |
| Failed UI screenshots | `Screenshots\` |

- UI screenshots are created only after failed UI tests and attached to NUnit and Allure.
- Failed Allure results show a concise reason (for example, HTTP status 0 or browser connection reset), while omitting assertion code and NUnit stack traces.
- Allure descriptions identify the product search or API/UI validation performed.
- Allure steps display named UI/API validation messages in the report.
- Allure is generated as one HTML file, so it opens directly in the browser without a temporary server or fetch requests.
- Use `-NoOpenReport` to skip opening the browser.
- Report and screenshot folders are excluded from Git; never commit credentials or private UI data.

After a direct `dotnet test`, generate/open Allure manually:

```cmd
npx --yes allure-commandline@latest generate allure-results --clean --single-file -o allure-report
start "" "allure-report\index.html"
```

## Final project structure

```text
AutomationExercise/
├── .github/
│   └── workflows/
│       └── playwright.yml
├── .vscode/
│   └── settings.json
├── Api/
│   └── ProductApiClient.cs
├── Pages/
│   ├── BasePage.cs
│   ├── CartPage.cs
│   ├── HomePage.cs
│   └── ProductsPage.cs
├── tests/
│   ├── ApiTests.cs
│   ├── TestRunSetup.cs
│   └── UiTests.cs
├── .gitignore
├── allureConfig.json
├── appsettings.json
├── AutomationExercise.Tests.csproj
├── Configuration.cs
├── README.md
└── run-tests.ps1
```

Generated folders are created only during execution and are excluded from Git:

- `TestResults/`: TRX results
- `Screenshots/`: failed UI screenshots
- `allure-results/`: Allure source results
- `allure-report/`: single-file Allure HTML report
