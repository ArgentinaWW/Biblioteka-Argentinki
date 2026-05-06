# LibraryApp — дипломный проект

Проект WinForms на C# с базой данных SQL Server **LibraryFinal**.

## Что есть в проекте
- книги
- авторы
- издательства
- жанры
- читатели
- связь книг и авторов
- выдачи
- возвраты
- добавление, редактирование, удаление, обновление
- поиск книг по названию

## Как открыть
1. Открой файл `LibraryApp.csproj` в Visual Studio 2022.
2. Создай базу `LibraryFinal` через `LibraryFinal.sql` в SQL Server Management Studio.
3. Если сервер у тебя не `localhost\SQLEXPRESS`, измени строку подключения в `App.config`.
4. Запусти проект.

## Строка подключения
`Data Source=localhost\SQLEXPRESS;Initial Catalog=LibraryFinal;Integrated Security=True;`
