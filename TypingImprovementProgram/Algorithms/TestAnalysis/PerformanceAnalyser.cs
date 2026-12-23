using System.Collections.ObjectModel;
using TypingImprovementProgram.Forms.TestPages;
using TypingImprovementProgram.Interfaces;

namespace TypingImprovementProgram.Algorithms.TestAnalysis
{
    // This class is the final 'stepping stone' for assigning the user with personalised problem letters and bigrams.
    // After the data passes through this class, then we are left with two dictionaries containing all the problem letters and bigrams, to be sent to the user's database table.
    internal class PerformanceAnalyser
    {
        private const double LetterHesitationErrorRateMinimum = 0.15;
        private const double LetterErrorRateMinimum = 0.25;
        private const double BigramHesitationErrorRateMinimum = 0.02;
        private const double BigramErrorRateMinimum = 0.04;
        private const int LetterMinimumOpportunities = 5;
        private const int BigramMinimumOpportunities = 3;


        private readonly int incorrectCounter;
        private readonly int totalCharacterAttempts;
        private readonly int typedWords;
        private readonly int userID;
        private readonly string testNote;
        private readonly double totalTestSeconds;
        private readonly int totalCorrectWordCharacters;
        private readonly int totalTypedCharacters;
        private readonly string difficulty;

        private readonly Dictionary<char, int> letterOpportunities = new Dictionary<char, int>();
        private readonly Dictionary<string, int> bigramOpportunities = new Dictionary<string, int>();
        private readonly List<char> hesitatedLetters = new List<char>();
        private readonly List<string> hesitatedBigrams = new List<string>();
        private readonly Dictionary<char, int> incorrectLetters = new Dictionary<char, int>();
        private readonly Dictionary<string, int> incorrectBigrams = new Dictionary<string, int>();
 

        public Dictionary<char, (double, bool)> ProblemLetters { get; private set; } = new Dictionary<char, (double, bool)>();
        public Dictionary<string, (double, bool)> ProblemBigrams { get; private set; } = new Dictionary<string, (double, bool)>();

        public double TestAccuracy;
        public double NetWPM;
        public double RawWPM;
       
        public PerformanceAnalyser(ITypingTest typingTest, HesitationAnalyser hesitationAnalyser, TypingTestManager typingTestManager)
        {
            incorrectCounter = typingTest.IncorrectCounter;
            totalCharacterAttempts = typingTest.TotalCharacterAttempts;
            typedWords = typingTest.TypedWords;
            userID = typingTest.UserID;
            testNote = typingTest.TestNote;
            totalCorrectWordCharacters = typingTest.TotalCorrectWordCharacters;
            totalTypedCharacters = typingTest.TotalTypedCharacters;

            totalTestSeconds = typingTest.TotalTestSeconds;
            difficulty = typingTest.Difficulty;

            hesitatedLetters = hesitationAnalyser.HesitatedLetters;
            hesitatedBigrams = hesitationAnalyser.HesitatedBigrams;

            letterOpportunities = typingTestManager.LetterOpportunities;
            bigramOpportunities = typingTestManager.BigramOpportunities;
            incorrectLetters = typingTestManager.IncorrectLetters;
            incorrectBigrams = typingTestManager.IncorrectBigrams;

            AnalyseTest();
        }


        public void AnalyseTest()
        {
            TestAccuracy = ((totalCharacterAttempts - (double)incorrectCounter) / totalCharacterAttempts) * 100;
            TestAccuracy = Math.Round(TestAccuracy, 2);
            
            NetWPM = (totalCorrectWordCharacters / 5.0) * (60.0 / totalTestSeconds);
            NetWPM = Math.Round(NetWPM, 1);

            RawWPM = (totalTypedCharacters / 5.0) * (60.0 / totalTestSeconds);
            RawWPM = Math.Round(RawWPM, 1);

            #region LetterAnalysis
            // Adds total weighting for letters in test
            Dictionary<char, int> letterWeighting = new Dictionary<char, int>(incorrectLetters);  

            foreach (var item in letterOpportunities)
            {
                char letter = item.Key;
                int opportunities = item.Value;

                if (opportunities < LetterMinimumOpportunities || letter == ' ')
                {
                    continue;
                }

                int errors = incorrectLetters.ContainsKey(letter) ? incorrectLetters[letter] : 0;
                double errorRate = ((double)errors / opportunities);
                bool hesitated = hesitatedLetters.Contains(letter);

                // adds letter to problem letters depending on specific error rate/hesitation values
                if (opportunities >= LetterMinimumOpportunities && (errorRate >= LetterHesitationErrorRateMinimum && hesitated))
                {
                    ProblemLetters.Add(letter, (errorRate, true));
                }

                else if (opportunities >= LetterMinimumOpportunities && errorRate >= LetterErrorRateMinimum)
                {
                    ProblemLetters.Add(letter, (errorRate, false));
                }
            }
            #endregion

            #region BigramAnalysis
            // Adds total weighting for bigrams in test
            Dictionary<string, int> bigramWeighting = new Dictionary<string, int>(incorrectBigrams);
            foreach (var item in bigramOpportunities)
            {
                string bigram = item.Key;
                int opportunities = item.Value;

                // if bigram appears too infrequently or is at the start/end of a word, then discount it in analysis
                if (opportunities < BigramMinimumOpportunities || bigram.Contains(' '))
                {
                    continue;
                }

                int errors = incorrectBigrams.ContainsKey(bigram) ? incorrectBigrams[bigram] : 0;
                double errorRate = ((double)errors / opportunities);
                bool hesitated = hesitatedBigrams.Contains(bigram);

                // adds letter to problem letters depending on specific error rate/hesitation values
                if (opportunities >= BigramMinimumOpportunities && (errorRate >= BigramHesitationErrorRateMinimum && hesitated))
                {
                    ProblemBigrams.Add(bigram, (errorRate, true));
                }

                else if (opportunities >= BigramMinimumOpportunities && errorRate >= BigramErrorRateMinimum)
                {
                    ProblemBigrams.Add(bigram, (errorRate, false));
                }
            }
            #endregion

            // initialises all test data to be saved after data is analysed and finalised
            TestSaver testSaver = new TestSaver(this);
            testSaver.SaveTest(userID, testNote, difficulty, (double)NetWPM, (double)RawWPM, (double)Math.Round(TestAccuracy, 1), (int)typedWords, (int)incorrectCounter, (double)Math.Round(totalTestSeconds, 1));
            
        }
    }
}
