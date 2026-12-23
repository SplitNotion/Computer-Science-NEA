using TypingImprovementProgram.Database;

namespace TypingImprovementProgram.Algorithms.TestGeneration
{
    // This class is used to generate the Practice Tests that the user requests, whilst abiding by the user's selected test settings.
    // In essence, this class requests all the possible words from the database which include the two previous tests' Problem Letters and Bigrams and mixes them with a randomised selection of words from the database.
    // Similar to the BaselineTestGenerator, it splits these words into indivdual lines of words which are then used for each individual practice test.
    internal class PracticeTestGenerator
    {
        private Dictionary<char, (double errorRate, bool hesitation)> problemLetters = new Dictionary<char, (double, bool)>();
        private Dictionary<string, (double errorRate, bool hesitation)> problemBigrams = new Dictionary<string, (double, bool)>();
        private readonly Random random = new Random();

        private const double ErrorRateLetterMax = 0.04;
        private const double ErrorRateBigramMax = 0.4;
        private const double ChosenProblemBigramWordsMax = 0.6;
        private const double ChosenProblemLetterWordsMax = 0.2;
        private const int RandomisedWordCountMin = 20;
        private const int RandomisedWordCountMax = 66;
        private const int TimedWordCount = 99;
        private const int WordsPerLine = 15;
        private const int MinimumBigramsValue = 3;

        private readonly int testTiming;
        private int testWords;
        private int minimumDifficulty;
        private int maximumDifficulty;

        List<string> possibleWordsFromLetters = new List<string>();
        List<string> possibleWordsFromBigrams = new List<string>();
        private List<string> usingWords = new List<string>();

        public PracticeTestGenerator(string difficulty, int testTiming, int testWords)
        { 
            this.testTiming = testTiming;
            this.testWords = testWords;

            OrganiseDifficutly(difficulty);
        }

        // method which retrieves the difficulty from the user options, and chooses the word difficulty score ranges for each specified user difficulty.
        private void OrganiseDifficutly(string difficulty)
        {
            switch (difficulty)
            {
                case "Easy":
                    minimumDifficulty = 20;
                    maximumDifficulty = 57;
                    return;
                case "Medium":
                    minimumDifficulty = 58;
                    maximumDifficulty = 72;
                    return;
                case "Hard":
                    minimumDifficulty = 73; 
                    maximumDifficulty = 110;
                    return;
                default:
                    minimumDifficulty = 0;
                    maximumDifficulty = 95;
                    return;
            }
        }

        public void GetLatestUserData(int userID)
        {
            var fetchedTestData = DatabaseManager.GetLatestUserLetterBigramProblems(userID);

            problemLetters = PreviousTestDataOrganiser.CombineLetterData(fetchedTestData.previousProblemLetters, fetchedTestData.currentProblemLetters, fetchedTestData.oldestProblemLetters);
            problemBigrams = PreviousTestDataOrganiser.CombineBigramData(fetchedTestData.previousProblemBigrams, fetchedTestData.currentProblemBigrams, fetchedTestData.oldestProblemBigrams);

            ChooseBigramsWords(problemBigrams);
            ChooseLettersWords(problemLetters);
            MergeWordsForTest();
        }

        private void ChooseLettersWords(Dictionary<char, (double errorRate, bool hesitation)> problemLetters)
        {
            List<char> chosenLetters = new List<char>();

            // if letter error rate is greater than 0.04, or is a hesitated letter, then accept letter
            foreach (var letter in problemLetters)
            {
                if (letter.Value.errorRate > ErrorRateLetterMax || letter.Value.hesitation)  
                {
                    chosenLetters.Add(letter.Key);
                }
            }

            // selects all words from database that contain the chosen letters
            foreach (char letter in chosenLetters)
            {
                possibleWordsFromLetters.AddRange(DatabaseManager.GetWordsFromChosenLetters(letter));
            }

            // removes repeats from list and orders them randomly
            possibleWordsFromLetters = possibleWordsFromLetters.Distinct().ToList();
            possibleWordsFromLetters = possibleWordsFromLetters.OrderBy(x => random.Next()).ToList();
        }

