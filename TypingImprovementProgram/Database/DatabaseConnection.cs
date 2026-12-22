using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypingImprovementProgram.Database
{
    // This class is simply used to provide the connection string so that the DatabaseManager class can connect to SQL Server
    internal class DatabaseConnection 
    {
        public static string connectionString = "Server=(localdb)\\ProjectModels;Initial Catalog = dbTypingImprovement; Integrated Security = True; Connect Timeout = 30;";
    }
}
