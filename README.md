# Demo

Учебный проект на C# (Windows Forms, .NET 8) — форма входа с графической капчей и панель администратора для управления пользователями (MySQL).

## Возможности

- `Form1` — вход по логину/паролю с капчей (сбор картинок в правильном порядке). За 3 неудачные попытки аккаунт блокируется в БД.
- `Form2` — панель администратора: просмотр пользователей, добавление, изменение, удаление, обновление таблицы.

## Технологии

- C# / .NET 8 (net8.0-windows)
- Windows Forms
- MySQL (пакет MySql.Data)

## Запуск

1. Создайте базу `demo` и таблицу `user`:
   ```sql
   CREATE TABLE `user` (
     user_id   INT AUTO_INCREMENT PRIMARY KEY,
     login     VARCHAR(50) NOT NULL,
     passwodl  VARCHAR(100) NOT NULL,
     is_blocked TINYINT DEFAULT 0,
     is_admin  TINYINT DEFAULT 0
   );
   ```
2. Поправьте строку подключения в `Form1.cs` / `Form2.cs` (сервер, логин, пароль).
3. Положите картинки капчи `img1.png`…`img4.png` в папку с exe.
4. Соберите и запустите: `dotnet run`.