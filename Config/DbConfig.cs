using Microsoft.Data.SqlClient;


namespace SecureLoginApp.Config
{
  public class DbConfig{

    private const string DB_NAME = "SecureLoginApp";
    private const string SERVER = "localhost,8081";

    private const string USER = "sa";

    private const string PASS = "StrongPassword123!";

    private readonly string connectionString = $"Server={SERVER};Database={DB_NAME};User Id= {USER}; Password= {PASS};TrustServerCertificate=True;Encrypt=False;";


    public SqlConnection GetConnection()
    {
      return new SqlConnection(connectionString);
    }

  }
}