# Работа с БД из кода. Каталог проката

Одна консольная утилита работает с таблицей `dbo.Game` через две реализации CRUD. Команды `ado` используют параметризованные запросы `Microsoft.Data.SqlClient`. Команды `ef` используют Entity Framework Core. Оба режима читают одну и ту же строку подключения из `appsettings.json` через `Microsoft.Extensions.Configuration`.

## Запуск

Понадобятся .NET 10 и SQL Server. Можно использовать базу `BoardGameRental` из предыдущего задания либо выполнить `setup.sql` для создания базы с одной таблицей. Укажите адрес экземпляра в `ConnectionStrings.BoardGameRental`. Строку с учётными данными передавайте через переменную среды `ConnectionStrings__BoardGameRental` для текущего процесса.

```sh
dotnet run -- ado add "Азул" 250.00
dotnet run -- ef list
dotnet run -- ef update 1 "Азул" 275.00 false
dotnet run -- ado get 1
dotnet run -- ado delete 1
```

Для команд с идентификатором возьмите номер из вывода `add`. В полной схеме SQL Server отклоняет удаление игр, на которые ещё ссылаются жанры или договоры. Для примеров используйте созданную командой `add` игру. В любом примере можно выбрать обе реализации.
