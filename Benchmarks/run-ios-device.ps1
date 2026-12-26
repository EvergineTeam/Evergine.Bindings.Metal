<#
.SYNOPSIS
    Runs the iOS benchmark, or the examples, on a real device of BrowserStack App Automate and saves the results.

.DESCRIPTION
    Needs BROWSERSTACK_USERNAME and BROWSERSTACK_ACCESS_KEY in the environment. The .ipa is an artifact of the
    Benchmark or Examples workflow: it is not signed, because BrowserStack signs it again.

.EXAMPLE
    ./run-ios-device.ps1 -App MetalBench-net10.0.ipa -Device "iPhone 15" -OsVersion 17 -Output results/iphone15.csv

.EXAMPLE
    ./run-ios-device.ps1 -App MetalExamples-net10.0.ipa -Bundle com.evergine.metalexamples -Device "iPhone 17" -OsVersion 26 -Output examples.txt -Screenshot examples.png
#>
param(
    [Parameter(Mandatory = $true)][string]$App,
    [Parameter(Mandatory = $true)][string]$Device,
    [Parameter(Mandatory = $true)][string]$OsVersion,
    [Parameter(Mandatory = $true)][string]$Output,
    [string]$Bundle = "com.evergine.metalbench",
    [string]$Screenshot,
    [int]$TimeoutSeconds = 240
)

$ErrorActionPreference = "Stop"

$pair = "$($env:BROWSERSTACK_USERNAME):$($env:BROWSERSTACK_ACCESS_KEY)"
$headers = @{ Authorization = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes($pair)) }
$hub = "https://hub-cloud.browserstack.com/wd/hub"

$upload = Invoke-RestMethod -Method Post -Uri "https://api-cloud.browserstack.com/app-automate/upload" -Headers $headers -Form @{ file = Get-Item $App } -TimeoutSec 600
"App: $($upload.app_url)"

$capabilities = @{
    capabilities = @{
        alwaysMatch = @{
            platformName             = "ios"
            "appium:app"             = $upload.app_url
            "appium:deviceName"      = $Device
            "appium:platformVersion" = $OsVersion
            "appium:automationName"  = "XCUITest"
            "bstack:options"         = @{
                projectName = "Evergine.Bindings.Metal"
                buildName   = "Benchmark"
                sessionName = "$(Split-Path $App -Leaf), $Device, iOS $OsVersion"
                idleTimeout = 300
            }
        }
    }
}
$session = Invoke-RestMethod -Method Post -Uri "$hub/session" -Headers $headers -ContentType "application/json" -Body ($capabilities | ConvertTo-Json -Depth 10) -TimeoutSec 300
if ($session -is [string]) {
    $session = $session | ConvertFrom-Json -AsHashtable
}

$id = $session.sessionId ?? $session.value.sessionId
if (-not $id) {
    throw "BrowserStack did not return a session."
}

"Session: https://app-automate.browserstack.com/dashboard/v2/sessions/$id"

try {
    $results = $null
    $watch = [Diagnostics.Stopwatch]::StartNew()
    while (-not $results -and $watch.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        Start-Sleep -Seconds 3
        try {
            $body = @{ path = "@${Bundle}:documents/results.txt" } | ConvertTo-Json
            $file = Invoke-RestMethod -Method Post -Uri "$hub/session/$id/appium/device/pull_file" -Headers $headers -ContentType "application/json" -Body $body -TimeoutSec 60
            $results = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($file.value))
        }
        catch {
            $state = Invoke-RestMethod -Method Post -Uri "$hub/session/$id/execute/sync" -Headers $headers -ContentType "application/json" -Body (@{ script = "mobile: queryAppState"; args = @(@{ bundleId = $Bundle }) } | ConvertTo-Json -Depth 5) -TimeoutSec 60
            if ($state.value -eq 1) {
                throw "The application stopped before it left its results: it crashed."
            }
        }
    }

    if (-not $results) {
        throw "No results after $TimeoutSeconds s."
    }

    $status, $rows = $results -split "\r?\n", 2
    New-Item -ItemType Directory -Force (Split-Path ([IO.Path]::GetFullPath($Output))) | Out-Null
    Set-Content -Path $Output -Value ("# hardware: $Device, iOS $OsVersion`n" + $rows)
    "$status after $([int]$watch.Elapsed.TotalSeconds) s: $Output"
    if ($Screenshot) {
        $image = Invoke-RestMethod -Uri "$hub/session/$id/screenshot" -Headers $headers -TimeoutSec 60
        [IO.File]::WriteAllBytes([IO.Path]::GetFullPath($Screenshot, $PWD.Path), [Convert]::FromBase64String($image.value))
    }

    if ($status -ne "DONE") {
        throw $rows
    }
}
finally {
    Invoke-RestMethod -Method Delete -Uri "$hub/session/$id" -Headers $headers | Out-Null
}
