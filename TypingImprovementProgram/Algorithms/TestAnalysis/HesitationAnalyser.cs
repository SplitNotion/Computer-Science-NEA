using TypingImprovementProgram.Models;

namespace TypingImprovementProgram.Algorithms.TestAnalysis
{
    // This class is used to calculate the mean interval times of each individual letter and bigram which is typed by the user in each test they complete.
    // Using these means, it uses the standard deviation formula to calculate a threshold whereby the letter/bigram can be described as having been hesitated on.
    // Hesitation is then marked as true in the Hesitated boolean for each individual letter of bigram in the Problems database tables.
    internal class HesitationAnalyser
    {
        private const double StandardDeviationAdjustment = 0.3;
        private const int MinimumBigramOccurences = 3;

        private List<KeystrokeTiming> baselineTimings = new List<KeystrokeTiming>();
        private readonly Dictionary<char, double> letterMeanTimes = new Dictionary<char, double>();
        private readonly Dictionary<char, int> letterCount = new Dictionary<char, int>();
        private readonly Dictionary<char, double> letterTotals = new Dictionary<char, double>();
        private readonly Dictionary<string, double> bigramMeanTimes = new Dictionary<string, double>();
        private readonly Dictionary<string, int> bigramCount = new Dictionary<string, int>();
        private readonly Dictionary<string, double> bigramTotals = new Dictionary<string, double>();
        private double slowSpeedThreshold;

        public List<char> HesitatedLetters = new List<char>();
        public List<string> HesitatedBigrams = new List<string>();

        public void AnalyseHesitaton(List<KeystrokeTiming> timings)
        {
            baselineTimings.Clear();

            baselineTimings = timings;

            letterMeanTimes.Clear();
            letterCount.Clear();
            letterTotals.Clear();

            bigramMeanTimes.Clear();
            bigramCount.Clear();
            bigramTotals.Clear();

            HesitatedLetters.Clear();
            HesitatedBigrams.Clear();

            AnalyseLetterHesitation();
            AnalyseBigramHesitation();
        }

        // calculates the threshold in which letter should be characterised as having hesitation (via standard deviation formula)
        private void AnalyseLetterHesitation()
        {
            double sumTimings = 0.0;  //  Σx
            int countTimings = baselineTimings.Count; // n
            double sumSquareTimings = 0.0; // Σx^2

            foreach (KeystrokeTiming timing in baselineTimings)
            {
                sumTimings += timing.TimeSinceLastTypedKey.TotalSeconds;

                sumSquareTimings += Math.Pow(timing.TimeSinceLastTypedKey.TotalSeconds, 2);
            }

            double meanTimings = sumTimings / countTimings; // Σx/n
            double standardDeviationTimings = Math.Sqrt((sumSquareTimings / countTimings) - Math.Pow((sumTimings / countTimings), 2)); // σ
            slowSpeedThreshold = meanTimings + (StandardDeviationAdjustment * standardDeviationTimings); // 0.3σ above the mean 


            foreach (KeystrokeTiming timing in baselineTimings)
            {
                char letter = timing.CharacterTyped;
                double seconds = timing.TimeSinceLastTypedKey.TotalSeconds;

                if (!letterTotals.ContainsKey(letter))
                {
                    letterTotals[letter] = 0;
                    letterCount[letter] = 0;
                }

                letterTotals[letter] += seconds;
                letterCount[letter]++;
            }

            // calculates the mean time for each individual letter
            foreach (char letter in letterTotals.Keys)
            {
                letterMeanTimes[letter] = letterTotals[letter] / letterCount[letter];
            }

            foreach (var letter in letterMeanTimes)
            {
                if (letter.Value > (meanTimings + (standardDeviationTimings)))
                {
                    HesitatedLetters.Add(letter.Key);
                }
            }
        }

        // calculates the threshold in which bigrams should be characterised as having hesitation (via standard deviation formula used above)
        private void AnalyseBigramHesitation()
        {
            for (int i = 1; i < baselineTimings.Count; i++)
            {
                char previousLetter = baselineTimings[i - 1].CharacterTyped;
                char currentLetter = baselineTimings[i].CharacterTyped;

                string bigram = previousLetter + "" + currentLetter;
                double seconds = baselineTimings[i].TimeSinceLastTypedKey.TotalSeconds;

                if (!bigramTotals.ContainsKey(bigram))
                {
                    bigramTotals[bigram] = 0;
                    bigramCount[bigram] = 0;
                }

                bigramTotals[bigram] += seconds;
                bigramCount[bigram]++;
            }

            // calculates the mean time for each individual bigram
            foreach (string bigram in bigramTotals.Keys)
            {
                bigramMeanTimes[bigram] = bigramTotals[bigram] / bigramCount[bigram];
            }

            foreach (var bigram in bigramMeanTimes)
            {
                if (bigramCount[bigram.Key] >= MinimumBigramOccurences && bigram.Value > (slowSpeedThreshold))
                {
                    HesitatedBigrams.Add(bigram.Key);
                }
            }

            HesitatedBigrams.RemoveAll(bigram => bigram.Contains(' '));
        }

    }
}
