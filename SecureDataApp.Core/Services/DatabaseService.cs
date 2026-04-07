using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.IO;
using SecureDataApp.Core.Models;

namespace SecureDataApp.Core.Services
{
    public class DatabaseService
    {
        private readonly string dbPath = "KsaSecureVault.db";
        public static event Action? OnDataChanged;

        public DatabaseService()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                
                // Security Logs Table
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS SecurityLogs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
                        Action TEXT NOT NULL,
                        Details TEXT NOT NULL,
                        Severity TEXT NOT NULL
                    );";
                command.ExecuteNonQuery();

                // UPDATED: VaultFiles Table to include FileData (BLOB)
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS VaultFiles (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FileName TEXT NOT NULL,
                        FilePath TEXT NOT NULL,
                        FileType TEXT,
                        FileData BLOB, -- This stores the actual file content
                        EncryptionDate DATETIME DEFAULT CURRENT_TIMESTAMP
                    );";
                command.ExecuteNonQuery();
            }
        }

        #region FILE OPERATIONS

        // UPDATED: Now accepts the actual file path to read bytes from PC/USB
        public void AddFileToVault(string name, string path)
        {
            string extension = System.IO.Path.GetExtension(path);
            
            // Step 1: Read the actual file bytes from the source (PC/USB/External)
            byte[] fileBytes = File.ReadAllBytes(path);

            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                
                // Step 2: Insert name, path, type, AND the actual bytes (FileData)
                command.CommandText = @"
                    INSERT INTO VaultFiles (FileName, FilePath, FileType, FileData) 
                    VALUES ($name, $path, $type, $data)";
                
                command.Parameters.AddWithValue("$name", name);
                command.Parameters.AddWithValue("$path", path);
                command.Parameters.AddWithValue("$type", extension);
                command.Parameters.AddWithValue("$data", fileBytes); // Storing the BLOB
                
                command.ExecuteNonQuery();
            }

            LogEvent("File Secured", $"Stored {name} into portable database.", "Success");
        }

        // NEW: Method to retrieve the bytes when user clicks 'Download'
        public byte[]? GetFileData(int fileId) // Added ? to make it nullable
            {
                using (var connection = new SqliteConnection($"Data Source={dbPath}"))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "SELECT FileData FROM VaultFiles WHERE Id = $id";
                    command.Parameters.AddWithValue("$id", fileId);

                    var result = command.ExecuteScalar();
                    return result as byte[]; // Safer conversion
                }
            }

            public List<SecurityLog> GetRecentLogs()
                {
                    var logs = new List<SecurityLog>();
                    using (var connection = new SqliteConnection($"Data Source={dbPath}"))
                    {
                        connection.Open();
                        var command = connection.CreateCommand();
                        command.CommandText = "SELECT Id, Timestamp, Action, Details, Severity FROM SecurityLogs ORDER BY Timestamp DESC LIMIT 10";
                        using var reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            logs.Add(new SecurityLog {
                                Id = reader.GetInt32(0),
                                Timestamp = reader.GetDateTime(1),
                                Action = reader.GetString(2),
                                Details = reader.GetString(3),
                                Severity = reader.GetString(4)
                            });
                        }
                    }
                    return logs;
                }

public int GetTotalLogCount()
{
    using var connection = new SqliteConnection($"Data Source={dbPath}");
    connection.Open();
    var command = connection.CreateCommand();
    command.CommandText = "SELECT COUNT(*) FROM SecurityLogs";
    return Convert.ToInt32(command.ExecuteScalar());
}

        public List<VaultFile> GetAllFiles()
        {
            var files = new List<VaultFile>();
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, FileName, FilePath, EncryptionDate FROM VaultFiles ORDER BY EncryptionDate DESC";
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        files.Add(new VaultFile
                        {
                            Id = reader.GetInt32(0),
                            FileName = reader.GetString(1),
                            FilePath = reader.GetString(2),
                            EncryptionDate = reader.GetDateTime(3)
                        });
                    }
                }
            }
            return files;
        }

        #endregion

        #region LOGGING OPERATIONS (Kept same as your original)
        public void LogEvent(string action, string details, string severity = "Informational")
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO SecurityLogs (Action, Details, Severity) VALUES ($action, $details, $severity)";
                command.Parameters.AddWithValue("$action", action);
                command.Parameters.AddWithValue("$details", details);
                command.Parameters.AddWithValue("$severity", severity);
                command.ExecuteNonQuery();
            }
            OnDataChanged?.Invoke();
        }
        #endregion
    }
}