using Microsoft.Data.SqlClient;
using System.Data;
using TypingImprovementProgram.Algorithms.UserManagement;
using TypingImprovementProgram.Algorithms.WordAnalysis;
using TypingImprovementProgram.Models;

namespace TypingImprovementProgram.Database
{
    // This class' purpose is to handle all interactions between the system and the database.
    // This includes adding, editing, retrieving and deleting data from the database for the use of the application through the use of SQL Queries.
    internal class DatabaseManager
    {
        private static SqlConnection GetConnection()
        {
            return new SqlConnection(DatabaseConnection.connectionString);
        }

        public Dictionary<string, int> BigramIDs { get; set; }

        public DatabaseManager()
        {
            BigramIDs = new Dictionary<string, int>();
        }

        #region InitalTableGenerationInsertion
        // method which creates all necessary SQL tables required for the program. Checks whether they already exist also.
        public static bool CreateTables()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                        DECLARE @TableCreated BIT = 0;

                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'Words'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE Words
                            (
                                WordID INT PRIMARY KEY IDENTITY(1,1),
                                Word VARCHAR(50) NOT NULL,
                                WordLength INT NOT NULL,
                                DifficultyScore INT NOT NULL
                            );
                        END;


                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'WordLetters'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE WordLetters
                            (
                                WordLetterID INT PRIMARY KEY IDENTITY(1,1),
                                WordID INT NOT NULL,
                                Letter CHAR(1) NOT NULL,
                                Frequency INT NOT NULL,
                                FOREIGN KEY (WordID) REFERENCES Words(WordID)
                            );
                        END;


                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'WordDifficulty'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE WordDifficulty
                            (
                                WordID INT PRIMARY KEY,
                                LengthScore INT NOT NULL,
                                AlternatingScore INT NOT NULL,
                                SameCharScore INT NOT NULL,
                                RareCharScore INT NOT NULL,
                                SameFingerScore INT NOT NULL,
                                DistanceScore FLOAT NOT NULL,
                                TotalScore INT NOT NULL,
                                FOREIGN KEY (WordID) REFERENCES Words(WordID)
                            );
                        END;

                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'PossibleBigrams'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE PossibleBigrams
                            (
                                BigramID INT PRIMARY KEY IDENTITY(1,1),
                                Bigram CHAR(2) UNIQUE NOT NULL,
                                BigramFrequency INT NOT NULL
                            );
                        END;

                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'WordBigrams'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE WordBigrams
                            (
                                WordID INT,
                                BigramID INT,
                                
                                PRIMARY KEY (WordID, BigramID),
                                FOREIGN KEY (WordID) REFERENCES Words(WordID),
                                FOREIGN KEY (BigramID) REFERENCES PossibleBigrams(BigramID)
                            );
                        END;

                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'Users'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE Users
                            (
                                UserID INT PRIMARY KEY IDENTITY(1,1),
                                Username VARCHAR(50) NOT NULL,
                                PasswordHash VARCHAR(1000) NOT NULL,
                                BaselineCompleted BIT NOT NULL
                            );
                        END


                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'Tests' 
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE Tests
                            (
                                TestID INT PRIMARY KEY IDENTITY(1,1),
                                UserID INT NOT NULL,
                                TestNote VARCHAR(30) NOT NULL,
                                TestDate DATETIME NOT NULL,
                                TotalWords INT NOT NULL,
                                Difficulty VARCHAR(10) NOT NULL,
                                NetWPM FLOAT NOT NULL,
                                RawWPM FLOAT NOT NULL,
                                Accuracy FLOAT NOT NULL,
                                TotalMistakes INT NOT NULL,
                                TestDuration FLOAT NOT NULL,
                                FOREIGN KEY (UserID) REFERENCES Users(UserID)
                            );
                        END

                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'TestProblemLetters'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE TestProblemLetters
                            (
                                TestProblemLetterID INT PRIMARY KEY IDENTITY(1,1),
                                TestID INT NOT NULL,
                                Letter CHAR(1) NOT NULL,
                                ErrorRate FLOAT NOT NULL,
                                Hesitation BIT NOT NULL,

                                FOREIGN KEY (TestID) REFERENCES Tests(TestID)
                            );
                        END

