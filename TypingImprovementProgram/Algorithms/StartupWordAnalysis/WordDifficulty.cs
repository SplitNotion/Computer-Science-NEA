using TypingImprovementProgram.Models;

namespace TypingImprovementProgram.Algorithms.WordAnalysis
{
    // This class is used to calculate the individual scores for each word in the words.txt file.
    // These scores are then returned to the WordAnalyser class, to be added to the database for future test generation.
    internal class WordDifficulty
    {
        public float AlternatingHands { get; set; }
        public double AverageDistance { get; set; }
        public int DistanceScore { get; set; }
        public int LengthScore { get; set; }
        public float AlternatingScore { get; set; }
        public int SameCharScore { get; set; }
        public int RareCharScore { get; set; }
        public int SameFingerScore { get; set; }

        public double TotalScore =>
            LengthScore +
            AlternatingScore +
            SameCharScore +
            SameFingerScore +
            RareCharScore +
            DistanceScore;

        // primary method which calculates the individual difficulty scores for each word
        public void WordDifficultyCalculator(Word word)
        {
            double totalDistance = 0.0;
            int sameFingerCount = 0;
            int sameCharCount = 0;
            int sameHandCount = 0;
            int rareCharCount = 0;
            double reliability = 0;

            for (int i = 0; i < word.Length - 1; i++)
            {
                char firstChar = word.Text[i];
                char secondChar = word.Text[i + 1];

                Finger finger1 = FingerMapping.Fingers[firstChar];
                Finger finger2 = FingerMapping.Fingers[secondChar];

                Hand hand1 = FingerMapping.GetHand(finger1);
                Hand hand2 = FingerMapping.GetHand(finger2);


                totalDistance += CalculateCharDistance(firstChar, secondChar);
                AverageDistance = totalDistance / (word.Length - 1);

                // reliability reduces the effect small words have on individual scores
                reliability = Math.Min((double)(word.Length - 1) / 5, 1.0);

                // if fingers are the same (often difficult)
                if (finger1 == finger2) 
                {
                    sameFingerCount++;
                }
                // same letter (harder, as not expected)
                if (firstChar == secondChar) 
                {
                    sameCharCount++;
                }
                // if hands are same (easier)
                if (hand1 == hand2)
                {
                    sameHandCount++;
                }
                // if hand is different each letter (alternating hands)
                if (hand1 != hand2) 
                {
                    word.Difficulty.AlternatingHands += 1;
                }
                // if character is a rare character
                if (FingerMapping.rareCharacters.ContainsKey(firstChar))
                {
                    word.Difficulty.RareCharScore += FingerMapping.rareCharacters[firstChar];
                    rareCharCount++;
                }
            }

            float alternatingRatio = word.Difficulty.AlternatingHands / (word.Length - 1);
            word.Difficulty.AlternatingScore = (int)Math.Round((1 - alternatingRatio) * 20 * reliability); // score 1-20

            float sameFingerRatio = (float)sameFingerCount / (word.Length - 1);
            word.Difficulty.SameFingerScore = (int)Math.Round(sameFingerRatio * 30 * reliability);  // score 1-30
           
            float sameCharRatio = (float)sameCharCount / (word.Length - 1);
            word.Difficulty.SameCharScore = (int)Math.Round(sameCharRatio * 20 * reliability); // score 1-20

            if (rareCharCount != 0)
            {
                float rareCharRatio = (float)word.Difficulty.RareCharScore / rareCharCount;
                word.Difficulty.RareCharScore = (int)Math.Round((rareCharRatio / 10) * 25 * reliability); // score 1-25
            }
            else
            {
                word.Difficulty.RareCharScore = 0;
            }

            int rawLength = Math.Min(word.Length, 10);  
            word.Difficulty.LengthScore = (int)Math.Round((rawLength / 10.0) * 50); // score 1-50
        }


        // calculates the distance between the physical keys of two sequentially typed characters
        private double CalculateCharDistance(char firstChar, char secondChar)
        {
            var charPosition1 = FingerMapping.KeyPositions[firstChar];
            var charPosition2 = FingerMapping.KeyPositions[secondChar];

            double xCoordDistance = charPosition2.X - charPosition1.X;
            double yCoordDistance = charPosition2.Y - charPosition1.Y;

            return Math.Sqrt((xCoordDistance * xCoordDistance) + (yCoordDistance * yCoordDistance));
        }

        // calculates the Distance Score
        public void CalculateDistanceScore(double minDistance, double maxDistance)   
        {
            double normalised = (AverageDistance - minDistance) / (maxDistance - minDistance);

            DistanceScore = (int)Math.Round(normalised * 60);      // distance score 1-60
        }

    }
}
