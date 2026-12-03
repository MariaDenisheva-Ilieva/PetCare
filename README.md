# PetCare – Ветеринарна клиника

PetCare е уеб приложение за записване на ветеринарни прегледи и преглед
на медицинската история на домашни любимци. Интерфейсът е на български.

## Стартиране във Visual Studio

1. Инсталирайте Visual Studio с поддръжка за ASP.NET, .NET 9 SDK и SQL Server Express.
2. Клонирайте хранилището и отворете `PetCare.sln`.
3. Задайте `PetCare.Web` като стартиращ проект.
4. Проверете `ConnectionStrings:PetCareConnection` в `PetCare.Web/appsettings.json`.
   По подразбиране приложението използва локална инстанция `.\SQLEXPRESS`,
   Windows Authentication и база `PetCareDb`. Ако вашата инстанция е с друго
   име, променете стойността на `Server`.
5. Изберете **Build → Build Solution**.
6. Отворете **Tools → NuGet Package Manager → Package Manager Console** и изпълнете:

   ```powershell
   Update-Database -Project PetCare.Data -StartupProject PetCare.Web
   ```

7. Стартирайте с **Ctrl + F5**. Миграциите добавят двама примерни ветеринари.
   При стартиране приложението създава ролите `User` и `Administrator`, ако липсват.
8. Изберете **„Регистрация“**, създайте тестов акаунт и влезте.
   Отворете **„Моят профил“**, запазете данните си и добавете любимец.