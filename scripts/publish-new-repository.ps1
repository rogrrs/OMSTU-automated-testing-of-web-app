$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)
$OutputEncoding = [Console]::OutputEncoding
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Set-Location $root
$stage = $null

function Invoke-Git {
    param([string[]]$GitArgs)
    & git @GitArgs
    if ($LASTEXITCODE -ne 0) { throw "Git command failed (exit $LASTEXITCODE): git $($GitArgs -join ' ')" }
}

try {
    if (-not (Get-Command git -ErrorAction SilentlyContinue)) { throw 'Git is not installed or not in PATH.' }
    & git rev-parse --is-inside-work-tree 2>$null | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Project is not a Git working tree. Clone the project before publishing.' }
    & git rev-parse --verify 'HEAD^{commit}' 2>$null | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'No source commit found. Use a fresh clone of the project; do not remove .git before publishing.' }
    $config = Join-Path $root 'launchers\repository.txt'
    if (-not (Test-Path -LiteralPath $config -PathType Leaf)) { throw 'Missing launchers\repository.txt.' }
    $url = ([IO.File]::ReadAllText($config, [Text.Encoding]::UTF8)).Trim()
    if ($url -notmatch '^https://github\.com/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+(?:\.git)?/?$') {
        throw 'repository.txt must contain one GitHub HTTPS URL without credentials.'
    }
    $reportsRoot = Join-Path $root 'data\reports'
    if (-not (Test-Path -LiteralPath $reportsRoot -PathType Container)) { throw 'No report found. Run launchers\build_reports.bat first, or copy a completed report run into data\reports.' }
    $report = Get-ChildItem -LiteralPath $reportsRoot -Directory | ForEach-Object {
        $md = Join-Path $_.FullName 'Report.md'
        $docx = Join-Path $_.FullName 'Report.docx'
        if ((Test-Path -LiteralPath $md -PathType Leaf) -and (Test-Path -LiteralPath $docx -PathType Leaf)) { Get-Item -LiteralPath $md }
    } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $report) { throw 'No completed report with both Report.md and Report.docx found in data\reports.' }
    $runDir = $report.Directory.FullName
    $lines = [IO.File]::ReadAllLines($report.FullName, [Text.Encoding]::UTF8)
    $shots = New-Object 'System.Collections.Generic.List[object]'
    foreach ($line in $lines) {
        if ($line -match '^!\[[^\]]*\]\(((?:Lab[1-8]|Ind1)/screenshots/[^/\\]+\.png)\)\s*$') {
            $relative = $Matches[1]
            $parts = $relative -split '/'
            $name = $parts[2]
            if ($name -in @('.', '..') -or $name.IndexOfAny([IO.Path]::GetInvalidFileNameChars()) -ge 0) { throw "Invalid screenshot name: $name" }
            $source = Join-Path $runDir ($relative.Replace('/', '\'))
            if (-not (Test-Path -LiteralPath $source -PathType Leaf)) { throw "Report references a missing screenshot: $source" }
            $shots.Add([pscustomobject]@{ Work = $parts[0]; Name = [IO.Path]::GetFileNameWithoutExtension($name); Source = $source })
        }
    }
    if ($shots.Count -eq 0) { throw "No screenshots referenced by the report: $($report.FullName). Run a report with a working browser before publishing." }

    Write-Host "Checking that the target repository is empty: $url"
    $remoteRefs = @(& git ls-remote --refs -- $url)
    if ($LASTEXITCODE -ne 0) { throw 'Could not access the target repository. Check the URL, GitHub access and network.' }
    if ($remoteRefs.Count -gt 0) { throw 'The target repository is not empty (branches or tags exist). Nothing was pushed.' }

    $stage = Join-Path ([IO.Path]::GetTempPath()) ('project-publication-' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $stage | Out-Null
    # Export only the committed project. Git archive never includes .git or untracked files.
    $archivePath = Join-Path ([IO.Path]::GetTempPath()) ('project-source-' + [guid]::NewGuid().ToString('N') + '.zip')
    try {
        Invoke-Git -GitArgs @('archive', '--format=zip', "--output=$archivePath", 'HEAD')
        Expand-Archive -LiteralPath $archivePath -DestinationPath $stage
    } finally {
        if (Test-Path -LiteralPath $archivePath) { Remove-Item -LiteralPath $archivePath -Force }
    }
    # Defensively exclude anything ignored, even if it was committed in the source.
    foreach ($file in @(Get-ChildItem -LiteralPath $stage -Recurse -Force -File)) {
        $relative = $file.FullName.Substring($stage.Length + 1).Replace('\', '/')
        & git check-ignore --no-index -q -- $relative
        $ignoreResult = $LASTEXITCODE
        if ($ignoreResult -eq 0) { Remove-Item -LiteralPath $file.FullName -Force }
        elseif ($ignoreResult -ne 1) { throw "Could not check ignore rules for: $relative" }
    }
    # The one local edit intentionally carried into the clean export is the target URL.
    $stageConfig = Join-Path $stage 'launchers\repository.txt'
    if (-not (Test-Path -LiteralPath $stageConfig -PathType Leaf)) { throw 'The committed project has no launchers\repository.txt. Update the clone before publishing.' }
    [IO.File]::WriteAllText($stageConfig, $url + "`n", (New-Object System.Text.UTF8Encoding($false)))
    $galleryRoot = Join-Path $stage 'screenshots\report'
    if (Test-Path -LiteralPath $galleryRoot) { throw 'screenshots\report already exists in the project; refusing to overwrite it.' }
    $readme = Join-Path $stage 'README.md'
    if (-not (Test-Path -LiteralPath $readme -PathType Leaf)) { throw 'README.md is missing.' }
    $gallery = New-Object 'System.Collections.Generic.List[string]'
    $gallery.Add('')
    $gallery.Add('## Скриншоты из отчёта')
    $gallery.Add('')
    $gallery.Add('Снимки показывают состояние браузера в конце тестов выбранного прогона. Отсутствие снимка не подтверждает успешное выполнение теста.')
    $gallery.Add('')
    foreach ($work in @('Lab1','Lab2','Lab3','Lab4','Lab5','Lab6','Lab7','Lab8','Ind1')) {
        if ($work -eq 'Ind1') { $heading = 'Самостоятельная работа № 1, вариант 9' }
        else { $heading = 'Лабораторная работа № ' + $work.Substring(3) }
        $gallery.Add('### ' + $heading)
        $gallery.Add('')
        $workShots = @($shots | Where-Object { $_.Work -eq $work })
        if ($workShots.Count -eq 0) { $gallery.Add('В выбранном отчёте снимки для этой работы отсутствуют.'); $gallery.Add(''); continue }
        $index = 0
        foreach ($shot in $workShots) {
            $index++
            $destinationDir = Join-Path $galleryRoot $work
            New-Item -ItemType Directory -Force -Path $destinationDir | Out-Null
            $filename = '{0:D3}.png' -f $index
            Copy-Item -LiteralPath $shot.Source -Destination (Join-Path $destinationDir $filename)
            $safeName = $shot.Name.Replace('`', "'").Replace('[', '(').Replace(']', ')')
            $gallery.Add('![' + $heading + ' — ' + $safeName + '](screenshots/report/' + $work + '/' + $filename + ')')
            $gallery.Add('')
            $gallery.Add('*' + $heading + ' — ' + $safeName + '.*')
            $gallery.Add('')
        }
    }
    $readmeText = [IO.File]::ReadAllText($readme, [Text.Encoding]::UTF8).TrimEnd()
    [IO.File]::WriteAllText($readme, $readmeText + "`r`n`r`n" + ($gallery -join "`r`n") + "`r`n", (New-Object System.Text.UTF8Encoding($false)))

    Push-Location $stage
    try {
        Invoke-Git -GitArgs @('init', '-b', 'main')
        Invoke-Git -GitArgs @('add', '--all')
        Write-Host "`nFiles to be published:"
        Invoke-Git -GitArgs @('status', '--short')
        Write-Host "`nReport: $($report.FullName)"
        Write-Host "Screenshots: $($shots.Count). Prepared README and images: $stage"
        Write-Host "Target: $url"
        Write-Host 'Review the prepared files and screenshots for personal data before publishing.'
        $answer = Read-Host 'Type PUBLISH to create the first commit and push to the empty repository'
        if ($answer -cne 'PUBLISH') { Write-Host 'Cancelled. Nothing was pushed.'; return }
        Invoke-Git -GitArgs @('commit', '-m', 'Initial project version')
        Invoke-Git -GitArgs @('push', '--', $url, 'HEAD:refs/heads/main')
        Write-Host "Published to $url (branch main). Original project and its Git history were not modified."
    } finally { Pop-Location }
} catch {
    Write-Error $_
    exit 1
} finally {
    if ($stage -and (Test-Path -LiteralPath $stage)) { Write-Host "Prepared copy retained for review or retry: $stage" }
}
