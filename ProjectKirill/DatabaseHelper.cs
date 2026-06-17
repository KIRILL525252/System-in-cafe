using System;
using Microsoft.Data.SqlClient;

public static class DatabaseHelper
{
    // Строка подключения к системной базе master для создания основной БД
    private static string masterConnectionString = @"Server=(localdb)\mssqllocaldb;Database=master;Trusted_Connection=True;";
    // Строка подключения к нашей базе "CafeDB"
    private static string dbConnectionString = @"Server=(localdb)\mssqllocaldb;Database=CafeDB;Trusted_Connection=True;";

    public static void InitializeDatabase()
    {
        using (var connection = new SqlConnection(masterConnectionString))
        {
            connection.Open();
            // Проверяем, существует ли база, если нет — создаем
            var checkDbQuery = "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CafeDB') CREATE DATABASE CafeDB";
            using (var command = new SqlCommand(checkDbQuery, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        // Создаем таблицы внутри CafeDB
        using (var connection = new SqlConnection(dbConnectionString))
        {
            connection.Open();
            string createTablesScript = @"
                -- 1. Тип Блюда
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Type_Dish' AND xtype='U')
                CREATE TABLE Type_Dish (
                    ID INT PRIMARY KEY IDENTITY,
                    Name NVARCHAR(100) NOT NULL
                );

                -- 2. Клиенты
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clients' AND xtype='U')
                CREATE TABLE Clients (
                    ID_Client INT PRIMARY KEY IDENTITY,
                    FirstName NVARCHAR(50) NOT NULL,
                    LastName NVARCHAR(50) NOT NULL,
                    MiddleName NVARCHAR(50),
                    Phone NVARCHAR(20) NOT NULL,
                    Email NVARCHAR(100),
                    RegDate DATE DEFAULT GETDATE(),
                    Address NVARCHAR(200)
                );

                -- 3. Блюдо
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Dish' AND xtype='U')
                CREATE TABLE Dish (
                    ID_Dish INT PRIMARY KEY IDENTITY,
                    ID_Type INT FOREIGN KEY REFERENCES Type_Dish(ID),
                    Name NVARCHAR(100) NOT NULL,
                    Price DECIMAL(10,2) NOT NULL,
                    StockQuantity INT NOT NULL,
                    Description NVARCHAR(MAX)
                );

                -- 4. Учет заказов
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Orders' AND xtype='U')
                CREATE TABLE Orders (
                    ID_Order INT PRIMARY KEY IDENTITY,
                    ID_Dish INT FOREIGN KEY REFERENCES Dish(ID_Dish),
                    ID_Client INT FOREIGN KEY REFERENCES Clients(ID_Client),
                    OrderDate DATETIME DEFAULT GETDATE(),
                    Quantity INT NOT NULL
                );

                -- 5. План счетов
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Accounts' AND xtype='U')
                CREATE TABLE Accounts (
                    ID INT PRIMARY KEY IDENTITY,
                    Name NVARCHAR(100),
                    ID_Order INT FOREIGN KEY REFERENCES Orders(ID_Order),
                    TotalSum DECIMAL(10,2) NOT NULL
                );
            ";
            using (var command = new SqlCommand(createTablesScript, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
