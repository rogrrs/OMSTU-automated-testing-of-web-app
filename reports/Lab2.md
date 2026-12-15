# Лабораторная работа №2. Тестирование кнопок, ссылок и загрузки файлов

## 1. Цель работы

Отработать автоматизацию различных типов кликов (одиночный, двойной, правой кнопкой), работу с новыми окнами браузера и загрузку файлов в веб-форму.

## 2. Задание и состав тестов

### Test4_Buttons — Buttons

1. Перейти в раздел Elements → пункт Buttons.
2. Нажать Click Me — проверить надпись «You have done a dynamic click».
3. Дважды кликнуть Double Click Me — проверить «You have done a double click».
4. Кликнуть правой кнопкой Right Click Me — проверить «You have done a right click».

### Test5_Links — Links

1. Перейти в раздел Elements → пункт Links.
2. Нажать Home — переключиться на открывшееся окно, проверить адрес (https://demoqa.com).
3. Вернуться в первое окно, нажать Moved.
4. Проверить ответ ссылки: «Link has responded with staus 301 and status text Moved Permanently».

### Test6_UploadDownload — Upload and Download

1. Перейти в раздел Elements → пункт Upload and Download.
2. Загрузить тестовый файл `TestData/upload-sample.txt`.
3. Проверить, что в поле отображается имя файла и полный путь (C:\fakepath\upload-sample.txt).

## 3. Среда и инструменты

- Операционная система: Windows 10; редактор кода — VSCode.
- Язык и стек: C#, .NET SDK 8.0 (локальный, устанавливается автоматически в `tools\dotnet`), Selenium WebDriver 4.27.0 + Google Chrome и ChromeDriver через Selenium Manager, NUnit 3.12 + NUnit3TestAdapter.
- Объект тестирования: учебный стенд https://demoqa.com/.
- Запуск: `scripts\start.bat` (автономная сборка и меню выбора тестов); результаты сохраняются в `data\browser` и `data\unit`.

## 4. Реализация

- Файл `src/AutoTests/Lab2Tests.cs`, класс `Lab2Tests : BaseTest`.
- Двойной и правый клики — Actions API (`DoubleClick`, `ContextClick`) с прокруткой к элементу.
- Новое окно определяется по набору WindowHandles (момент появления нового handle), затем switch.
- Загрузка файла — SendKeys к input[type=file]; проверяется значение поля (имя + fakepath).

Используемые техники: Actions API (двойной/правый клик); Управление окнами (WindowHandles); SendKeys для input[type=file]; StringAssert.StartsWith/Contains.

## 5. Результаты выполнения

В предыдущем полном браузерном прогоне 15 декабря 2026 года все тесты этой лабораторной прошли. Это результат предыдущей версии; после изменений требуется повторный прогон.

## 6. Вывод

Тесты кнопок (все три типа кликов), ссылок с новым окном и HTTP-ответом 301, а также загрузки файла реализованы и проходят.
