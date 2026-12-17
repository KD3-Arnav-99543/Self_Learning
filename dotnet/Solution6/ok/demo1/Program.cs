
using System;
using System.Reflection;

// Custom Attribute for Table Name
[AttributeUsage(AttributeTargets.Class)]
class TableAttribute : Attribute
{
    public string Name { get; }

    public TableAttribute(string name)
    {
        Name = name;
    }
}

// Custom Attribute for Column Name
[AttributeUsage(AttributeTargets.Property)]
class ColumnAttribute : Attribute
{
    public string Name { get; }

    public ColumnAttribute(string name)
    {
        Name = name;
    }
}

// Custom Attribute for Primary Key
[AttributeUsage(AttributeTargets.Property)]
class PrimaryKeyAttribute : Attribute
{
}

// Student Model
[Table("Students")]
class Student
{
    [PrimaryKey]
    [Column("StudentId")]
    public int Id { get; set; }

    [Column("StudentName")]
    public string Name { get; set; }

    [Column("Age")]
    public int Age { get; set; }
}

// ORM SQL Generator
class SQLGenerator
{
    // Generate CREATE TABLE Query
    public static string GenerateCreateTable(Type type)
    {
        string tableName =
            type.GetCustomAttribute<TableAttribute>()?.Name
            ?? type.Name;

        PropertyInfo[] properties = type.GetProperties();

        string sql = "CREATE TABLE " + tableName + " (";

        foreach (PropertyInfo property in properties)
        {
            string columnName =
                property.GetCustomAttribute<ColumnAttribute>()?.Name
                ?? property.Name;

            string dataType = GetSqlType(property.PropertyType);

            bool isPrimaryKey =
                property.GetCustomAttribute<PrimaryKeyAttribute>() != null;

            sql += columnName + " " + dataType;

            if (isPrimaryKey)
            {
                sql += " PRIMARY KEY";
            }

            sql += ", ";
        }

        sql = sql.TrimEnd(',', ' ') + ");";

        return sql;
    }

    // Convert C# Data Types into SQL Data Types
    public static string GetSqlType(Type type)
    {
        if (type == typeof(int))
            return "INT";

        if (type == typeof(string))
            return "NVARCHAR(100)";

        if (type == typeof(double))
            return "FLOAT";

        if (type == typeof(decimal))
            return "DECIMAL(18,2)";

        if (type == typeof(bool))
            return "BIT";

        return "NVARCHAR(100)";
    }

    // Generate INSERT Query
    public static string GenerateInsert(object obj)
    {
        Type type = obj.GetType();

        string tableName =
            type.GetCustomAttribute<TableAttribute>()?.Name
            ?? type.Name;

        PropertyInfo[] properties = type.GetProperties();

        string columns = "";
        string values = "";

        foreach (PropertyInfo property in properties)
        {
            string columnName =
                property.GetCustomAttribute<ColumnAttribute>()?.Name
                ?? property.Name;

            object value = property.GetValue(obj);

            columns += columnName + ", ";

            if (value is string)
                values += "'" + value + "', ";
            else
                values += value + ", ";
        }

        columns = columns.TrimEnd(',', ' ');
        values = values.TrimEnd(',', ' ');

        return "INSERT INTO " + tableName +
               " (" + columns + ") VALUES (" + values + ");";
    }
}

class Program
{
    static void Main()
    {
        // Generate CREATE TABLE SQL
        Console.WriteLine("CREATE TABLE QUERY:");

        string createQuery =
            SQLGenerator.GenerateCreateTable(typeof(Student));

        Console.WriteLine(createQuery);

        // Create Student Object
        Student student = new Student()
        {
            Id = 1,
            Name = "Rahul",
            Age = 22
        };

        // Generate INSERT SQL
        Console.WriteLine("\nINSERT QUERY:");

        string insertQuery =
            SQLGenerator.GenerateInsert(student);

        Console.WriteLine(insertQuery);
    }
}
