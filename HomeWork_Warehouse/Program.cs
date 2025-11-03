using System;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlTypes;

class Warehouse
{
    static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Sklad;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СКЛАДОМ ===");
            Console.WriteLine("1. Добавление данных");
            Console.WriteLine("2. Обновление данных");
            Console.WriteLine("3. Удаление данных");
            Console.WriteLine("4. Отчеты и аналитика");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddDataMenu();
                    break;
                case "2":
                    UpdateDataMenu();
                    break;
                case "3":
                    DeleteDataMenu();
                    break;
                case "4":
                    ReportsMenu();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    // Добавление данных
    static void AddDataMenu()
    {
        Console.Clear();
        Console.WriteLine("=== ДОБАВЛЕНИЕ ДАННЫХ ===");
        Console.WriteLine("1. Добавить тип товара");
        Console.WriteLine("2. Добавить поставщика");
        Console.WriteLine("3. Добавить товар");
        Console.Write("Выберите: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                AddProductType();
                break;
            case "2":
                AddSupplier();
                break;
            case "3":
                AddProduct();
                break;
            default:
                Console.WriteLine("Неверный выбор!");
                break;
        }
    }

    static void AddProductType()
    {
        Console.Write("Введите название типа товара: ");
        string typeName = Console.ReadLine();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "INSERT INTO ProductTypes (TypeName) VALUES (@TypeName)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TypeName", typeName);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Тип товара успешно добавлен!");
        }
    }

    static void AddSupplier()
    {
        Console.Write("Введите название поставщика: ");
        string name = Console.ReadLine();
        Console.Write("Введите контактную информацию: ");
        string contact = Console.ReadLine();
        Console.Write("Введите телефон: ");
        string phone = Console.ReadLine();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "INSERT INTO Suppliers (SupplierName, ContactInfo, Phone) VALUES (@Name, @Contact, @Phone)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Contact", contact);
            command.Parameters.AddWithValue("@Phone", phone);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Поставщик успешно добавлен!");
        }
    }

    static void AddProduct()
    {
        Console.Write("Введите название товара: ");
        string name = Console.ReadLine();
        Console.Write("Введите ID типа товара: ");
        int typeId = int.Parse(Console.ReadLine());
        Console.Write("Введите ID поставщика: ");
        int supplierId = int.Parse(Console.ReadLine());
        Console.Write("Введите количество: ");
        int quantity = int.Parse(Console.ReadLine());
        Console.Write("Введите цену: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.Write("Введите дату поставки (гггг-мм-дд): ");
        string deliveryDate = Console.ReadLine();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = @"INSERT INTO Products (ProductName, TypeId, SupplierId, Quantity, Price, DeliveryDate) 
                           VALUES (@Name, @TypeId, @SupplierId, @Quantity, @Price, @DeliveryDate)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@TypeId", typeId);
            command.Parameters.AddWithValue("@SupplierId", supplierId);
            command.Parameters.AddWithValue("@Quantity", quantity);
            command.Parameters.AddWithValue("@Price", price);
            command.Parameters.AddWithValue("@DeliveryDate", deliveryDate);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Товар успешно добавлен!");
        }
    }

    // Обновление данных
    static void UpdateDataMenu()
    {
        Console.Clear();
        Console.WriteLine("=== ОБНОВЛЕНИЕ ДАННЫХ ===");
        Console.WriteLine("1. Обновить товар");
        Console.WriteLine("2. Обновить поставщика");
        Console.WriteLine("3. Обновить тип товара");
        Console.Write("Выберите: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                UpdateProduct();
                break;
            case "2":
                UpdateSupplier();
                break;
            case "3":
                UpdateProductType();
                break;
            default:
                Console.WriteLine("Неверный выбор!");
                break;
        }
    }

    static void UpdateProduct()
    {
        Console.Write("Введите ID товара для обновления: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Введите новое название товара: ");
        string name = Console.ReadLine();
        Console.Write("Введите новое количество: ");
        int quantity = int.Parse(Console.ReadLine());
        Console.Write("Введите новую цену: ");
        decimal price = decimal.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "UPDATE Products SET ProductName = @Name, Quantity = @Quantity, Price = @Price WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Quantity", quantity);
            command.Parameters.AddWithValue("@Price", price);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Товар успешно обновлен!");
            else
                Console.WriteLine("Товар с указанным ID не найден!");
        }
    }

    static void UpdateSupplier()
    {
        Console.Write("Введите ID поставщика для обновления: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Введите новое название поставщика: ");
        string name = Console.ReadLine();
        Console.Write("Введите новую контактную информацию: ");
        string contact = Console.ReadLine();
        Console.Write("Введите новый телефон: ");
        string phone = Console.ReadLine();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "UPDATE Suppliers SET SupplierName = @Name, ContactInfo = @Contact, Phone = @Phone WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Contact", contact);
            command.Parameters.AddWithValue("@Phone", phone);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Поставщик успешно обновлен!");
            else
                Console.WriteLine("Поставщик с указанным ID не найден!");
        }
    }

    static void UpdateProductType()
    {
        Console.Write("Введите ID типа товара для обновления: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Введите новое название типа: ");
        string typeName = Console.ReadLine();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "UPDATE ProductTypes SET TypeName = @TypeName WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@TypeName", typeName);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Тип товара успешно обновлен!");
            else
                Console.WriteLine("Тип товара с указанным ID не найден!");
        }
    }

    // Удаление данных
    static void DeleteDataMenu()
    {
        Console.Clear();
        Console.WriteLine("=== УДАЛЕНИЕ ДАННЫХ ===");
        Console.WriteLine("1. Удалить товар");
        Console.WriteLine("2. Удалить поставщика");
        Console.WriteLine("3. Удалить тип товара");
        Console.Write("Выберите: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                DeleteProduct();
                break;
            case "2":
                DeleteSupplier();
                break;
            case "3":
                DeleteProductType();
                break;
            default:
                Console.WriteLine("Неверный выбор!");
                break;
        }
    }

    static void DeleteProduct()
    {
        Console.Write("Введите ID товара для удаления: ");
        int id = int.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "DELETE FROM Products WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Товар успешно удален!");
            else
                Console.WriteLine("Товар с указанным ID не найден!");
        }
    }

    static void DeleteSupplier()
    {
        Console.Write("Введите ID поставщика для удаления: ");
        int id = int.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            // Сначала проверяем, есть ли товары у этого поставщика
            string checkQuery = "SELECT COUNT(*) FROM Products WHERE SupplierId = @Id";
            SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
            checkCommand.Parameters.AddWithValue("@Id", id);
            int productCount = (int)checkCommand.ExecuteScalar();

            if (productCount > 0)
            {
                Console.WriteLine("Нельзя удалить поставщика, у которого есть товары на складе!");
                return;
            }

            string query = "DELETE FROM Suppliers WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Поставщик успешно удален!");
            else
                Console.WriteLine("Поставщик с указанным ID не найден!");
        }
    }

    static void DeleteProductType()
    {
        Console.Write("Введите ID типа товара для удаления: ");
        int id = int.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            // Сначала проверяем, есть ли товары этого типа
            string checkQuery = "SELECT COUNT(*) FROM Products WHERE TypeId = @Id";
            SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
            checkCommand.Parameters.AddWithValue("@Id", id);
            int productCount = (int)checkCommand.ExecuteScalar();

            if (productCount > 0)
            {
                Console.WriteLine("Нельзя удалить тип товара, к которому привязаны товары!");
                return;
            }

            string query = "DELETE FROM ProductTypes WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            int result = command.ExecuteNonQuery();
            if (result > 0)
                Console.WriteLine("Тип товара успешно удален!");
            else
                Console.WriteLine("Тип товара с указанным ID не найден!");
        }
    }

    // Отчеты и аналитика
    static void ReportsMenu()
    {
        Console.Clear();
        Console.WriteLine("=== ОТЧЕТЫ И АНАЛИТИКА ===");
        Console.WriteLine("1. Поставщик с наибольшим количеством товаров");
        Console.WriteLine("2. Поставщик с наименьшим количеством товаров");
        Console.WriteLine("3. Тип товаров с наибольшим количеством");
        Console.WriteLine("4. Тип товаров с наименьшим количеством");
        Console.WriteLine("5. Товары по количеству дней с поставки");
        Console.Write("Выберите: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                ShowSupplierWithMaxProducts();
                break;
            case "2":
                ShowSupplierWithMinProducts();
                break;
            case "3":
                ShowTypeWithMaxProducts();
                break;
            case "4":
                ShowTypeWithMinProducts();
                break;
            case "5":
                ShowProductsByDeliveryDays();
                break;
            default:
                Console.WriteLine("Неверный выбор!");
                break;
        }
    }

    static void ShowSupplierWithMaxProducts()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = @"
                SELECT TOP 1 s.SupplierName, SUM(p.Quantity) as TotalQuantity
                FROM Suppliers s
                JOIN Products p ON s.Id = p.SupplierId
                GROUP BY s.Id, s.SupplierName
                ORDER BY TotalQuantity DESC";

            SqlCommand command = new SqlCommand(query, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Поставщик с наибольшим количеством товаров:");
                    Console.WriteLine($"Название: {reader["SupplierName"]}");
                    Console.WriteLine($"Общее количество: {reader["TotalQuantity"]}");
                }
            }
        }
    }

    static void ShowSupplierWithMinProducts()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = @"
                SELECT TOP 1 s.SupplierName, SUM(p.Quantity) as TotalQuantity
                FROM Suppliers s
                JOIN Products p ON s.Id = p.SupplierId
                GROUP BY s.Id, s.SupplierName
                ORDER BY TotalQuantity ASC";

            SqlCommand command = new SqlCommand(query, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Поставщик с наименьшим количеством товаров:");
                    Console.WriteLine($"Название: {reader["SupplierName"]}");
                    Console.WriteLine($"Общее количество: {reader["TotalQuantity"]}");
                }
            }
        }
    }

    static void ShowTypeWithMaxProducts()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = @"
                SELECT TOP 1 t.TypeName, SUM(p.Quantity) as TotalQuantity
                FROM ProductTypes t
                JOIN Products p ON t.Id = p.TypeId
                GROUP BY t.Id, t.TypeName
                ORDER BY TotalQuantity DESC";

            SqlCommand command = new SqlCommand(query, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Тип товаров с наибольшим количеством:");
                    Console.WriteLine($"Тип: {reader["TypeName"]}");
                    Console.WriteLine($"Общее количество: {reader["TotalQuantity"]}");
                }
            }
        }
    }

    static void ShowTypeWithMinProducts()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = @"
                SELECT TOP 1 t.TypeName, SUM(p.Quantity) as TotalQuantity
                FROM ProductTypes t
                JOIN Products p ON t.Id = p.TypeId
                GROUP BY t.Id, t.TypeName
                ORDER BY TotalQuantity ASC";

            SqlCommand command = new SqlCommand(query, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Тип товаров с наименьшим количеством:");
                    Console.WriteLine($"Тип: {reader["TypeName"]}");
                    Console.WriteLine($"Общее количество: {reader["TotalQuantity"]}");
                }
            }
        }
    }

    static void ShowProductsByDeliveryDays()
    {
        Console.Write("Введите количество дней: ");
        int days = int.Parse(Console.ReadLine());

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = @"
                SELECT ProductName, DeliveryDate, Quantity
                FROM Products 
                WHERE DATEDIFF(day, DeliveryDate, GETDATE()) >= @Days
                ORDER BY DeliveryDate";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Days", days);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                Console.WriteLine($"Товары, поставленные более {days} дней назад:");
                bool hasData = false;

                while (reader.Read())
                {
                    hasData = true;
                    Console.WriteLine($"Товар: {reader["ProductName"]}, Дата поставки: {reader["DeliveryDate"]:d}, Количество: {reader["Quantity"]}");
                }

                if (!hasData)
                    Console.WriteLine("Товары не найдены.");
            }
        }
    }
}