        private void ChooseBigramsWords(Dictionary<string, (double errorRate, bool hesitation)> problemBigrams)
        {
            List<string> chosenBigrams = new List<string>();

            // if bigram error rate is greater than 0.4, or is a hesitated bigram, then accept bigram
            // alternatively if total number of available bigrams is 3 or less, then use all
            foreach (var bigram in problemBigrams)
            {
                if (bigram.Value.errorRate > ErrorRateBigramMax || bigram.Value.hesitation)
                {
                    chosenBigrams.Add(bigram.Key);
                }
                else if (problemBigrams.Count <= MinimumBigramsValue)
                {
                    chosenBigrams.Add(bigram.Key);
                }
            }

            // selects all words from database that contain the chosen bigrams
            foreach (string bigram in chosenBigrams)
            {
                possibleWordsFromBigrams.AddRange(DatabaseManager.GetWordsFromChosenBigrams(bigram));
            }

            // removes repeats from list and orders them randomly
            possibleWordsFromBigrams = possibleWordsFromBigrams.Distinct().ToList();
            possibleWordsFromBigrams = possibleWordsFromBigrams.OrderBy(x => random.Next()).ToList();
        } 

        private void MergeWordsForTest()
        {
            // chooses maximum number of words based on test type
            if (testWords == -1)
            {
                testWords = random.Next(RandomisedWordCountMin, RandomisedWordCountMax);  // min words = 20, max words = 65 on randomised number of words setting
            }
            else if (testTiming != -1)
            {
                testWords = TimedWordCount;  // sets number of words to max on a timed test
            }

            int maximumBigramWords = (int)Math.Floor(testWords * ChosenProblemBigramWordsMax);
            int maximumLetterWords = (int)Math.Floor(testWords * ChosenProblemLetterWordsMax);

            // if number of problem-based words (from bigrams) being used is over limit of 60%, stop
            for (int i = 0; i < possibleWordsFromBigrams.Count; i++)
            {
                if (usingWords.Count >= maximumBigramWords)  
                {
                    break;
                }

                if (!usingWords.Contains(possibleWordsFromBigrams[i]))
                {
                    usingWords.Add(possibleWordsFromBigrams[i]);
                }
            }

            // if number of problem-based words (from letters) being used is over limit of 20%, stop
            int addedLetterWords = 0; 
            for (int i = 0; i < possibleWordsFromLetters.Count; i++)
            {
                if (addedLetterWords >= maximumLetterWords)  
                {
                    break;
                }

                if (!usingWords.Contains(possibleWordsFromLetters[i]))
                {
                    usingWords.Add(possibleWordsFromLetters[i]);
                    addedLetterWords++;
                }
            }

            // adds remaining words to achieve specified total number of words, removes repeats from list and orders them randomly
            List<string> remainingWords = DatabaseManager.GetRemainingRandomWords((testWords - usingWords.Count), minimumDifficulty, maximumDifficulty);
            usingWords.AddRange(remainingWords);
            usingWords = usingWords.Distinct().OrderBy(x => random.Next()).ToList();
        }

        // generates the practice test by sorting the words into individual lines, then returning it as a list of strings
        public List<string> GeneratePracticeText()
        {
            List<string> linesTest = new List<string>();

            int numberOfLines = (int)Math.Ceiling((double)usingWords.Count / WordsPerLine);

            for (int line = 0; line < numberOfLines; line++)
            {
                List<string> tempWordList = new List<string>();

                for (int i = 0; i < WordsPerLine; i++)
                {
                    int wordIndex = (line * WordsPerLine) + i;

                    if (wordIndex < usingWords.Count)
                    {
                        tempWordList.Add(usingWords[wordIndex]);
                    }
                }

                string tempSentence = string.Join(" ", tempWordList);

                tempSentence += " ";

                linesTest.Add(tempSentence);
            }
            return linesTest;
        }
    }
}
