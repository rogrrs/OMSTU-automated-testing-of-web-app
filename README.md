# Автоматизированное тестирование веб-приложений

Учебный проект: автотесты на C# (Selenium + NUnit) для лабораторных работ 1–8
(сайт https://demoqa.com/) и самостоятельной работы №1, вариант 9 (сайт https://www.drom.ru/).

- **Задания**: https://github.com/ZykinIYu/Selenium
- **Пример-шаблон**: https://github.com/ZykinIYu/Example2

## Работа (VSCode / командная строка)

```bat
scripts\install.bat              ;; установка/обновление: SDK, пакеты, сборка
scripts\start.bat                ;; меню запуска тестов
scripts\stop.bat                 ;; остановить идущие прогоны

dotnet test AutoTests.sln -c Release -f net8.0                ;; всё: Lab1-Lab8 и Ind1
dotnet test AutoTests.sln -c Release -f net8.0 --filter "FullyQualifiedName~Lab3"
dotnet test independent\Ind1\Ind1.Tests\Ind1.Tests.csproj -c Release -f net8.0   ;; только Ind1
```

Переменная окружения `AUTO_TESTS_HEADLESS=1` — запуск без окна браузера.

## Структура

| Путь | Что здесь |
|---|---|
| `src/AutoTests/` | Тесты лаб: `Lab1Tests.cs` … `Lab8Tests.cs` (тесты 1–22), `BaseTest.cs` |
| `independent/Ind1/` | Самост. работа (drom.ru): `Ind1.Framework` (фреймворк) + `Ind1.Tests` (5 тестов) |
| `reports/` | Отчёты по лабам и Ind1: `.md` и `.docx` |
| `scripts/` | `install.bat`, `start.bat`, `stop.bat`, скрипты сборки отчёта |
| `launchers/` | Запуск тестов и сборки отчётов, удаление компонентов |
| `data/` | Служебные данные (в `.gitignore`, не удаляются) |

## Chrome и ChromeDriver

Используется Selenium 4.27 и Selenium Manager вместо ChromeDriver, закреплённого
в NuGet за одной версией браузера. При запуске браузерного теста Selenium Manager
определяет установленный Chrome, при необходимости скачивает совместимый драйвер
и сохраняет его в своём кэше. На ПК должен быть установлен Google Chrome.

При запуске через меню консоль показывает результат каждого завершившегося теста,
время выполнения и подробности ошибок. Пока отдельный тест выполняется, новая строка
может появиться не сразу. Результаты также сохраняются в файлы TRX.

## Скриншоты из отчёта

Снимки показывают состояние браузера в конце тестов выбранного прогона. Отсутствие снимка не подтверждает успешное выполнение теста.

### Лабораторная работа № 1

![Лабораторная работа № 1 — Test1_TextBox](screenshots/report/Lab1/001.png)

*Лабораторная работа № 1 — Test1_TextBox.*

![Лабораторная работа № 1 — Test2_CheckBox](screenshots/report/Lab1/002.png)

*Лабораторная работа № 1 — Test2_CheckBox.*

![Лабораторная работа № 1 — Test3_RadioButton](screenshots/report/Lab1/003.png)

*Лабораторная работа № 1 — Test3_RadioButton.*

### Лабораторная работа № 2

![Лабораторная работа № 2 — Test6_UploadDownload](screenshots/report/Lab2/001.png)

*Лабораторная работа № 2 — Test6_UploadDownload.*

![Лабораторная работа № 2 — Test4_Buttons](screenshots/report/Lab2/002.png)

*Лабораторная работа № 2 — Test4_Buttons.*

![Лабораторная работа № 2 — Test5_Links](screenshots/report/Lab2/003.png)

*Лабораторная работа № 2 — Test5_Links.*

### Лабораторная работа № 3

![Лабораторная работа № 3 — Test7_DynamicProperties](screenshots/report/Lab3/001.png)

*Лабораторная работа № 3 — Test7_DynamicProperties.*

![Лабораторная работа № 3 — Test9_BrowserWindows](screenshots/report/Lab3/002.png)

*Лабораторная работа № 3 — Test9_BrowserWindows.*

![Лабораторная работа № 3 — Test8_PracticeForm](screenshots/report/Lab3/003.png)

*Лабораторная работа № 3 — Test8_PracticeForm.*

### Лабораторная работа № 4

![Лабораторная работа № 4 — Test11_Frames](screenshots/report/Lab4/001.png)

*Лабораторная работа № 4 — Test11_Frames.*

![Лабораторная работа № 4 — Test12_NestedFrames](screenshots/report/Lab4/002.png)

*Лабораторная работа № 4 — Test12_NestedFrames.*

![Лабораторная работа № 4 — Test10_Alerts](screenshots/report/Lab4/003.png)

*Лабораторная работа № 4 — Test10_Alerts.*

### Лабораторная работа № 5

![Лабораторная работа № 5 — Test15_AutoComplete](screenshots/report/Lab5/001.png)

*Лабораторная работа № 5 — Test15_AutoComplete.*

![Лабораторная работа № 5 — Test14_Accordian](screenshots/report/Lab5/002.png)

*Лабораторная работа № 5 — Test14_Accordian.*

![Лабораторная работа № 5 — Test13_SmallModal](screenshots/report/Lab5/003.png)

*Лабораторная работа № 5 — Test13_SmallModal.*

### Лабораторная работа № 6

![Лабораторная работа № 6 — Test17_Slider](screenshots/report/Lab6/001.png)

*Лабораторная работа № 6 — Test17_Slider.*

![Лабораторная работа № 6 — Test16_DatePicker](screenshots/report/Lab6/002.png)

*Лабораторная работа № 6 — Test16_DatePicker.*

![Лабораторная работа № 6 — Test18_Tabs](screenshots/report/Lab6/003.png)

*Лабораторная работа № 6 — Test18_Tabs.*

### Лабораторная работа № 7

![Лабораторная работа № 7 — Test19_SelectMenu](screenshots/report/Lab7/001.png)

*Лабораторная работа № 7 — Test19_SelectMenu.*

![Лабораторная работа № 7 — Test21_Selectable](screenshots/report/Lab7/002.png)

*Лабораторная работа № 7 — Test21_Selectable.*

![Лабораторная работа № 7 — Test20_Sortable](screenshots/report/Lab7/003.png)

*Лабораторная работа № 7 — Test20_Sortable.*

### Лабораторная работа № 8

![Лабораторная работа № 8 — Test22_LoginAndRegister](screenshots/report/Lab8/001.png)

*Лабораторная работа № 8 — Test22_LoginAndRegister.*

### Самостоятельная работа № 1, вариант 9

![Самостоятельная работа № 1, вариант 9 — Demo1_SearchUrlOpensRealCatalog](screenshots/report/Ind1/001.png)

*Самостоятельная работа № 1, вариант 9 — Demo1_SearchUrlOpensRealCatalog.*

![Самостоятельная работа № 1, вариант 9 — Demo2_AdvertPageShowsCarData](screenshots/report/Ind1/002.png)

*Самостоятельная работа № 1, вариант 9 — Demo2_AdvertPageShowsCarData.*