                        IF NOT EXISTS (
                            SELECT *
                            FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'TestProblemBigrams'
                        )
                        BEGIN
                            SET @TableCreated = 1;
                            CREATE TABLE TestProblemBigrams
                            (
                                TestProblemBigramID INT PRIMARY KEY IDENTITY(1,1),
                                TestID INT NOT NULL,
                                Bigram VARCHAR(2) NOT NULL,
                                ErrorRate FLOAT NOT NULL,
                                Hesitation BIT NOT NULL,

                                FOREIGN KEY (TestID) REFERENCES Tests(TestID)
                            );
                        END

                        SELECT @TableCreated
                        ";


                using (var command = new SqlCommand(sql, connection))
                {
                    bool tableCreated = Convert.ToBoolean(command.ExecuteScalar());
                    return tableCreated;
                }
            }
        }

        // method which inserts all corresponding data into the database tables
        public void InsertIntoTables(Word word)
        {
            int wordID;
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"INSERT INTO Words (Word, WordLength, DifficultyScore) OUTPUT INSERTED.WordID VALUES (@word, @length, @score)";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@word", word.Text);
                    command.Parameters.AddWithValue("@length", word.Length);
                    command.Parameters.AddWithValue("@score", word.Difficulty.TotalScore);

                    // returns first column of the first row in the result (so wordID is accessed for each given command)
                    wordID = (int)command.ExecuteScalar(); 
                }
            }
            InsertIntoWordLetters(wordID, word);
            InsertIntoWordDifficulty(wordID, word.Difficulty);
            InsertIntoWordBigrams(wordID, word, BigramIDs);
        }

        private static void InsertIntoWordLetters(int wordID, Word word)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"INSERT INTO WordLetters (WordID, Letter, Frequency) VALUES (@WordID, @Letter, @Frequency)";

                foreach (var letter in word.LetterFrequency)
                {
                    using (var command = new SqlCommand(sql, connection))
                    {

                        command.Parameters.AddWithValue("@WordID", wordID);
                        command.Parameters.AddWithValue("@Letter", letter.Key);
                        command.Parameters.AddWithValue("@Frequency", letter.Value);

                        command.ExecuteNonQuery();
                    }
                }
            }
        }
        private static void InsertIntoWordDifficulty(int wordID, WordDifficulty difficulty)
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                string sql = @"INSERT INTO WordDifficulty (WordID, LengthScore, AlternatingScore, SameCharScore, RareCharScore, SameFingerScore, DistanceScore, TotalScore) 
                   VALUES (@WordID, @LengthScore, @AlternatingScore, @SameCharScore, @RareCharScore, @SameFingerScore, @DistanceScore, @TotalScore)";

                using (var command = new SqlCommand(sql, connection))
                {

                    command.Parameters.AddWithValue("@WordID", wordID);
                    command.Parameters.AddWithValue("@LengthScore", difficulty.LengthScore);
                    command.Parameters.AddWithValue("@AlternatingScore", (int)difficulty.AlternatingScore);
                    command.Parameters.AddWithValue("@SameCharScore", difficulty.SameCharScore);
                    command.Parameters.AddWithValue("@RareCharScore", difficulty.RareCharScore);
                    command.Parameters.AddWithValue("@SameFingerScore", difficulty.SameFingerScore);
                    command.Parameters.AddWithValue("@DistanceScore", difficulty.DistanceScore);
                    command.Parameters.AddWithValue("@TotalScore", difficulty.TotalScore);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static void InsertIntoWordBigrams(int wordID, Word word, Dictionary<string, int> bigramIDs)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"INSERT INTO WordBigrams (WordID, BigramID) VALUES (@WordID, @BigramID)";
                HashSet<string> insertedBigrams = new HashSet<string>();   // a list that doesn't store unique values

                for (int i = 0; i < word.Length - 1; i++)
                {
                    string bigram = word.Text.Substring(i, 2);


                    if (insertedBigrams.Contains(bigram))
                    {
                        continue;
                    }

                    insertedBigrams.Add(bigram);
                    int bigramID = bigramIDs[bigram];


                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@WordID", wordID);
                        command.Parameters.AddWithValue("@BigramID", bigramID);

                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        public static int InsertIntoPossibleBigrams(string bigram, int bigramFrequency)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"INSERT INTO PossibleBigrams (Bigram, BigramFrequency) OUTPUT INSERTED.BigramID VALUES (@Bigram, @BigramFrequency)";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Bigram", bigram);
                    command.Parameters.AddWithValue("@BigramFrequency", bigramFrequency);

                    return (int)command.ExecuteScalar();
                }
            }
        }
        #endregion

        #region UserAccountManagement
        // method which creates a new record/user account in the Users database, however if it already exists then it returns an error
        public static int InsertNewUserAccount(string username, string passwordHash)
        {
            int testID = 0;
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT Username FROM Users WHERE Username = @Username";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedUsername = (string)reader["Username"];
                            if (username == storedUsername)
                            {
                                return -1;
                            }
                        }
                    }
                }

                sql = @"INSERT INTO Users(Username, PasswordHash, BaselineCompleted) OUTPUT INSERTED.UserID VALUES (@Username, @PasswordHash, @BaselineCompleted)";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    command.Parameters.AddWithValue("@BaselineCompleted", false);

                    testID = (int)command.ExecuteScalar();
                }
                return testID;
            }
        }

        // method which retrieves all user details when the user attempts to login
        public static Models.User? GetUserDetailsForLogin(string username)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT * FROM Users WHERE Username = @Username";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Models.User
                            {
                                UserID = (int)reader["UserID"],
                                PasswordHash = (string)reader["PasswordHash"],
                                BaselineCompleted = (bool)reader["BaselineCompleted"],
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // method which retrieves the user's username from the database
        public static void GetAccountUsername(int userID, out string username)
        {
            using (var connection = GetConnection())
            {
                username = "";
                connection.Open();
                string sql = @"SELECT Username FROM Users WHERE UserID = @UserID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            username = (string)reader["Username"];
                        }
                    }
                }
            }
        }

        // method which updates the user's username in the database
        public static void ChangeUsername(int userID, string newUsername)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"UPDATE Users 
                               SET Username = @Username
                               WHERE UserID = @UserID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", newUsername);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.ExecuteNonQuery();
                }
            }
        }

        // method which updates the user's password in the database
        public static void ChangePassword(int userID, string newPassword)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"UPDATE Users 
                               SET PasswordHash = @PasswordHash
                               WHERE UserID = @UserID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@PasswordHash", newPassword);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.ExecuteNonQuery();
                }
            }
        }

        // method which confirms that the user's inputted username exists in the database, and thus that it can be changed
        public static bool VerifyUsername(int userID, string currentUsername)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT COUNT(*)
                               FROM Users
                               WHERE UserID = @UserID
                               AND Username = @Username";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", currentUsername);
                    command.Parameters.AddWithValue("@UserID", userID);
                    return (int)command.ExecuteScalar() > 0;
                }
            }
        }

        // method which retrieves the user's current PasswordHash from the database, if it exists, and validates it using the PasswordHasher VerifyPassword function
        public static bool VerifyPassword(int userID, string currentPassword)
        {
            string storedHash = null;

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT PasswordHash 
                               FROM Users
                               WHERE UserID = @UserID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Password", currentPassword);
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            storedHash = (string)reader["PasswordHash"];
                        }
                    }
                }

                if (storedHash == null)
                {
                    return false;
                }

                return PasswordHasher.VerifyPassword(currentPassword, storedHash);
            }
        }

        // method which deletes all database entries relating to the user's account through a transaction
        public static bool DeleteUserAccount(int userID)
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Delete TestProblemLetters Data
                        string sql = @"DELETE FROM TestProblemLetters
                                       WHERE TestID IN (SELECT TestID FROM Tests WHERE UserID = @UserID)";

                        using (var command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", userID);
                            command.ExecuteNonQuery();
                        }

                        // Delete TestProblemBigrams Data
                        sql = @"DELETE FROM TestProblemBigrams
                                       WHERE TestID IN (SELECT TestID FROM Tests WHERE UserID = @UserID)";

                        using (var command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", userID);
                            command.ExecuteNonQuery();
                        }

                        // Delete Tests Data
                        sql = @"DELETE FROM Tests 
                                       WHERE UserID = @UserID";

                        using (var command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", userID);
                            command.ExecuteNonQuery();
                        }

                        // Delete Users Data
                        sql = @"DELETE FROM Users
                                       WHERE UserID = @UserID";

                        using (var command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", userID);
                            int affectedRows = command.ExecuteNonQuery();  

                            if (affectedRows == 0)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback(); 
                        return false;
                    }
                }
            }
        }
        #endregion

        #region TestCompletion
        // method which saves the user's latest test results into all the relevant database tables through the use of a transaction
        public static int SaveTestResults(int userID, string testNote, string difficulty, double netWPM, double rawWPM, double accuracy, int totalWords, int totalMistakes, double testDuration, Dictionary<char, (double errorRate, bool hesitated)> problemLetters, Dictionary<string, (double errorRate, bool hesitated)> problemBigrams)
        {
            int testID = 0;

            using (var connection = GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // creates a new test record in the Tests database and returns the TestID from that record
                        // this allows the ID to be used as the foreign key for the ProblemLetters and ProblemBigrams records of the same test
                        string sql = @"INSERT INTO Tests(UserID, TestNote, TestDate, NetWPM, RawWPM, Accuracy, TotalWords, Difficulty, TotalMistakes, TestDuration) 
                                       OUTPUT INSERTED.TestID 
                                       VALUES (@UserID, @TestNote, @TestDate, @NetWPM, @RawWPM, @Accuracy, @TotalWords, @Difficulty, @TotalMistakes, @TestDuration)";

                        using (var command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", userID);
                            command.Parameters.AddWithValue("@TestNote", testNote);
                            command.Parameters.AddWithValue("@TestDate", DateTime.Now);
                            command.Parameters.AddWithValue("@NetWPM", netWPM);
                            command.Parameters.AddWithValue("@RawWPM", rawWPM);
                            command.Parameters.AddWithValue("@Accuracy", accuracy);
                            command.Parameters.AddWithValue("@TotalWords", totalWords);
                            command.Parameters.AddWithValue("@Difficulty", difficulty);
                            command.Parameters.AddWithValue("@TotalMistakes", totalMistakes);
                            command.Parameters.AddWithValue("@TestDuration", testDuration);

                            testID = (int)command.ExecuteScalar();
                        }

                        // creates a new record in the TestProblemLetters database which stores all the user's 'problem' letters for each test, so that it can be retrieved at a later date.
                        sql = @"INSERT INTO TestProblemLetters(TestID, Letter, ErrorRate, Hesitation) VALUES (@TestID, @Letter, @ErrorRate, @Hesitation)";
                        foreach (var item in problemLetters)
                        {
                            using (var command = new SqlCommand(sql, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@TestID", testID);
                                command.Parameters.AddWithValue("@Letter", item.Key);
                                command.Parameters.AddWithValue("@ErrorRate", item.Value.errorRate);
                                command.Parameters.AddWithValue("@Hesitation", item.Value.hesitated);

                                command.ExecuteNonQuery();
                            }
                        }

                        // creates a new record in the TestProblemBigrams database which stores all the user's 'problem' bigrams for each test, so that it can be retrieved at a later date.
                        sql = @"INSERT INTO TestProblemBigrams(TestID, Bigram, ErrorRate, Hesitation) VALUES (@TestID, @Bigram, @ErrorRate, @Hesitation)";
                        foreach (var item in problemBigrams)
                        {
                            using (var command = new SqlCommand(sql, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@TestID", testID);
                                command.Parameters.AddWithValue("@Bigram", item.Key);
                                command.Parameters.AddWithValue("@ErrorRate", item.Value.errorRate);
                                command.Parameters.AddWithValue("@Hesitation", item.Value.hesitated);

                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        return testID;
                    }

                    catch (Exception)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Data saving failed. Please try again, or contact the program developer!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        throw;
                    }
                }
            }
        }

        // method which sets the user's database account to having fully completed the Baseline Test, so that during each user login the system no longer requests the user to complete the baseline test
        public static void CompletedBaselineTest(int userID)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"UPDATE Users SET BaselineCompleted = @BaselineCompleted WHERE UserID = @UserID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BaselineCompleted", true);
                    command.Parameters.AddWithValue("@UserID", userID);

                    command.ExecuteNonQuery();
                }
            }
        }
        #endregion

        #region PracticeTestGeneration
        // retrieves the user's ProblemLetters and ProblemBigrams from the latest three tests
        // it does this by retrieving the testIDs of these three tests, then calling the GetProblemLetters and GetProblemBigramsMethods to retrieve the data from the database.
        public static (Dictionary<char, (double, bool)> currentProblemLetters, Dictionary<string, (double, bool)> currentProblemBigrams, Dictionary<char, (double, bool)> previousProblemLetters, Dictionary<string, (double, bool)> previousProblemBigrams, Dictionary<char, (double, bool)> oldestProblemLetters, Dictionary<string, (double, bool)> oldestProblemBigrams) GetLatestUserLetterBigramProblems(int userID)
        {
            Dictionary<char, (double errorRate, bool hesitation)> currentProblemLetters = new Dictionary<char, (double, bool)>();
            Dictionary<string, (double errorRate, bool hesitation)> currentProblemBigrams = new Dictionary<string, (double, bool)>();

            Dictionary<char, (double errorRate, bool hesitation)> previousProblemLetters = new Dictionary<char, (double, bool)>();
            Dictionary<string, (double errorRate, bool hesitation)> previousProblemBigrams = new Dictionary<string, (double, bool)>();

            Dictionary<char, (double errorRate, bool hesitation)> oldestProblemLetters = new Dictionary<char, (double, bool)>();
            Dictionary<string, (double errorRate, bool hesitation)> oldestProblemBigrams = new Dictionary<string, (double, bool)>();

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT TOP 3 TestID FROM Tests WHERE UserID = @UserID ORDER BY TestDate DESC, TestID DESC";

                List<int> testIDs = new List<int>();

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            testIDs.Add((int)reader["TestID"]);
                        }
                    }
                }
                currentProblemLetters = GetProblemLetters(testIDs[0]);
                currentProblemBigrams = GetProblemBigrams(testIDs[0]);

                if (testIDs.Count > 2)
                {
                    oldestProblemLetters = GetProblemLetters(testIDs[2]);
                    oldestProblemBigrams = GetProblemBigrams(testIDs[2]);
                }

                else if (testIDs.Count > 1)
                {
                    previousProblemLetters = GetProblemLetters(testIDs[1]);
                    previousProblemBigrams = GetProblemBigrams(testIDs[1]);
                }
            }
            return (currentProblemLetters, currentProblemBigrams, previousProblemLetters, previousProblemBigrams, oldestProblemLetters, oldestProblemBigrams);
        }

        // method which retrieves all problem letters from a specific test on the user's account
        private static Dictionary<char, (double, bool)> GetProblemLetters(int testID)
        {
            Dictionary<char, (double errorRate, bool hesitation)> problemLetters = new Dictionary<char, (double, bool)>();
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT Letter, ErrorRate, Hesitation FROM TestProblemLetters WHERE TestID = @TestID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@TestID", testID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            char letter = Convert.ToChar(reader["Letter"].ToString());
                            double errorRate = (double)reader["ErrorRate"];
                            bool hesitation = (bool)reader["Hesitation"];

                            problemLetters.Add((char)letter, (errorRate, hesitation));
                        }
                    }
                }
            }
            return problemLetters;
        }

        // method which retrieves all problem bigrams from a specific test on the user's account
        private static Dictionary<string, (double, bool)> GetProblemBigrams(int testID)
        {
            Dictionary<string, (double errorRate, bool hesitation)> problemBigrams = new Dictionary<string, (double, bool)>();

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT Bigram, ErrorRate, Hesitation FROM TestProblemBigrams WHERE TestID = @TestID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@TestID", testID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string bigram = (string)reader["Bigram"];
                            double errorRate = (double)reader["ErrorRate"];
                            bool hesitation = (bool)reader["Hesitation"];

                            problemBigrams.Add(bigram, (errorRate, hesitation));
                        }
                    }
                }
            }
            return problemBigrams;
        }

        // method which retrieves all possible words which contain a specific bigram, so that they may be used during test generation
        public static List<string> GetWordsFromChosenBigrams(string bigram)
        {
            List<string> possibleWords = new List<string>();

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT Words.WordID, Words.Word FROM Words, WordBigrams, PossibleBigrams 
                               WHERE Words.WordID = WordBigrams.WordID AND 
                               WordBigrams.BigramID = PossibleBigrams.BigramID AND
                               PossibleBigrams.Bigram = @Bigram";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Bigram", bigram);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string word = (string)reader["Word"];
                            possibleWords.Add(word);
                        }
                    }
                }
            }
            return possibleWords;
        }

        // method which retrieves all possible words which contain a specific letter at least three times, so that they may be used during test generation
        public static List<string> GetWordsFromChosenLetters(char letter)
        {
            List<string> possibleWords = new List<string>();

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT Words.Word FROM Words, WordLetters
                               WHERE Words.WordID = WordLetters.WordID AND
                               WordLetters.Letter = @ChosenLetter AND
                               WordLetters.Frequency >= 3";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ChosenLetter", letter);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string word = (string)reader["Word"];
                            possibleWords.Add(word);
                        }
                    }
                }
            }
            return possibleWords;
        }

        // method which selects a specified number of words of a specified difficulty from the database, where the possible words are first randomised and then selected
        public static List<string> GetRemainingRandomWords(int numberofWords, int scoreMinimum, int scoreMaximum)
        {
            List<string> remainingWords = new List<string>();

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT TOP (@Amount) Words.WordID, Words.Word FROM Words 
                               WHERE Words.DifficultyScore BETWEEN @ScoreMinimum AND @ScoreMaximum 
                               ORDER BY NEWID();";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Amount", numberofWords);
                    command.Parameters.AddWithValue("@ScoreMinimum", scoreMinimum);
                    command.Parameters.AddWithValue("@ScoreMaximum", scoreMaximum);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string word = (string)reader["Word"];
                            remainingWords.Add(word);
                        }
                    }
                }
            }
            return remainingWords;
        }
        #endregion

        #region PreviousTestsManagement
        // method which retrieves all previous tests on a user account for the PreviousTestsPage
        public static DataTable GetUserPreviousTests(int userID)
        {
            DataTable table = new DataTable();

            using (var connection = GetConnection())
            {
                connection.Open();

                string sql = @"SELECT TestNote, Difficulty, NetWPM, RawWPM, Accuracy, TotalMistakes, TotalWords, TestDuration, TestDate FROM Tests
                               WHERE UserID = @UserID
                               ORDER BY TestDate DESC";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        // method which deletes the latest test on the user's account if it is not a Baseline Test
        public static void DeleteLatestTest(int userID)
        {
            int testID = 0;
            using (var connection = GetConnection())
            {
                connection.Open();

                string sql = @"SELECT TestID from Tests
                        WHERE TestID = (SELECT TOP 1 TestID FROM Tests 
                        WHERE UserID = @UserID 
                        AND TestNote != 'Baseline Test'
                        ORDER BY TestDate DESC,
                        TestID DESC)";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            testID = (int)reader["TestID"];
                        }
                    }
                }

                if (testID != 0)
                {
                    sql = @"DELETE FROM TestProblemLetters 
                        WHERE TestID = @TestID;
                        
                        DELETE FROM TestProblemBigrams
                        WHERE TestID = @TestID;
                        
                        DELETE FROM Tests
                        WHERE TestID = @TestID";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@TestID", testID);
                        command.ExecuteNonQuery();
                    }
                }

                else
                {
                    MessageBox.Show("Baseline Tests cannot be deleted. ", "Warning!", MessageBoxButtons.OK);
                }
            }
        }
        #endregion

        #region StatisticsManagement
        // method which retrieves user statistics for the StatisticsPage
        public static void GetUserStatistics(int userID, out double averageWPM, out double bestWPM, out double averageAccuracy, out int numberOfTests)
        {
            averageWPM = 0.0;
            bestWPM = 0.0;
            averageAccuracy = 0.0;
            numberOfTests = 0;

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT AVG(NetWPM), MAX(NetWPM), AVG(Accuracy), COUNT(*)
                               FROM Tests
                               WHERE UserID = @UserID";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            averageWPM = Math.Round(reader.GetDouble(0), 1);
                            bestWPM = Math.Round(reader.GetDouble(1), 1);
                            averageAccuracy = Math.Round(reader.GetDouble(2), 1);
                            numberOfTests = reader.GetInt32(3);
                        }
                    }
                }
            }
        }

        // method which retrieves user statistics for the DashboardPage
        public static void GetLatestTestStatistics(int userID, out DateTime testDate, out string difficulty, out double netWPM, out double accuracy, out int totalWordsTyped, out double bestAccuracy)
        {
            testDate = DateTime.MinValue;
            difficulty = "";
            netWPM = 0.0; 
            accuracy = 0.0;
            totalWordsTyped = 0;
            bestAccuracy = 0.0; 

            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT TOP 1 TestDate, Difficulty, NetWPM, Accuracy, 
                               (SELECT SUM(TotalWords) 
                                FROM Tests
                                WHERE UserID = @UserID), 
                               (SELECT MAX(Accuracy) 
                                FROM Tests
                                WHERE UserID = @UserID),
                               (SELECT MAX(NETWPM) 
                                FROM Tests
                                WHERE UserID = @UserID)
                               FROM Tests
                               WHERE UserID = @UserID
                               ORDER BY TestDate DESC, TestID DESC";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            testDate = (DateTime)reader["TestDate"];
                            difficulty = (string)reader["Difficulty"];
                            netWPM = Math.Round((double)reader["NetWPM"], 1);
                            accuracy = Math.Round((double)reader["Accuracy"], 1);
                            totalWordsTyped = reader.GetInt32(4);
                            bestAccuracy = Math.Round(reader.GetDouble(5), 1);
                        }
                    }
                }

            }
        }
        #endregion
    }
}