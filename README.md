# OrderReport

Программа читает заказы из `orders_log.csv` и показывает, сколько потратил каждый клиент и какой товар он покупал чаще всего.

Нужен .NET 8. Открой терминал в папке проекта.

Вывод в консоль

```powershell
dotnet run --project OrderReport.ConsoleApp -- console 1010 1020
```

Сохранение в файл

```powershell
dotnet run --project OrderReport.ConsoleApp -- file 1010 1020
```

`1010` и `1020` — ID клиентов. Отчёты сохраняются в папку `reports`.
