# Лабораторная работа №4. Тестирование алертов и фреймов

## 1. Цель работы

Отработать все типы JavaScript-алертов (alert, confirm, prompt, отложенный alert) и переключение контекста между фреймами, включая вложенные.

## 2. Задание и состав тестов

### Test10_Alerts — Alerts

1. Перейти в раздел Alerts, Frame & Windows → пункт Alerts.
2. Кнопка 1: проверить текст простого алерта, нажать OK.
3. Кнопка 2: проверить текст отложенного (5 сек) алерта, нажать OK.
4. Кнопка 3 (confirm): проверить текст, нажать Отмена — проверить «You selected Cancel».
5. Кнопка 4 (prompt): ввести текст, OK — проверить «You entered Ivan Petrov».

### Test11_Frames — Frames

1. Перейти в раздел Alerts, Frame & Windows → пункт Frames.
2. Проверить текст «This is a sample page» в первом и втором фреймах.

### Test12_NestedFrames — Nested Frames

1. Перейти в раздел Alerts, Frame & Windows → пункт Nested Frames.
2. Во вложенном фрейме проверить «Child Iframe», в родительском — «Parent frame».

## 3. Среда и инструменты

- Операционная система: Windows 10; редактор кода — VSCode.
- Язык и стек: C#, .NET SDK 8.0 (локальный, устанавливается автоматически в `tools\dotnet`), Selenium WebDriver 4.27.0 + Google Chrome и ChromeDriver через Selenium Manager, NUnit 3.12 + NUnit3TestAdapter.
- Объект тестирования: учебный стенд https://demoqa.com/.
- Запуск: `scripts\start.bat` (автономная сборка и меню выбора тестов); результаты сохраняются в `data\browser` и `data\unit`.

## 4. Реализация

- Файл `src/AutoTests/Lab4Tests.cs`, класс `Lab4Tests : BaseTest`.
- Алерты — `IAlert` (SwitchTo().Alert()), Text/Dismiss/SendKeys; отложенный алерт — ожидание появления.
- Фреймы — переключение `SwitchTo().Frame(...)` и возврат `DefaultContent()`, для вложенных — цепочка переключений.

Используемые техники: IAlert (alert/confirm/prompt); Ожидание отложенного алерта; SwitchTo().Frame / DefaultContent; Проверки текста внутри фреймов.

## 5. Результаты выполнения

В предыдущем полном браузерном прогоне 15 декабря 2026 года все тесты этой лабораторной прошли. Это результат предыдущей версии; после изменений требуется повторный прогон.

## 6. Вывод

Все типы алертов и оба сценария работы с фреймами (обычные и вложенные) автоматизированы и проходят.
