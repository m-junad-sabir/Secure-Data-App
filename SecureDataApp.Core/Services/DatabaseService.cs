using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.IO;
using SecureDataApp.Core.Models;

namespace SecureDataApp.Core.Services
{
    public class DatabaseService
    {
        // The database file will be created in the same folder as your .exe
        private readonly string dbPath = "KsaSecureVault.db";

        // Static event to notify the UI (Dashboard) to refresh when data changes
        public static event Action OnDataChanged;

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
                
                // 1. Create Table for Security Audit Logs
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS SecurityLogs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
                        Action TEXT NOT NULL,
                        Details TEXT NOT NULL,
                        Severity TEXT NOT NULL
                    );";
                command.ExecuteNonQuery();

                // 2. Create Table for File Metadata (Tracking PDFs, Images, Excel, etc.)
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS VaultFiles (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FileName TEXT NOT NULL,
                        FilePath TEXT NOT NULL,
                        FileType TEXT,
                        EncryptionDate DATETIME DEFAULT CURRENT_TIMESTAMP
                    );";
                command.ExecuteNonQuery();
            }
        }

        #region LOGGING OPERATIONS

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

            // Trigger UI Refresh
            OnDataChanged?.Invoke();
        }

        public List<SecurityLog> GetRecentLogs()
        {
            var logs = new List<SecurityLog>();
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Timestamp, Action, Details, Severity FROM SecurityLogs ORDER BY Timestamp DESC LIMIT 10";
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        logs.Add(new SecurityLog
                        {
                            Id = reader.GetInt32(0),
                            Timestamp = reader.GetDateTime(1),
                            Action = reader.GetString(2),
                            Details = reader.GetString(3),
                            Severity = reader.GetString(4)
                        });
                    }
                }
            }
            return logs;
        }

        public int GetTotalLogCount()
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM SecurityLogs";
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        #endregion

        #region FILE OPERATIONS

        public void AddFileToVault(string name, string path)
        {
            string extension = System.IO.Path.GetExtension(path);

            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO VaultFiles (FileName, FilePath, FileType) VALUES ($name, $path, $type)";
                command.Parameters.AddWithValue("$name", name);
                command.Parameters.AddWithValue("$path", path);
                command.Parameters.AddWithValue("$type", extension);
                command.ExecuteNonQuery();
            }

            // Automatically log that a new file was secured
            LogEvent("File Secured", $"Added {name} ({extension}) to vault.", "Success");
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
    }
}