
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace p
{
    internal static class DatabaseConfig
    {
        public static string GetConnectionString()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["AssetFlowDB"];
            
            if (settings == null)
            {
                throw new InvalidOperationException(
                    "AssetFlowDB connection string was not found in App.config."
                );
            }

            string password = Environment.GetEnvironmentVariable(
                "ASSETFLOW_DB_PASSWORD",
                EnvironmentVariableTarget.User
            );

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "SQL Server password is not configured."
                );
            }

            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(settings.ConnectionString);

            builder.Password = password;
            builder.PersistSecurityInfo = false;

            return builder.ConnectionString;
        }
    }
}
