using System.Collections.ObjectModel;
using TypingImprovementProgram.Database;

namespace TypingImprovementProgram.Algorithms.TestAnalysis
{
    // This class is simply used to save individual tests to the database without repeating code between the Baseline Tests and the Practice Tests.
    internal class TestSaver
    {
        private readonly Dictionary<char, (double, bool)> problemLetters = new Dictionary<char, (double, bool)>();
        private readonly Dictionary<string, (double, bool)> problemBigrams = new Dictionary<string, (double, bool)>();

        public TestSaver(PerformanceAnalyser performanceAnalyser)
        {
            problemLetters.Clear();
            problemBigrams.Clear();

            problemLetters = performanceAnalyser.ProblemLetters;
            problemBigrams = performanceAnalyser.ProblemBigrams;
        }

        public int SaveTest(int userID, string testNote, string difficulty, double netWPM, double rawWPM, double testAccuracy, int totalWords, int totalMistakes, double testDuration)
        {
            return DatabaseManager.SaveTestResults(userID, testNote, difficulty, netWPM, rawWPM, testAccuracy, totalWords, totalMistakes, testDuration, problemLetters, problemBigrams);
        }

    }
}
