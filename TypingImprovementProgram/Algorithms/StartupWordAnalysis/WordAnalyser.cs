using TypingImprovementProgram.Models;
using TypingImprovementProgram.Database;

namespace TypingImprovementProgram.Algorithms.WordAnalysis
{
    // This class is an entirely backend algorithm in the system, however it serves a key purpose which is to analyse each word in the words.txt file, provide it with a score and add it to the database.
    // Each individual word score can then allow the test generation algorithm to choose words based on a select difficulty (i.e. a specific range in scores).
    internal class WordAnalyser
    {
        readonly DatabaseManager database = new DatabaseManager();

        public WordBigramsSorter Bigrams { get; set; }

        // takes each word in file, puts each word into an array, then sends each word to get analysed (AnalyseWord)
        public List<Word> AnalyseFile(string filePath)  
        {
            // error catching if file doesn't exist
            if (!File.Exists(filePath))
            {
                MessageBox.Show("The words.txt file cannot be found. Please make sure it is in the correct place!", "WARNING!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Word>();
            }

            // alternative error catching if file exists, but other errors occur
            string[] words;
            try
            {
                words = File.ReadAllLines(filePath);
            } 
            catch (IOException ex)
            {
                MessageBox.Show($"An error occurred when attempting to read the file: {ex.Message}", "WARNING!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Word>();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("The program doesn't have permission to read the file. Please fix this.", "WARNING!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Word>();
            }

            Bigrams = new WordBigramsSorter();

            List<Word> analysedWords = new List<Word>();

            // each word in file is sent to be analysed (see AnalyseWord method)
            foreach (string wordText in words)  
            {
                Word word = AnalyseWord(wordText);
                Bigrams.AddWordBigrams(word);
                analysedWords.Add(word);
            }

            // each bigram that is contained in the bigram dictionary is inserted into the PossibleBigrams database table
            foreach (var bigram in Bigrams.PossibleBigramsDictionary)    
            {
                int id = DatabaseManager.InsertIntoPossibleBigrams(bigram.Key, bigram.Value);

                database.BigramIDs.Add(bigram.Key, id);
            }

            // calcuates the average key distance scores for each individual word, gets a minimum/maximum for all the words, and then assigns a respective individual word distance score using the WordDifficulty class method
            List<double> distances = new List<double>();
            List<double> totalScores = new List<double>();
            foreach (Word word in analysedWords)
            {
                distances.Add(word.Difficulty.AverageDistance);
                totalScores.Add(word.Difficulty.TotalScore);
            }

            double minDistance = distances.Min();
            double maxDistance = distances.Max();

            foreach (Word word in analysedWords)
            {
                word.Difficulty.CalculateDistanceScore(minDistance, maxDistance);
                database.InsertIntoTables(word);
            }

            return analysedWords;
        }

        // for each word in file (one at a time given by the words array), it calculates the text, length and frequency of letters as part of the Word object
        private static Word AnalyseWord(string text) 
        {
            Word word = new Word
            {
                Text = text,
                Length = text.Length,   
                LetterFrequency = new Dictionary<char, int>()
            };

            // calculates frequency of each letter in the word
            foreach (char c in text) 
            {
                if (word.LetterFrequency.ContainsKey(c))
                {
                    word.LetterFrequency[c]++;
                }
                else
                {
                    word.LetterFrequency[c] = 1;
                }
            }

            // word difficulty for each individual word is calculated
            word.Difficulty = new WordDifficulty();
            word.Difficulty.WordDifficultyCalculator(word);  
            
            return word;
        }
    }
}
