using System.Diagnostics;
using TypingImprovementProgram.Forms.SetupPages;
using TypingImprovementProgram.Models;

namespace TypingImprovementProgram.Forms.TestPages
{
    // This class's purpose is to house the methods which relate to both the BaselineTestPage and the PracticeTestPage in order to avoid repeated code.
    // It only includes code which is not specific to each individual class, such as individual text labels or visualiser controls.
    // Each field is situated above their relevant code, instead of all fields at the top of the class, to ease understanding.
    internal class TypingTestManager
    {
        public Dictionary<char, int> LetterOpportunities = new Dictionary<char, int>();
        public Dictionary<string, int> BigramOpportunities = new Dictionary<string, int>();

        public void GetLetterBigramOpportunities(List<string> lines, TypingDisplayControl display)
        {
            // every individual character in the generated test gets appended to letterOpportunities
            for (int i = 0; i < lines.Count; i++)
            {
                foreach (char c in lines[i])
                {
                    display.Characters.Add(new DisplayCharacter { Character = c, Line = i }); 

                    if (LetterOpportunities.ContainsKey(c))
                    {
                        LetterOpportunities[c]++;
                    }
                    else
                    {
                        LetterOpportunities.Add(c, 1);
                    }
                }

                // every individual bigram in the generated test gets appended to bigramOpportunities
                for (int j = 0; j < lines[i].Length - 1; j++)
                {
                    string bigram = "" + lines[i][j] + lines[i][j + 1];

                    if (!bigram.Contains(" "))
                    {
                        if (BigramOpportunities.ContainsKey(bigram))
                        {
                            BigramOpportunities[bigram]++;
                        }
                        else
                        {
                            BigramOpportunities.Add(bigram, 1);
                        }
                    }
                }
            }
        }

        private readonly  Stopwatch stopwatch = new Stopwatch();
        private TimeSpan previousKeyTime = TimeSpan.Zero;
        public List<KeystrokeTiming> Timings { get; set; } = new List<KeystrokeTiming>();

        public void StartTiming()
        {
            previousKeyTime = TimeSpan.Zero;
            stopwatch.Restart();
        }
        public void StopTiming()
        {
            stopwatch.Stop();
        }

        // method which records the timing interval between each typed key
        public void RecordKey(char character)
        {
            TimeSpan currentTime = stopwatch.Elapsed;
            TimeSpan interval = TimeSpan.Zero;

            if (Timings.Count > 0)
            {
                interval = currentTime - previousKeyTime;
            }

            Timings.Add(new KeystrokeTiming
            {
                CharacterTyped = character,
                TimeSinceLastTypedKey = interval,
            });

            previousKeyTime = currentTime;
        }

        // method which moves to the next character (and updates corresponding state) if key is pressed on typing test
        public bool MoveToNextCharacter(ref int currentIndex, List<DisplayCharacter> characters)
        {
            currentIndex++;

            if (currentIndex < characters.Count)
            {
                characters[currentIndex].State = CharacterState.Current;
                return true;
            }

            return false;
        }

        // method which manages prevents errors and manages character states for backspace handling
        public bool BackspaceHandling(int currentIndex, List<DisplayCharacter> characters)
        {
            if (currentIndex <= 0)
            {
                return false;
            }

            if (characters[currentIndex - 1].Character == ' ')
            {
                return false;
            }

            characters[currentIndex].State = CharacterState.Untyped;
            characters[currentIndex - 1].State = CharacterState.Current;

            return true;    
        }

        public Dictionary<char, int> IncorrectLetters = new Dictionary<char, int>();
        public Dictionary<string, int> IncorrectBigrams = new Dictionary<string, int>();
        public bool IncorrectlyTyped = false;

        // method which manages how keys are assigned correct/incorrect attributes, and calculates relevant statistics for the PerformanceAnalyser class so that WPM values can be calculated
        // it also returns the expected character so that it may be displayed red in the keyboard visualiser
        public char? LetterBigramAttributeAssignment(char typedCharacter, int currentIndex, List<DisplayCharacter> characters, out int totalCorrectWordCharacters)
        {
            char expectedCharacter = characters[currentIndex].Character;
            totalCorrectWordCharacters = 0;
            bool charCorrect = false;
            
            if (typedCharacter == expectedCharacter)                  
            {
                characters[currentIndex].State = CharacterState.Correct;          
                charCorrect = true;
            }

            else
            {
                characters[currentIndex].State = CharacterState.Incorrect;        
                IncorrectlyTyped = true;

                // adds incorrect character to a dictionary/increments occurences if it has been incorrectly typed
                char character = characters[currentIndex].Character;
                if (!IncorrectLetters.ContainsKey(character))
                {
                    IncorrectLetters.Add(character, 1);
                }
                else if (IncorrectLetters.ContainsKey(character))
                {
                    IncorrectLetters[character]++;
                }

                // adds incorrect bigrams before and after incorrect letter (e.g. word => 'wo' and 'or') to a dictionary/increments occurences if it has been incorrectly typed
                // 'before' bigram
                if (currentIndex > 0 && characters[currentIndex - 1].Character != ' ' && characters[currentIndex].Character != ' ')
                {
                    string bigramBefore = "" + characters[currentIndex - 1].Character + characters[currentIndex].Character;

                    if (!IncorrectBigrams.ContainsKey(bigramBefore))
                    {
                        IncorrectBigrams.Add(bigramBefore, 1);
                    }
                    else if (IncorrectBigrams.ContainsKey(bigramBefore) && (IncorrectBigrams[bigramBefore] < BigramOpportunities[bigramBefore]))
                    {
                        IncorrectBigrams[bigramBefore]++;
                    }
                }

                // 'after' bigram
                if (currentIndex < characters.Count - 1 && characters[currentIndex + 1].Character != ' ' && characters[currentIndex].Character != ' ')
                {
                    string bigramAfter = "" + characters[currentIndex].Character + characters[currentIndex + 1].Character;

                    if (!IncorrectBigrams.ContainsKey(bigramAfter))
                    {
                        IncorrectBigrams.Add(bigramAfter, 1);
                    }
                    else if (IncorrectBigrams.ContainsKey(bigramAfter) && (IncorrectBigrams[bigramAfter] < BigramOpportunities[bigramAfter]))
                    {
                        IncorrectBigrams[bigramAfter]++;
                    }
                }
            }

            // after each character this section checks whether the current word has been fully typed correctly and increments this total. This data is used to calculate net and raw WPM
            if (currentIndex == characters.Count - 1 || characters[currentIndex + 1].Character == ' ')
            {
                bool wordCorrect = true;

                for (int i = currentIndex; i >= 0 && characters[i].Character != ' '; i--)
                {
                    if (characters[i].State != CharacterState.Correct)
                    {
                        wordCorrect = false;
                        break;
                    }
                    totalCorrectWordCharacters++;
                }

                if (wordCorrect)
                {
                    if (currentIndex < characters.Count - 1)
                    {
                        totalCorrectWordCharacters++;
                    }
                }
                else
                {
                    totalCorrectWordCharacters = 0;
                }
            }

            if (charCorrect)
            {
                return null;
            }
            return expectedCharacter;
        }
    }
}
