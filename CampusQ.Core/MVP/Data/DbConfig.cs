using System;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using CampusQ.MVP.Data;

namespace CampusQ.MVP.Data
{
    public static class DbConfig
    {
        public static string ConnectionString { get; set; } = "Data Source=MSI;Initial Catalog=CampusQ;Integrated Security=True;TrustServerCertificate=True";

        public static void EnsureDatabaseAndTables()
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(ConnectionString);
                var database = builder.InitialCatalog;
                if (string.IsNullOrWhiteSpace(database))
                {
                    // fallback name
                    database = "CampusQ";
                    builder.InitialCatalog = database;
                    ConnectionString = builder.ConnectionString;
                }

                var masterBuilder = new SqlConnectionStringBuilder(ConnectionString)
                {
                    InitialCatalog = "master"
                };

                using (var conn = new SqlConnection(masterBuilder.ConnectionString))
                {
                    conn.Open();
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = $"IF DB_ID(N'{database}') IS NULL CREATE DATABASE [{database}];";
                    cmd.ExecuteNonQuery();
                }

                var targetBuilder = new SqlConnectionStringBuilder(ConnectionString)
                {
                    InitialCatalog = database
                };

                using (var conn = new SqlConnection(targetBuilder.ConnectionString))
                {
                    conn.Open();
                    using var cmd = conn.CreateCommand();

                    cmd.CommandText = @"IF OBJECT_ID(N'dbo.Users') IS NULL
BEGIN
CREATE TABLE dbo.Users(
    Username NVARCHAR(100) PRIMARY KEY,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Salt NVARCHAR(200) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
);
END";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"IF OBJECT_ID(N'dbo.Queue') IS NULL
BEGIN
CREATE TABLE dbo.Queue(
    TicketNumber INT IDENTITY(1,1) PRIMARY KEY,
    ServiceTicketNumber INT NOT NULL DEFAULT(0),
    Purpose NVARCHAR(200) NOT NULL,
    Service NVARCHAR(100) NOT NULL,
    TimeAdded DATETIME2 NOT NULL
);
END";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"IF OBJECT_ID(N'dbo.QueueHistory') IS NULL
BEGIN
CREATE TABLE dbo.QueueHistory(
    TicketNumber INT PRIMARY KEY,
    ServiceTicketNumber INT NOT NULL DEFAULT(0),
    Purpose NVARCHAR(200) NOT NULL,
    Service NVARCHAR(100) NOT NULL,
    TimeAdded DATETIME2 NOT NULL,
    ServedAt DATETIME2 NOT NULL
);
END";
                    cmd.ExecuteNonQuery();

                    // Create indices for performance optimization
                    CreateIndices(conn);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"EnsureDatabaseAndTables failed: {ex}");
                Trace.TraceError($"EnsureDatabaseAndTables failed: {ex}");
            }
        }

        /// <summary>
        /// Creates performance indices on Queue and QueueHistory tables for Service, Purpose, and TimeAdded filtering.
        /// Indices help optimize queries for admission, cashier, and registrar queue filtering.
        /// </summary>
        private static void CreateIndices(SqlConnection conn)
        {
            try
            {
                using var cmd = conn.CreateCommand();

                // Index on Queue table for Service filtering (used for Admission, Cashier, Registrar queries)
                cmd.CommandText = @"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Queue_Service' AND object_id = OBJECT_ID('dbo.Queue'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Queue_Service ON dbo.Queue (Service) INCLUDE (ServiceTicketNumber, Purpose, TimeAdded);
END";
                cmd.ExecuteNonQuery();

                // Index on Queue table for Service + Purpose filtering (specific queue filtering)
                cmd.CommandText = @"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Queue_Service_Purpose' AND object_id = OBJECT_ID('dbo.Queue'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Queue_Service_Purpose ON dbo.Queue (Service, Purpose) INCLUDE (ServiceTicketNumber, TimeAdded);
END";
                cmd.ExecuteNonQuery();

                // Index on Queue table for TimeAdded sorting
                cmd.CommandText = @"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Queue_TimeAdded' AND object_id = OBJECT_ID('dbo.Queue'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Queue_TimeAdded ON dbo.Queue (TimeAdded) INCLUDE (Service, Purpose, ServiceTicketNumber);
END";
                cmd.ExecuteNonQuery();

                // Index on QueueHistory table for Service filtering
                cmd.CommandText = @"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_QueueHistory_Service' AND object_id = OBJECT_ID('dbo.QueueHistory'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_QueueHistory_Service ON dbo.QueueHistory (Service) INCLUDE (ServiceTicketNumber, Purpose, TimeAdded, ServedAt);
END";
                cmd.ExecuteNonQuery();

                // Index on QueueHistory table for ServedAt sorting (historical reports)
                cmd.CommandText = @"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_QueueHistory_ServedAt' AND object_id = OBJECT_ID('dbo.QueueHistory'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_QueueHistory_ServedAt ON dbo.QueueHistory (ServedAt DESC) INCLUDE (Service, Purpose, TimeAdded);
END";
                cmd.ExecuteNonQuery();

                Debug.WriteLine("Database indices created successfully.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"CreateIndices failed: {ex}");
                // Non-critical error - don't throw, just log
            }
        }
    }
}
