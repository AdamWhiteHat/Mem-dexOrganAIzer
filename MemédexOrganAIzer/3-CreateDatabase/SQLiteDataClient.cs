using System;
using System.IO;
using System.Linq;
using System.Data;
using System.Data.SQLite;
using System.Collections.Generic;

namespace MemédexOrganAIzer._3_CreateDatabase
{
	public class SqliteDataClient : IDisposable
	{
		private string _dbFilePath;
		private static string _connectionString;
		private Lazy<SQLiteConnection> _connection = new Lazy<SQLiteConnection>(() => OpenConnection(_connectionString));

		public SqliteDataClient(string dbFilePath)
		{
			_dbFilePath = dbFilePath;
			_connectionString = BuildConnectionString(_dbFilePath);
			PrepareDatabase();
		}

		private static string BuildConnectionString(string dbFilePath)
		{
			return $"Data Source=\"{dbFilePath}\";Version=3;";
		}

		private void PrepareDatabase()
		{
			if (!File.Exists(_dbFilePath))
			{
				SQLiteConnection.CreateFile(_dbFilePath);

				try
				{
					using (SQLiteConnection conn = SqliteDataClient.OpenConnection(_connectionString))
					{
						ExecuteNonQuery(conn, SqlStrings.CreateTable);
					}
				}
				catch
				{
					File.Delete(_dbFilePath);
				}
			}
		}

		private static SQLiteConnection OpenConnection(string connectionString)
		{
			SQLiteConnection sqliteConnection = new SQLiteConnection(connectionString);

			sqliteConnection.Open();

			return sqliteConnection;
		}

		public void Dispose()
		{
			if (_connection != null && _connection.IsValueCreated)
			{
				SQLiteConnection copy = _connection.Value;
				_connection = null;
				copy.Close();
				copy.Dispose();
				copy = null;
			}
		}

		public int InsertRow(string tableName, List<SQLiteParameter> sqlParameters)
		{
			string commandText = 
				string.Join(" ",
					new string[]
					{
                        $"INSERT INTO [{tableName}]",
						$"([{string.Join("],[", sqlParameters.Select(s => s.ParameterName.Replace("@", "")))}])",
						"VALUES",
						$"({string.Join(",", sqlParameters.Select(s => s.ParameterName))})"
                    }
				);
			return ExecuteNonQuery(_connection.Value, commandText, sqlParameters);
		}

		private static int ExecuteNonQuery(SQLiteConnection connection, string command, IEnumerable<SQLiteParameter> parameters = null)
		{
			int result = -1;
			using (SQLiteCommand cmd = connection.CreateCommand())
			{
				cmd.CommandText = command;
				if (parameters != null && parameters.Any())
				{
					cmd.Parameters.AddRange(parameters.ToArray());
				}
				result = cmd.ExecuteNonQuery();
			}
			return result;
		}

		private static object ExecuteScalar(SQLiteConnection connection, string command, IEnumerable<SQLiteParameter> parameters = null)
		{
			object result = null;
			using (SQLiteCommand cmd = connection.CreateCommand())
			{
				cmd.CommandText = command;
				if (parameters != null && parameters.Any())
				{
					cmd.Parameters.AddRange(parameters.ToArray());
				}
				result = cmd.ExecuteScalar();
			}
			return result;
		}
	}
}
