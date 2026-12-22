namespace TypingImprovementProgram.Algorithms.TestGeneration
{
    // This class organises the Problem Bigrams and Letters from the previous three tests so that they are in one singular dictionary.
    // Each test also has individual weightings for how likely their Problem Bigrams and Letters should have words containing them generated in the next Practice Test.
    internal class PreviousTestDataOrganiser
    {
        public static Dictionary<char, (double errorRate, bool hesitation)> CombineLetterData(Dictionary<char, (double errorRate, bool hesitation)> previousTestLetters, Dictionary<char, (double errorRate, bool hesitation)> currentTestLetters)
        {
            Dictionary<char, (double, bool)> combinedLetterData = new Dictionary<char, (double, bool)>();

            if (previousTestLetters.Count == 0)
            {
                return currentTestLetters;
            }

            foreach (var letter in previousTestLetters)
            {
                double combinedRate = letter.Value.errorRate * 0.4;
                bool hesitation = letter.Value.hesitation;

                if (currentTestLetters.ContainsKey(letter.Key))
                {
                    combinedRate += currentTestLetters[letter.Key].errorRate * 0.6;

                    if (currentTestLetters[letter.Key].hesitation)
                    {
                        hesitation = true;
                    }
                }
                combinedLetterData.Add(letter.Key, (combinedRate, hesitation));
            }

            foreach (var letter in currentTestLetters)
            {
                if (!previousTestLetters.ContainsKey(letter.Key))
                {
                    combinedLetterData.Add(letter.Key, (letter.Value.errorRate, letter.Value.hesitation));
                }
            }
            return combinedLetterData;
        }

        public static Dictionary<string, (double errorRate, bool hesitation)> CombineBigramData(Dictionary<string, (double errorRate, bool hesitation)> previousTestBigrams, Dictionary<string, (double errorRate, bool hesitation)> currentTestBigrams)
        {
            Dictionary<string, (double, bool)> combinedBigramData = new Dictionary<string, (double, bool)>();

            if (previousTestBigrams.Count == 0)
            {
                return currentTestBigrams;
            }

            foreach (var bigram in previousTestBigrams)
            {
                double combinedRate = bigram.Value.errorRate * 0.4;
                bool hesitation = bigram.Value.hesitation;

                if (currentTestBigrams.ContainsKey(bigram.Key))
                {
                    combinedRate += currentTestBigrams[bigram.Key].errorRate * 0.6;

                    if (currentTestBigrams[bigram.Key].hesitation)
                    {
                        hesitation = true;
                    }
                }
                combinedBigramData.Add(bigram.Key, (combinedRate, hesitation));
            }

            foreach (var letter in currentTestBigrams)
            {
                if (!previousTestBigrams.ContainsKey(letter.Key))
                {
                    combinedBigramData.Add(letter.Key, (letter.Value.errorRate, letter.Value.hesitation));
                }
            }
            return combinedBigramData;
        }



    }
}
