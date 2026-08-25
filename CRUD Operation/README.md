# College Management System

A simple ASP.NET Core MVC student CRUD application using Entity Framework Core and MySQL.

## Run the project

1. Install MySQL and create the database:

   ```sql
   CREATE DATABASE college_management;
   ```

2. Open `appsettings.json` and replace `YOUR_PASSWORD` with the password for the local MySQL `root` user. The password is kept in configuration and is not hardcoded in C#.

3. Install the EF command-line tool once, if needed:

   ```bash
   dotnet tool install --global dotnet-ef
   ```

4. Create the `Students` table with a migration:

   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. Start the application:

   ```bash
   dotnet run
   ```

Open the URL shown in the terminal. The default page is the student list.