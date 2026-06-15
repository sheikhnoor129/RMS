using System.Configuration;
using System.Data.SqlClient;

namespace RentalManagement.Core.Helpers
{
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                var connectionSetting = ConfigurationManager.ConnectionStrings["RentalDB"];
                if (connectionSetting == null)
                {
                    throw new ConfigurationErrorsException("Database connection string 'RentalDB' is not configured in App.config.");
                }
                return connectionSetting.ConnectionString;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
