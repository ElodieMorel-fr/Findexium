# P7CreateRestApi
This repository contains a RESTful API built with **ASP.NET Core** for managing financial data and users.
The API is secured using **JWT authentication** and **role-based authorization** with **Microsoft Identity**.

## Features
- Database created using Entity Framework Core with **Code-First approach**
- CRUD endpoints for each entity : BidList, CurvePoint, Rating, RuleName, Trade and User
- JWT authentication via the login endpoint
- Authorization : all routes need a valid JWT token and user management routes are restricted to the `Administrateur` role
- Logging of endpoint actions
- Unit tests for all services

## Prerequisites
- [.NET 6.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)
- MSSQL Server Developer or Express 2019, with SQL Server Management Studio (SSMS)
  - [MSSQL](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
  - [SSMS](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms?view=sql-server-ver16)

>Note: earlier versions of MSSQL Server should work fine, but have not been tested.

## Installation
### 1. Set the connection string
In the **P7CreateRestApi** project, update the connection string in the `appsettings.json` file :
```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;MultipleActiveResultSets=false"
  },
```
If you use **MSSQL Express**, you most likely need `Server=.\\SQLEXPRESS`:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;MultipleActiveResultSets=false"
```

### 2. Configure user secrets
To run the application, configure the following user secrets :
- `JWT:Key` : secret key used to sign JWT tokens
- `InitialAdminPassword` : password for the initial administrator account
  >Password requirements :
  >- At least 8 characters
  >- At least one uppercase letter
  >- At least one number
  >- At least one special character

From the project directory :
```bash
dotnet user-secrets init
dotnet user-secrets set "JWT:Key" "YOUR_SECRET_KEY_AT_LEAST_32_CHARACTERS"
dotnet user-secrets set "InitialAdminPassword" "YOUR_SECURE_ADMIN_PASSWORD"
```

### 3. Create the database

If you do not have the Entity Framework tool yet, install it :
```bash
dotnet tool install --global dotnet-ef
```
From the project directory, apply the Entity Framework migrations :
```bash
dotnet ef database update
```
Or, in Visual Studio, use the Package Manager Console : `Update-Database`.

### 4. Run the application
From the project directory :
```bash
dotnet run
```
You can then test the API with **Swagger**. The address is shown in the console (usually `/swagger`).

## Initial data
On the first run, the application automatically creates the following initial data :
- 2 roles : `Administrateur` and `Utilisateur`
- 1 user : username `admin`, assigned to the `Administrateur` role

>**Note :** Role names are defined as constants in the `Constants/Roles` class

## Authentication
1. Call `POST /Login` with the username `admin` and the password you set in `InitialAdminPassword` :
   ```json
   {
     "userName": "admin",
     "password": "YOUR_SECURE_ADMIN_PASSWORD"
   }
   ```
2. Copy the JWT token from the response
3. In Swagger, click **Authorize** and paste the token to use the other endpoints

## Tests
Run the unit tests from the solution directory :
```bash
dotnet test
```

## Developer
Elodie MOREL  
Project 7 of the OpenClassrooms path **Back-end developer: .NET**
