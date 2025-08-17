namespace NAJA_Food.Services
{
    public class DatabaseConnection
    {
        private static DatabaseConnection _instance;
        private static readonly object _lock = new object();

        public string ConnectionString { get; }

        private DatabaseConnection()
        {
            ConnectionString = "Server=.;Database=NAJA_STORE;Integrated Security=True;Encrypt=False;";
        }

        public static DatabaseConnection Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new DatabaseConnection();
                    }
                }
                return _instance;
            }
        }
    }
}
