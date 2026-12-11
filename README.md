# Лабораторная 3 — Список задач / покупок

.NET MAUI, архитектура **MVVM**, SQLite + **Dapper**, тесты на **MSTest**, сборка и тесты в GitHub Actions.

## Структура
- `ShoppingList` — UI (MAUI): `MainPage.xaml`, DI в `MauiProgram.cs`
- `ShoppingList_Core` — модели, ViewModel-и, `DatabaseService` (Dapper)
- `ShoppingList_Tests` — тесты сервиса БД и ViewModel-ей

## Функционал
- ввод заголовка и добавление задачи кнопкой «+» (или Enter)
- удаление задачи кнопкой-корзиной
- отметка выполнения / отмена (выполненные зачёркиваются)
- категории (цвет + название) и подзадачи
