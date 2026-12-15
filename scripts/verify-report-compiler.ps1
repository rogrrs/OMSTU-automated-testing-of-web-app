param([string]$Dotnet, [string]$CompilerDll, [string]$RunDir)
$ErrorActionPreference = 'Stop'
$dir = Join-Path $RunDir '_compiler_check'
New-Item -ItemType Directory -Path $dir | Out-Null
$md = Join-Path $dir 'check.md'
$docx = Join-Path $dir 'check.docx'
$png = Join-Path $dir 'check.png'
[IO.File]::WriteAllBytes($png, [Convert]::FromBase64String('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jR4kAAAAASUVORK5CYII='))
[IO.File]::WriteAllLines($md, [string[]]@(
    'СОДЕРЖАНИЕ', '<!-- toc -->', '<!-- section-break -->', '# Лабораторная работа № 7',
    '# 2. Задание и состав тестов', '## Test19_SelectMenu', '![Снимок](check.png)', 'Рисунок 1 — результат теста.',
    'Текст после рисунка.', '```csharp', 'var text = "`literal`";', '```'
), (New-Object System.Text.UTF8Encoding($false)))
& $Dotnet $CompilerDll $md $docx
if ($LASTEXITCODE -ne 0 -or -not (Test-Path $docx)) { throw "DOCX compiler check failed: $dir" }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::OpenRead($docx)
try {
    function Read-ZipXml($zip, [string]$name) {
        $entry = $zip.GetEntry($name)
        if ($null -eq $entry) { throw "Missing DOCX entry: $name" }
        $reader = New-Object IO.StreamReader($entry.Open())
        try { return [xml]$reader.ReadToEnd() } finally { $reader.Dispose() }
    }
    [xml]$document = Read-ZipXml $zip 'word/document.xml'
    $ns = New-Object Xml.XmlNamespaceManager($document.NameTable)
    $ns.AddNamespace('w', 'http://schemas.openxmlformats.org/wordprocessingml/2006/main')
    $heading = $document.SelectSingleNode('//w:p[w:r/w:t="Лабораторная работа № 7"]', $ns)
    if (-not $heading -or -not $heading.SelectSingleNode('w:pPr/w:pStyle[@w:val="Heading1"]', $ns) -or -not $heading.SelectSingleNode('w:pPr/w:pageBreakBefore', $ns)) { throw 'Lab heading is not Heading1 with page break before.' }
    $section = $document.SelectSingleNode('//w:p[w:r/w:t="2. Задание и состав тестов"]', $ns)
    if (-not $section -or -not $section.SelectSingleNode('w:pPr/w:pStyle[@w:val="Heading1"]', $ns)) { throw 'Numbered section is not Heading1.' }
    $subheading = $document.SelectSingleNode('//w:p[w:r/w:t="Test19_SelectMenu"]', $ns)
    if (-not $subheading -or -not $subheading.SelectSingleNode('w:pPr/w:pStyle[@w:val="Heading2"]', $ns) -or -not $subheading.SelectSingleNode('w:pPr/w:spacing[@w:before="240"]', $ns)) { throw 'Heading2 style or spacing before is missing.' }
    if (-not $document.SelectSingleNode('//w:fldSimple[contains(@w:instr, "TOC")]', $ns)) { throw 'Table of contents field is missing.' }
    $picture = $document.SelectSingleNode('//w:p[w:r/w:drawing]', $ns)
    if (-not $picture -or -not $picture.SelectSingleNode('w:pPr/w:keepNext', $ns)) { throw 'Picture is not kept with its caption.' }
    $caption = $picture.SelectSingleNode('following-sibling::w:p[1]', $ns)
    if (-not $caption -or -not $caption.SelectSingleNode('w:pPr/w:keepLines', $ns) -or -not $caption.SelectSingleNode('w:pPr/w:spacing[@w:after="240"]', $ns)) { throw 'Caption spacing or keep-lines is missing.' }
    $code = $document.SelectNodes('//w:t', $ns) | Where-Object { $_.InnerText -ceq 'var text = "`literal`";' }
    if (-not $code) { throw 'Code listing changed during rendering.' }
} finally { $zip.Dispose() }
Remove-Item -LiteralPath $dir -Recurse -Force
Write-Host 'DOCX structure check passed.'
