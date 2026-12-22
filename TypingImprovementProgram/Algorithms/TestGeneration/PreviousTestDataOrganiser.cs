using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TypingImprovementProgram.Algorithms.TestGeneration
{
    // This class organises the Problem Bigrams and Letters from the previous three tests so that they are in one singular dictionary.
    // Each test also has individual weightings for how likely their Problem Bigrams and Letters should have words contain generated in the next Practice Test.

    // Latest Test = Most Recently Completed
    // Previous Test = Second Most Recently Completed
    // Oldest Test = Third Most Recently Completed
    internal class PreviousTestDataOrganiser
    {
        public static Dictionary<char, (double errorRate, bool hesitation)> CombineLetterData(
            Dictionary<char, (double errorRate, bool hesitation)> oldestTestLetters,
            Dictionary<char, (double errorRate, bool hesitation)> previousTestLetters,
            Dictionary<char, (double errorRate, bool hesitation)> latestTestLetters)
        {
            Dictionary<char, (double, bool)> combinedLetterData = new Dictionary<char, (double, bool)>();

            if (previousTestLetters.Count == 0 && oldestTestLetters.Count == 0)
            {
                return latestTestLetters;
            }

            foreach (var letter in oldestTestLetters)
            {
                double combinedRate = letter.Value.errorRate * 0.2;  // sets error weighting: (20% of oldest)
                bool hesitation = letter.Value.hesitation;

                // if the previous test ALSO contains the problem letter
                if (previousTestLetters.ContainsKey(letter.Key))
                {
                    combinedRate += previousTestLetters[letter.Key].errorRate * 0.3;  // sets error weighting: (20% of oldest) + (30% of previous)

                    // sets hesitation value to true if at least one contains hesitation
                    if (previousTestLetters[letter.Key].hesitation)
                    {
                        hesitation = true;
                    }
                }

                // if the latest test ALSO contains the problem letter
                if (latestTestLetters.ContainsKey(letter.Key))
                {
                    combinedRate += latestTestLetters[letter.Key].errorRate * 0.5;  // sets error weighting: (20% of oldest) + (30% of previous) + (50% of latest)

                    // sets hesitation value to true if at least one contains hesitation
                    if (latestTestLetters[letter.Key].hesitation)
                    {
                        hesitation = true;
                    }
                }
                combinedLetterData.Add(letter.Key, (combinedRate, hesitation));
            }


            foreach (var letter in previousTestLetters)
            {
                // if the oldest test DOESN'T contain the problem letter in the previous test
                if (!oldestTestLetters.ContainsKey(letter.Key))
                {
                    double combinedRate = letter.Value.errorRate * 0.3;  // sets error weighting: (30 % of previous)
                    bool hesitation = letter.Value.hesitation;

                    if (latestTestLetters.ContainsKey(letter.Key))
                    {
                        combinedRate += latestTestLetters[letter.Key].errorRate * 0.5;  // sets error weighting: (30 % of previous) + (50 % of latest)

                        // sets hesitation value to true if at least one contains hesitation
                        if (latestTestLetters[letter.Key].hesitation)
                        {
                            hesitation = true;
                        }
                    }
                    combinedLetterData.Add(letter.Key, (combinedRate, hesitation));
                }
            }

            foreach (var letter in latestTestLetters)
            {
                // if ONLY the latest test contains the problem letter
                if (!previousTestLetters.ContainsKey(letter.Key) && !oldestTestLetters.ContainsKey(letter.Key))
                {
                    combinedLetterData.Add(letter.Key, (letter.Value.errorRate * 0.5, letter.Value.hesitation));  // sets error weighting: (50 % of latest)
                }
            }
            return combinedLetterData;
        }


        public static Dictionary<string, (double errorRate, bool hesitation)> CombineBigramData(
            Dictionary<string, (double errorRate, bool hesitation)> oldestTestBigrams,
            Dictionary<string, (double errorRate, bool hesitation)> previousTestBigrams,
            Dictionary<string, (double errorRate, bool hesitation)> latestTestBigrams)
        {
            Dictionary<string, (double, bool)> combinedBigramData = new Dictionary<string, (double, bool)>();

            if (previousTestBigrams.Count == 0 && oldestTestBigrams.Count == 0)
            {
                return latestTestBigrams;
            }

            foreach (var bigram in oldestTestBigrams)
            {
                double combinedRate = bigram.Value.errorRate * 0.2;  // sets error weighting: (20% of oldest)
                bool hesitation = bigram.Value.hesitation;

                // if the previous test ALSO contains the problem bigram
                if (previousTestBigrams.ContainsKey(bigram.Key))
                {
                    combinedRate += previousTestBigrams[bigram.Key].errorRate * 0.3;  // sets error weighting: (20% of oldest) + (30% of previous)

                    // sets hesitation value to true if at least one contains hesitation
                    if (previousTestBigrams[bigram.Key].hesitation)
                    {
                        hesitation = true;
                    }
                }

                // if the latest test ALSO contains the problem letter
                if (latestTestBigrams.ContainsKey(bigram.Key))
                {
                    combinedRate += latestTestBigrams[bigram.Key].errorRate * 0.5;  // sets error weighting: (20% of oldest) + (30% of previous) + (50% of latest)

                    // sets hesitation value to true if at least one contains hesitation
                    if (latestTestBigrams[bigram.Key].hesitation)
                    {
                        hesitation = true;
                    }
                }
                combinedBigramData.Add(bigram.Key, (combinedRate, hesitation));
            }

            foreach (var bigram in previousTestBigrams)
            {
                // if the oldest test DOESN'T contain the problem bigram in the previous test
                if (!oldestTestBigrams.ContainsKey(bigram.Key))
                {
                    double combinedRate = bigram.Value.errorRate * 0.3;  // sets error weighting: (30 % of previous)
                    bool hesitation = bigram.Value.hesitation;

                    if (latestTestBigrams.ContainsKey(bigram.Key))
                    {
                        combinedRate += latestTestBigrams[bigram.Key].errorRate * 0.6;  // sets error weighting: (30 % of previous) + (50 % of latest)

                        // sets hesitation value to true if at least one contains hesitation
                        if (latestTestBigrams[bigram.Key].hesitation)
                        {
                            hesitation = true;
                        }
                    }
                    combinedBigramData.Add(bigram.Key, (combinedRate, hesitation));
                }
            }

            foreach (var bigram in latestTestBigrams)
            {
                // if ONLY the latest test contains the problem bigram
                if (!previousTestBigrams.ContainsKey(bigram.Key) && !oldestTestBigrams.ContainsKey(bigram.Key))
                {
                    combinedBigramData.Add(bigram.Key, (bigram.Value.errorRate * 0.5, bigram.Value.hesitation));  // sets error weighting: (50 % of latest)
                }
            }
            return combinedBigramData;
        }
    }
}
