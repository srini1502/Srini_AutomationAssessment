param(
    [string] $Filter,
    [string] $ProductName,
    [switch] $ApiOnly,
    [switch] $UiOnly,
    [switch] $NoOpenReport
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

if ([string]::IsNullOrWhiteSpace($ProductName)) {
    $defaultProductName = "Blue Top"
    $updateProduct = Read-Host "Do you want to update the product name from the default '$defaultProductName'? (Y/N)"

    if ($updateProduct.Trim().ToUpperInvariant() -eq "Y") {
        $enteredProductName = Read-Host "Enter the new product name"
        if (-not [string]::IsNullOrWhiteSpace($enteredProductName)) {
            $ProductName = $enteredProductName.Trim()
        } else {
            $ProductName = $defaultProductName
        }
    } else {
        $ProductName = $defaultProductName
    }
}

$env:PRODUCT_NAME = $ProductName.Trim()
Write-Host "Product parameter: $env:PRODUCT_NAME"

# Close leftover Allure report browser windows and server processes before every run.
Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class ReportWindow
{
    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder text, int count);
    [DllImport("user32.dll")]
    public static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
}
'@

[ReportWindow]::EnumWindows({
    param($handle, $lParam)
    if ([ReportWindow]::IsWindowVisible($handle)) {
        $title = New-Object System.Text.StringBuilder 512
        [ReportWindow]::GetWindowText($handle, $title, $title.Capacity) | Out-Null
        if ($title.ToString() -match "Allure") {
            [ReportWindow]::SendMessage($handle, 0x0010, [IntPtr]::Zero, [IntPtr]::Zero) | Out-Null
        }
    }
    return $true
}, [IntPtr]::Zero) | Out-Null

Get-CimInstance Win32_Process -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -match "^(node|java).*" -and $_.CommandLine -match "allure.*open" } |
    ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }

$artifactDirectories = @(
    "TestResults",
    "Screenshots",
    "allure-results",
    "allure-report",
    "test-results",
    "playwright-report",
    "blob-report"
)

foreach ($directory in $artifactDirectories) {
    $path = Join-Path $PSScriptRoot $directory
    if (Test-Path $path) {
        Remove-Item $path -Recurse -Force
    }
}

New-Item -ItemType Directory -Path (Join-Path $PSScriptRoot "TestResults") | Out-Null
New-Item -ItemType Directory -Path (Join-Path $PSScriptRoot "allure-results") | Out-Null

$testArguments = @(
    "test",
    "--results-directory",
    ".\TestResults",
    "--logger",
    "trx;LogFileName=automationexercise-tests.trx"
)

if ($ApiOnly) {
    $Filter = "FullyQualifiedName~AutomationExercise.Tests.ApiTests"
} elseif ($UiOnly) {
    $Filter = "FullyQualifiedName~AutomationExercise.Tests.UiTests"
}

if ($Filter) {
    $Filter = $Filter -replace '(?i)AutomationExercise\.Tests-uiTests', 'AutomationExercise.Tests.UiTests'
    $Filter = $Filter -replace '(?i)AutomationExercise\.Tests\.uiTests', 'AutomationExercise.Tests.UiTests'
    $Filter = $Filter -replace '(?i)AutomationExercise\.Test\.UiTests', 'AutomationExercise.Tests.UiTests'
    $Filter = $Filter -replace '(?i)AutomationExercise\.Tests-apiTests', 'AutomationExercise.Tests.ApiTests'
    $Filter = $Filter -replace '(?i)AutomationExercise\.Tests\.apiTests', 'AutomationExercise.Tests.ApiTests'

    Write-Host "NUnit filter: $Filter"
    $testArguments += @("--filter", $Filter)
}

& dotnet @testArguments
$testExitCode = $LASTEXITCODE

$allureResultFiles = @(Get-ChildItem -Path ".\allure-results" -Filter "*-result.json" -File -ErrorAction SilentlyContinue)
if ($allureResultFiles.Length -eq 0) {
    Write-Warning "No Allure test results were produced. HTML report generation and browser launch were skipped."
} else {
    & npx --yes allure-commandline@latest generate ".\allure-results" --clean --single-file -o ".\allure-report"
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "Allure HTML report generation failed."
    } elseif (-not $NoOpenReport) {
        $reportPath = Join-Path $PSScriptRoot "allure-report\index.html"

        try {
            Start-Process -FilePath $reportPath
            Write-Host "Allure single-file report opened in the browser."
        } catch {
            Write-Warning "The Allure report could not be opened: $($_.Exception.Message)"
        }
    }
}

Write-Host ""
Write-Host "Artifacts:"
Write-Host "  TRX report:       $PSScriptRoot\TestResults\automationexercise-tests.trx"
Write-Host "  Allure HTML:      $PSScriptRoot\allure-report\index.html"
Write-Host "  Failure captures: $PSScriptRoot\Screenshots"

exit $testExitCode
