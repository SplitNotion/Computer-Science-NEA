using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypingImprovementProgram.Database
{
    // This class simply contains the connection string, which is used to connect to the SQL Server, which is used in every query in the DatabaseManager class.
    internal class DatabaseConnection 
    {
        public static string connectionString = "Server=(localdb)\\ProjectModels;Initial Catalog = dbTypingImprovement; Integrated Security = True; Connect Timeout = 30;";
    }
}
