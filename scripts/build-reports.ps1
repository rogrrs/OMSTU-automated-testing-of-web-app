$ErrorActionPreference = 'Stop'
# Native tools and Windows PowerShell must agree on UTF-8 for redirected output.
[Console]::InputEncoding = New-Object System.Text.UTF8Encoding($false)
[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)
$OutputEncoding = [Console]::OutputEncoding
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Set-Location $root
$dotnet = Join-Path $root 'tools\dotnet\dotnet.exe'
if (-not (Test-Path $dotnet)) { throw 'Local .NET SDK not found. Run the report launcher again to install it.' }
$compiler = Join-Path $root 'tools-src\ReportCompiler\ReportCompiler.csproj'
$compilerDll = Join-Path $root 'tools-src\ReportCompiler\bin\Release\net8.0\ReportCompiler.dll'
$runId = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$runDir = Join-Path $root ('data\reports\' + $runId)
New-Item -ItemType Directory -Force -Path $runDir | Out-Null
$utf8 = New-Object System.Text.UTF8Encoding($false)
# Freeze all project source, project files and test data, without build artifacts.
# The tests are built and run FROM this copy, retained as evidence for this run.
$snapshotRoot = Join-Path $runDir 'source'
foreach ($sourceDir in @('src\AutoTests', 'independent\Ind1')) {
    $originDir = Join-Path $root $sourceDir
    foreach ($file in Get-ChildItem -LiteralPath $originDir -Recurse -File | Where-Object { $_.FullName -notmatch '(?i)[\\/](bin|obj)[\\/]' }) {
        $relative = $file.FullName.Substring($root.Length + 1)
        $destination = Join-Path $snapshotRoot $relative
        New-Item -ItemType Directory -Force -Path (Split-Path -Parent $destination) | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $destination
    }
}
$browserProject = Join-Path $snapshotRoot 'src\AutoTests\AutoTests.csproj'
$unitProject = Join-Path $snapshotRoot 'independent\Ind1\Ind1.Tests\Ind1.Tests.csproj'
function Get-SnapshotManifest {
    foreach ($file in Get-ChildItem -LiteralPath $snapshotRoot -Recurse -File | Where-Object { $_.FullName -notmatch '(?i)[\\/](bin|obj)[\\/]' } | Sort-Object FullName) {
        $relative = $file.FullName.Substring($snapshotRoot.Length + 1)
        $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
        "$hash  $relative"
    }
}
$snapshotManifest = @(Get-SnapshotManifest)
[IO.File]::WriteAllLines((Join-Path $runDir 'source-manifest.sha256'), [string[]]$snapshotManifest, $utf8)
function Assert-SnapshotIntact {
    $now = @(Get-SnapshotManifest)
    if ($now.Count -ne $snapshotManifest.Count) { throw 'Snapshot files changed during the run; report stopped to avoid inaccurate listings.' }
    for ($i = 0; $i -lt $now.Count; $i++) {
        if ($now[$i] -cne $snapshotManifest[$i]) { throw 'Snapshot contents changed during the run; report stopped to avoid inaccurate listings.' }
    }
}
$commit = (& git rev-parse HEAD 2>$null) -join ''
if (-not $commit) { $commit = 'unknown' }
$dirty = @(& git status --porcelain 2>$null).Count -gt 0
Write-Host "Output: $runDir"
Write-Host 'Building the tests and the report compiler; NuGet may need internet.'
foreach ($project in @($browserProject, $unitProject, $compiler)) {
    & $dotnet build $project -c Release -f net8.0
    if ($LASTEXITCODE -ne 0) { throw "Build failed for $project. No unified report was produced." }
}
Assert-SnapshotIntact
Write-Host 'Checking DOCX headings, page breaks, table of contents and image captions...'
& (Join-Path $root 'scripts\verify-report-compiler.ps1') -Dotnet $dotnet -CompilerDll $compilerDll -RunDir $runDir
$env:AUTO_TESTS_HEADLESS = '0'
$env:AUTO_TESTS_SKIP_CAPTCHA_WAIT = '1'
$incomplete = $false
$figure = 0
$body = New-Object 'System.Collections.Generic.List[string]'
$appendices = New-Object 'System.Collections.Generic.List[string]'
$body.Add('Единый отчёт по лабораторным и самостоятельной работам')
$body.Add('Учебное заведение, кафедра, группа, студент, преподаватель: заполнить перед сдачей.')
$body.Add('Дисциплина: Автоматизированное тестирование веб-приложений.')
$body.Add("Дата прогона: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); версия исходного кода: $commit; локальные изменения: $dirty.")
$body.Add('Тесты собраны и запущены из сохранённой копии исходников; контроль SHA-256 до и после прогонов: source-manifest.sha256.')
$repositoryFile = Join-Path $root 'launchers\repository.txt'
$repositoryUrl = if (Test-Path -LiteralPath $repositoryFile) { ([IO.File]::ReadAllText($repositoryFile, [Text.Encoding]::UTF8)).Trim() } else { '' }
if ($repositoryUrl) {
    $body.Add("Репозиторий исходного кода: $repositoryUrl")
    if ($commit -ne 'unknown' -and $repositoryUrl -match '^https://github\.com/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+(?:\.git)?/?$') {
        $webUrl = $repositoryUrl.TrimEnd('/') -replace '\.git$', ''
        $body.Add("Коммит, на котором основан прогон: $webUrl/tree/$commit")
    }
} else { $body.Add('Адрес репозитория не указан в launchers/repository.txt.') }
if ($dirty) { $body.Add('ВНИМАНИЕ: имелись локальные изменения; проверенные исходники могут отличаться от указанного коммита. Их точная копия сохранена в папке source.') }
$body.Add('Отчёт содержит только фактические результаты этого прогона; пропущенные проверки не считаются выполненными. Скриншоты показывают последнее состояние браузера, а не каждый шаг теста.')
$body.Add('СОДЕРЖАНИЕ')
$body.Add('<!-- toc -->')
$body.Add('<!-- section-break -->')
$body.Add('# ВВЕДЕНИЕ')
$body.Add('Цель работы — освоить автоматизацию тестирования веб-приложений на C# с Selenium WebDriver и NUnit, а также анализировать результаты проверок.')
$body.Add('<!-- section-break -->')
$body.Add('# ЗАДАНИЕ')
$body.Add('Выполнить восемь лабораторных работ по автоматизации сценариев demoqa.com и самостоятельную работу № 1: разработать фрагмент фреймворка автоматизации для drom.ru и пять модульных тестов.')
$appendices.Add('<!-- pagebreak -->')
$appendices.Add('ПРИЛОЖЕНИЕ. ЖУРНАЛЫ ТЕКУЩЕГО ПРОГОНА')

function Invoke-ReportTest([string]$project, [string]$filter, [string]$prefix, [string]$dir) {
    $consoleLog = Join-Path $dir ("$prefix.log")
    $trxName = "$prefix.trx"
    $trxPath = Join-Path $dir $trxName
    Write-Host "Running $prefix ($filter)..."
    Assert-SnapshotIntact
    $ErrorActionPreference = 'Continue'
    & $dotnet test $project -c Release -f net8.0 --no-build --filter $filter --logger 'console;verbosity=normal' --logger "trx;LogFileName=$trxName" --results-directory $dir 2>&1 | Tee-Object -FilePath $consoleLog | Out-Host
    $exitCode = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    Assert-SnapshotIntact
    $results = @()
    if (Test-Path $trxPath) {
        [xml]$xml = Get-Content -LiteralPath $trxPath -Raw -Encoding UTF8
        $results = @($xml.SelectNodes("//*[local-name()='UnitTestResult']"))
    }
    return [pscustomobject]@{ Results = $results; ExitCode = $exitCode; Log = $consoleLog; Trx = $trxPath; Name = $prefix }
}

function Add-TestResults($body, $run, [string]$taskName, [string]$shots) {
    $body.Add("Журнал: $taskName/$($run.Name).log; результаты: $taskName/$($run.Name).trx; код завершения: $($run.ExitCode).")
    if ($run.Results.Count -eq 0) {
        $script:incomplete = $true
        $body.Add('Результаты тестов отсутствуют: выполнение не подтверждено.')
    }
    if ($run.ExitCode -ne 0) { $script:incomplete = $true }
    foreach ($item in $run.Results) {
        $name = $item.GetAttribute('testName')
        $outcome = $item.GetAttribute('outcome')
        $body.Add("$name — $outcome; продолжительность $($item.GetAttribute('duration')).")
        if ($outcome -ne 'Passed') { $script:incomplete = $true }
        $message = $item.SelectSingleNode(".//*[local-name()='ErrorInfo']/*[local-name()='Message']")
        if ($message -and $message.InnerText) {
            $body.Add('Сообщение теста:')
            $body.Add('```text')
            foreach ($line in ($message.InnerText -split "`r?`n")) { $body.Add($line) }
            $body.Add('```')
        }
        $shot = Join-Path $shots ($name + '.png')
        if (Test-Path -LiteralPath $shot) {
            $relative = "$taskName/screenshots/" + [IO.Path]::GetFileName($shot)
            $script:figure++
            $body.Add("![Состояние браузера после $name]($relative)")
            $body.Add("Рисунок $script:figure — результат теста.")
        } elseif ($run.Name -eq 'browser') {
            $body.Add("Скриншот после теста $name не получен.")
        }
    }
}

# An excerpt is a contiguous, unmodified slice of the snapshot used for the build.
function Add-CodeExcerpt($body, [string]$relativePath) {
    $path = Join-Path $snapshotRoot $relativePath
    if (-not (Test-Path -LiteralPath $path)) {
        $body.Add("Не удалось найти исходный файл фрагмента: $relativePath.")
        return
    }
    $lines = [IO.File]::ReadAllLines($path, [Text.Encoding]::UTF8)
    $anchor = -1
    for ($i = 0; $i -lt $lines.Length; $i++) {
        if ($lines[$i] -match '\b(?:Assert|StringAssert)\.') { $anchor = $i; break }
    }
    if ($anchor -lt 0) {
        $body.Add("В файле $relativePath не найдена строка с прямой проверкой Assert.")
        return
    }
    $first = [Math]::Max(0, $anchor - 3)
    $last = [Math]::Min($lines.Length - 1, $anchor + 8)
    $body.Add("Фрагмент из $relativePath, строки $($first + 1)–$($last + 1); исходный текст сохранён без изменений.")
    $body.Add('```csharp')
    for ($i = $first; $i -le $last; $i++) { $body.Add($lines[$i]) }
    $body.Add('```')
}

function Add-Logs([string]$name, $runs) {
    foreach ($run in $runs) {
        $appendices.Add("$name — журнал $($run.Name)")
        $appendices.Add('```text')
        if (Test-Path $run.Log) { foreach ($line in Get-Content -LiteralPath $run.Log) { $appendices.Add([string]$line) } }
        else { $appendices.Add('Журнал отсутствует.') }
        $appendices.Add('```')
    }
}

try {
    foreach ($number in 1..8) {
        $name = "Lab$number"
        $dir = Join-Path $runDir $name
        $shots = Join-Path $dir 'screenshots'
        $diagnostics = Join-Path $dir 'diagnostics'
        New-Item -ItemType Directory -Force -Path $shots, $diagnostics | Out-Null
        $env:AUTO_TESTS_REPORT_SCREENSHOTS = $shots
        $env:AUTO_TESTS_ARTIFACTS = $diagnostics
        Write-Host "`n=== $name ==="
        if ($number -eq 8) { Write-Host 'Lab8: CAPTCHA will not be attempted in report mode; the result and screenshot will be recorded.' }
        $run = Invoke-ReportTest $browserProject "FullyQualifiedName~${name}Tests" 'browser' $dir
        $body.Add('<!-- section-break -->')
        $body.Add("# Лабораторная работа № $number")
        $sourceReport = Join-Path $root "reports\$name.md"
        if (Test-Path $sourceReport) {
            $text = [IO.File]::ReadAllText($sourceReport, [Text.Encoding]::UTF8)
            $intro = [regex]::Split($text, '(?m)^## 3[\. ]')[0]
            $intro = [regex]::Replace($intro, '(?m)^# .*\r?\n', '')
            foreach ($line in ($intro -split "`r?`n")) {
                if ($line -match '^## (.*)') { $body.Add('# ' + $Matches[1]) }
                elseif ($line -match '^### (.*)') { $body.Add('## ' + $Matches[1]) }
                else { $body.Add($line) }
            }
        }
        $body.Add('# 3. Результаты выполнения')
        if ($number -eq 8) {
            $body.Add('В предыдущем запуске CAPTCHA не отображалась даже в обычном браузере. Если она недоступна и в этом запуске, регистрацию завершить невозможно; Test22 не считается выполненным. Ниже приводится фактический статус и доступный скриншот текущего запуска.')
        }
        Add-TestResults $body $run $name $shots
        $expectedCount = if ($number -eq 8) { 1 } else { 3 }
        if ($run.Results.Count -ne $expectedCount) {
            $script:incomplete = $true
            $body.Add("Ожидалось тестов: $expectedCount; получено результатов: $($run.Results.Count). Полнота прогона не подтверждена.")
        }
        $body.Add('# 4. Фрагмент кода')
        $body.Add('Ниже показана одна из проверок, выполненных тестом; полный исходный код доступен в репозитории.')
        Add-CodeExcerpt $body "src\AutoTests\${name}Tests.cs"
        $body.Add('# 5. Вывод')
        if ($run.ExitCode -ne 0 -or $run.Results.Count -ne $expectedCount -or @($run.Results | Where-Object { $_.GetAttribute('outcome') -ne 'Passed' }).Count -gt 0) {
            $body.Add('Не все проверки этой лабораторной завершились успешно. Причины и фактические статусы приведены выше; пропуск не означает выполнение задания.')
        } else {
            $body.Add('Все перечисленные тесты лабораторной завершились со статусом Passed в этом прогоне.')
        }
        Add-Logs $name @($run)
    }

    $name = 'Ind1'
    $dir = Join-Path $runDir $name
    $shots = Join-Path $dir 'screenshots'
    New-Item -ItemType Directory -Force -Path $shots | Out-Null
    $env:AUTO_TESTS_REPORT_SCREENSHOTS = $shots
    Write-Host "`n=== Independent work: browser and unit tests ==="
    $browser = Invoke-ReportTest $browserProject 'FullyQualifiedName~Ind1DromDemoTests' 'browser' $dir
    $units = Invoke-ReportTest $unitProject 'FullyQualifiedName~Ind1UnitTests' 'unit' $dir
    $body.Add('<!-- section-break -->')
    $body.Add('# Самостоятельная работа № 1, вариант 9 — drom.ru')
    $body.Add('# 1. Цель работы')
    $body.Add('Разработать фрагмент фреймворка автоматизации тестирования сайта drom.ru и проверить его пятью модульными тестами.')
    $body.Add('# 2. Задание и состав тестов')
    $body.Add('Вариант 9: сайт drom.ru. Задание преподавателя — написать фрагмент фреймворка автоматизации на пять модульных тестов.')
    $body.Add('Ind1.Framework включает модель поискового запроса, построитель URL, модель объявления, разбор цены и характеристик, а также базовую страницу и Page Object для каталога и объявлений.')
    $body.Add('Модульные тесты не используют браузер и проверяют:')
    $body.Add('1) PriceParser — разбор цены, включая пробелы и отсутствие цены;')
    $body.Add('2) AdvertParser — разбор характеристик автомобиля и пробега;')
    $body.Add('3) AdvertParser — разбор марки, модели и года из заголовка;')
    $body.Add('4) DromUrlBuilder — формирование адреса каталога по параметрам поиска;')
    $body.Add('5) DromUrlBuilder и SearchQuery — нормализацию параметров и обработку некорректных значений.')
    $body.Add('Пять дополнительных браузерных тестов проверяют каталог, страницу объявления, фильтрацию по году и цене и переход на вторую страницу drom.ru.')
    $body.Add('1) Demo1 — открыть каталог Toyota Camry и проверить данные первой карточки.')
    $body.Add('2) Demo2 — открыть карточку кликом и сравнить марку, модель, год и цену со страницей объявления.')
    $body.Add('3) Demo3 — проверить марку, модель и год в первых доступных карточках каталога с фильтром 2019 года.')
    $body.Add('4) Demo4 — проверить цену в первых доступных карточках каталога с заданным диапазоном цен.')
    $body.Add('5) Demo5 — открыть вторую страницу каталога, проверить смену первой карточки и вернуться назад.')
    $body.Add('Пять модульных тестов и пять браузерных сценариев — разные наборы проверок; фактические результаты каждого приведены отдельно.')
    $body.Add('# 3. Среда и инструменты')
    $body.Add('C#, .NET 8, NUnit, Selenium WebDriver и Google Chrome. Модульные тесты не используют браузер; браузерные демонстрации зависят от доступности и текущего состояния сайта.')
    $body.Add('# 4. Результаты выполнения')
    Add-TestResults $body $browser $name $shots
    Add-TestResults $body $units $name $shots
    $body.Add('# 5. Фрагмент кода')
    $body.Add('Ниже приведён фрагмент одной из модульных проверок; полный исходный код доступен в репозитории.')
    Add-CodeExcerpt $body 'independent\Ind1\Ind1.Tests\Ind1UnitTests.cs'
    $body.Add('# 6. Вывод')
    $indResults = @($browser.Results) + @($units.Results)
    if ($browser.Results.Count -ne 5 -or $units.Results.Count -ne 5) { $script:incomplete = $true }
    if ($browser.ExitCode -ne 0 -or $units.ExitCode -ne 0 -or $browser.Results.Count -ne 5 -or $units.Results.Count -ne 5 -or @($indResults | Where-Object { $_.GetAttribute('outcome') -ne 'Passed' }).Count -gt 0) {
        $body.Add('Не все результаты самостоятельной работы подтверждены в этом прогоне; фактические статусы и сообщения приведены выше.')
    } else {
        $body.Add('В данном прогоне пять модульных тестов и пять дополнительных браузерных тестов завершились успешно.')
    }
    Add-Logs $name @($browser, $units)

    $body.Add('<!-- section-break -->')
    $body.Add('# ЗАКЛЮЧЕНИЕ')
    if ($incomplete) { $body.Add('В текущем прогоне есть невыполненные, пропущенные или не подтверждённые тесты. Их причины указаны в соответствующих разделах; общий успех всех заданий не заявляется.') }
    else { $body.Add('Все запущенные тесты этого прогона имеют статус Passed. Это подтверждает только перечисленные сценарии и не заменяет проверку соответствия методическим требованиям.') }
    $body.Add('Источник заданий: https://github.com/ZykinIYu/Selenium. Полные журналы и TRX сохранены рядом с отчётом.')
    Assert-SnapshotIntact
    $combined = New-Object 'System.Collections.Generic.List[string]'
    foreach ($line in $body) { $combined.Add($line) }
    foreach ($line in $appendices) { $combined.Add($line) }
    $markdown = Join-Path $runDir 'Report.md'
    $docx = Join-Path $runDir 'Report.docx'
    [IO.File]::WriteAllLines($markdown, $combined, $utf8)
    & $dotnet $compilerDll $markdown $docx
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path $docx)) { throw "DOCX generation failed. Markdown: $markdown" }
    Write-Host "`nUNIFIED REPORT: $docx"
    Write-Host "MARKDOWN AND EVIDENCE: $runDir"
    if ($incomplete) { Write-Warning 'The report was created, but some tests failed, were skipped, or had no results. Review the report.' }
} finally {
    Remove-Item Env:AUTO_TESTS_REPORT_SCREENSHOTS -ErrorAction SilentlyContinue
    Remove-Item Env:AUTO_TESTS_ARTIFACTS -ErrorAction SilentlyContinue
    Remove-Item Env:AUTO_TESTS_HEADLESS -ErrorAction SilentlyContinue
    Remove-Item Env:AUTO_TESTS_SKIP_CAPTCHA_WAIT -ErrorAction SilentlyContinue
}
exit 0
