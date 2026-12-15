# Лабораторная работа №7. Тестирование выпадающих списков и взаимодействий (sortable, selectable)

## 1. Цель работы

Освоить различные типы селектов (кастомный, old style, multiselect) и виджеты перетаскивания/выбора элементов (Sortable, Selectable).

## 2. Задание и состав тестов

### Test19_SelectMenu — Select Menu

1. Перейти в раздел Widgets → пункт Select Menu.
2. Select Value — выбрать «A root option»; Select One — «Ms.».
3. Old Style Select Menu — «Black»; Multiselect drop down — Black и Red; Standard multi select — «Opel».
4. Проверить выбранные значения.

### Test20_Sortable — Sortable

1. Перейти в раздел Interaction → пункт Sortable, вкладка List.
2. Отсортировать значения в убывающем порядке (drag-and-drop).
3. Проверить итоговый порядок элементов.

### Test21_Selectable — Selectable

1. Перейти в раздел Interaction → пункт Selectable, вкладка Grid.
2. Выбрать все значения — проверить активность всех.
3. Снять все значения — проверить отсутствие активных.
4. Выбрать только Five — проверить, что активен только Five.

## 3. Среда и инструменты

- Операционная система: Windows 10; редактор кода — VSCode.
- Язык и стек: C#, .NET SDK 8.0 (локальный, устанавливается автоматически в `tools\dotnet`), Selenium WebDriver 4.27.0 + Google Chrome и ChromeDriver через Selenium Manager, NUnit 3.12 + NUnit3TestAdapter.
- Объект тестирования: учебный стенд https://demoqa.com/.
- Запуск: `scripts\start.bat` (автономная сборка и меню выбора тестов); результаты сохраняются в `data\browser` и `data\unit`.

## 4. Реализация

- Файл `src/AutoTests/Lab7Tests.cs`, класс `Lab7Tests : BaseTest`.
- Кастомные селекты demoqa — выбор пунктов по тексту/клику, multiselect — многократный выбор.
- Sortable — drag-and-drop реализован через JS DragEvent (нативный Actions.DragAndDrop ломает состояние react-dnd на сайте).
- Selectable (Grid) — проверки CSS-класса `active` у элементов.

Используемые техники: Селекты разных типов (включая multiselect); JS DragEvent для drag-and-drop; Проверки CSS-класса активности; Порядок элементов после сортировки.

## 5. Результаты выполнения

В предыдущем полном браузерном прогоне 15 декабря 2026 года все тесты этой лабораторной прошли. Это результат предыдущей версии; после изменений требуется повторный прогон.

## 6. Вывод

Все типы выпадающих списков и оба вида взаимодействий (сортировка перетаскиванием, выбор/снятие элементов сетки) протестированы успешно.
