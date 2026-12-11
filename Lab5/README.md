# Лабораторна робота №5 · ASP.NET Core Identity

Lab5 додає реєстрацію, вхід із Bearer-токенами та розмежування прав до REST API SmartHome. Код міститься у [SmartHome.Identity.REST](SmartHome.Identity.REST/). Контролери й моделі запитів Lab4 підключено через `AddApplicationPart`, а правила доступу накладає [Lab5AuthorizationConvention](SmartHome.Identity.REST/Security/Lab5AuthorizationConvention.cs).

Користувач [ApplicationUser](../Lab3/SmartHome.Infrastructure/Models/ApplicationUser.cs) успадковується від `IdentityUser` і має поле `DisplayName`. Спільний `SmartHomeContext` успадковується від `IdentityDbContext<ApplicationUser>`. [Міграція AddIdentity](../Lab3/SmartHome.Infrastructure/Migrations/20261211122928_AddIdentity.cs) створює таблиці користувачів і ролей у базі з моделями Lab3.

[Усі лабораторні](../README.md) · [PDF-звіт із фактичними результатами та контрольними запитаннями](Lab5_Report.pdf) · [PR №5 для здачі](https://github.com/fesenkoevgen591-stack/NUPP_NET_2026_404_TN_Fesenko_Lab1/pull/5)

## Збірка і запуск

Потрібен .NET 8 SDK. Виконайте з кореня репозиторію.

```sh
dotnet build SmartHome.sln
dotnet test SmartHome.sln
```

Під час першого запуску задайте email і власний пароль початкового адміністратора. Пароль має містити щонайменше 10 символів, великі й малі літери, цифру та спеціальний символ. Приклад для PowerShell.

```powershell
$env:BootstrapAdmin__Email = 'admin@example.test'
$adminPassword = Read-Host 'Пароль адміністратора' -AsSecureString
$env:BootstrapAdmin__Password = [System.Net.NetworkCredential]::new('', $adminPassword).Password
dotnet run --project Lab5/SmartHome.Identity.REST
```

Відкрийте [Swagger UI](http://localhost:5085/swagger). Після завершення першого запуску приберіть пароль із середовища термінала.

```powershell
Remove-Item Env:BootstrapAdmin__Password
Remove-Item Env:BootstrapAdmin__Email
```

Обліковий запис зберігається в SQLite. Подальші запуски виконуються командою `dotnet run --project Lab5/SmartHome.Identity.REST`. Початкового адміністратора можна створити лише на email, який ще не зареєстрований. Реєстрація через API приймає email і пароль, а підвищення прав виконує адміністратор.

## Реєстрація та Bearer

1. Виконайте `POST /auth/register` з JSON `{"email":"reader@example.test","password":"ваш пароль"}`.
2. Виконайте `POST /auth/login?useCookies=false` з тими самими полями.
3. Скопіюйте `accessToken` з відповіді й вставте його у кнопку **Authorize** в Swagger.
4. Використовуйте заголовок `Authorization: Bearer <accessToken>` у захищених запитах.
5. Для оновлення виконайте `POST /auth/refresh` з JSON `{"refreshToken":"отриманий refreshToken"}`.

Токени створюють вбудовані API Identity у форматі захищених Bearer-токенів ASP.NET Core. Час дії access token становить 30 хвилин, refresh token — 1 добу. Для незареєстрованих або невалідних облікових даних API повертає `400` чи `401` за правилами Identity.

[Файл прикладів запитів](SmartHome.Identity.REST/SmartHome.Identity.REST.http) містить послідовність реєстрації, входу, перевірки прав та роботи з даними. Значення паролів і токенів підставляються локально.

## Ролі та HTTP-коди

Три ролі створюються під час запуску. Зареєстрований користувач без явно призначених ролей отримує роль `Viewer` у своїх claims. Адміністратор може надати явні ролі через API.

| Операція | Без входу | Viewer | Operator | Administrator |
| --- | --- | --- | --- | --- |
| Читання кімнат і пристроїв, GET | 200 | 200 | 200 | 200 |
| Створення та редагування пристроїв, POST/PUT | 401 | 403 | 201/204 | 201/204 |
| Створення та редагування кімнат, POST/PUT | 401 | 403 | 403 | 201/204 |
| Видалення кімнат і пристроїв, DELETE | 401 | 403 | 403 | 204 |
| Власний профіль, GET /api/users/me | 401 | 200 | 200 | 200 |
| Список користувачів і надання ролей | 401 | 403 | 403 | 200/204 |

Коди успіху в таблиці наведено для валідних запитів до наявних даних. Валідація та відсутність записів також повертають `400` і `404`.

Адміністратор отримує ідентифікатор користувача через `GET /api/users` і надає роль запитом `POST /api/users/{id}/roles` із JSON `{"role":"Operator"}`. Допустимі лише три визначені ролі. Повторне надання тієї самої ролі повертає `204`.

Ролі перечитуються з бази для кожного автентифікованого запиту. Зміна пароля змінює security stamp, тому старі access і refresh токени втрачають чинність.

## Дані та ключі

За командою запуску вище Lab5 використовує `Lab5/SmartHome.Lab5.db`. Для іншої SQLite-бази задайте `ConnectionStrings__SmartHome` зі значенням `Data Source=<абсолютний шлях>;Foreign Keys=True`. Копію бази Lab3 можна оновити тією самою міграцією та відкрити через API Lab5.

Локальні SQLite-файли й ключі Data Protection у `Lab5/.keys` виключено з Git. Ключі потрібні для перевірки виданих токенів після перезапуску. Паролі користувачів зберігаються у вигляді хешів Identity.

Робота охоплює основне завдання. Розгортання в хмарі винесено до додаткового завдання.
