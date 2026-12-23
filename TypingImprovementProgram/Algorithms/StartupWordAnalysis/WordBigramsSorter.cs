using TypingImprovementProgram.Models;

namespace TypingImprovementProgram.Algorithms.WordAnalysis
{
    // This class counts the frequency of each individual bigram which can be made from all words in the Words database. 
    // It is used to help refine the retrieval of words from the database for test generation, specifically for ProblemLetters, where each word must have a minimum frequency of the chosen problem letter for it to be picked for test generation.
    internal class WordBigramsSorter
    {
        public Dictionary<string, int> PossibleBigramsDictionary { get; set; }

        public WordBigramsSorter()
        {
            PossibleBigramsDictionary = new Dictionary<string, int>();
        }

        public void AddWordBigrams(Word word)
        {
            for (int i = 0; i < word.Length - 1; i++)
            {
                string bigram = word.Text.Substring(i, 2);

                if (PossibleBigramsDictionary.ContainsKey(bigram))
                {
                    PossibleBigramsDictionary[bigram]++;
                }
                else
                {
                    PossibleBigramsDictionary.Add(bigram, 1);
                }
            }
        }
    }
}
