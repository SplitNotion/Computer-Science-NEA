namespace TypingImprovementProgram.Algorithms.TestGeneration
{
    // This class is used to generate the three individual Baseline Tests which they must complete fully before they are able to access the main application and hence generate their own practice tests.
    // In essence, this class generates Baseline Tests using a pre-determined set of words separated into 3 difficulties, which are then randomised and then split into tests, and then into lines per test.
    internal class BaselineTestGenerator
    {
        public int testNumber = 0;
        readonly Random random = new Random();
        private readonly List<string> shuffledBaselineWords;

        public BaselineTestGenerator()
        {
            // randomises the words in the baselineWords list, so that each Baseline Test is never the same.
            shuffledBaselineWords = baselineWords.OrderBy(x => random.Next()).ToList();
        }            

        // entire scope of words which will be generated between the three individual baseline tests.
        private readonly List<string> baselineWords = new List<string>
        {
            "fresh", "each", "would", "about", "which", "set", "from", "post", "order",
            "group", "bug", "next", "bulk", "read", "eight", "tube", "pour", "myth",
            "ugly", "bingo", "pink", "ray", "mime", "cult", "aware", "higher", "gone",
            "void", "guilty", "wage", "start", "folk", "lift", "sandy", "brick", "bull",

            "semester", "people", "because", "pressure", "certain", "prayed", "example", "clause", "operate",
            "plasma", "spoken", "stretch", "toxic", "friends", "enable", "drain", "campus", "peace",
            "change", "flower", "urban", "leading", "assets", "jazz", "mostly", "preview", "viking",
            "grade", "swift", "medal", "destiny", "object", "survey", "achieve", "supreme", "rabbit",

            "amateur", "disassociate", "yesterday", "forgiven", "commission", "machinery", "substitute", "arthritis", "designing",
            "backslide", "forbidden", "boulder", "asylum", "continent", "meeting", "infringement", "miniature", "algorithm",
            "technology", "absorbed", "chemical", "complicated", "village", "wellington", "pharmacy", "utilise", "unauthorised",
            "subjective", "experience", "keyboard", "language", "detailed", "disclaimer", "fundamental", "malpractice", "cellular"
        };

        // generates a singular test by sorting the first 36 words into individual lines, then returning it as a list of strings
        // for the following tests, the following 36 words are used etc.
        public List<string> GenerateBaselineText()
        {
            List<string> linesTest = new List<string>();
            int startIndex = testNumber * 36;

            for (int line = 0; line < 4; line++)
            {
                List<string> tempWordList = new List<string>();

                for (int i = 0; i < 9; i++)
                {
                    tempWordList.Add(shuffledBaselineWords[startIndex + line * 9 + i]);
                }

                string tempSentence = string.Join(" ", tempWordList);

                tempSentence += " ";
                linesTest.Add(tempSentence);
            }

            testNumber++;
            return linesTest;
        }
    }
}
