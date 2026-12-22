using TypingImprovementProgram.Models;

namespace TypingImprovementProgram.Forms.TestPages
{
    // This class is one of the most complicated in the entire system.
    // It's role is to recieve the generated tests, and to paint each line of words onto the screen using the OnPaint() method, instead of simply displaying text.
    // It also prevents lines from overflowing the designated space on the screen, as each test has independently generated words of different lengths.
    // Everything that is displayed onto the visible typing text display, is managed through this class.

    public class TypingDisplayControl : Control
    {
        public List<DisplayCharacter> Characters { get; set; } = new List<DisplayCharacter>(); // stores each character being displayed as a list
        public int CurrentLine { get; set; }
        public int NumberOfLines { get; set; }
        public int TotalWords { get; private set; }
        public int TotalCharacters => Characters.Count;

        public TypingDisplayControl()
        {
            // stops flickering, draws everything onto the screen at once
            DoubleBuffered = true; 

            TabStop = false;
            Font = new Font("Consolas", 30); 
            BackColor = Color.White;
        }

        #region OverflowPreventionFunctions
        // method which checks the width of each line to decide whether any words need to be removed and placed on the last line to prevent the text from overflowing the screen
        private List<DisplayCharacter> CheckLineWidth(Graphics graphics, int lineNumber, float maxWidth)
        {
            List<DisplayCharacter> lineCharacters = Characters.Where(c => c.Line == lineNumber).ToList();  // all characters on the line
            List<DisplayCharacter> removedCharacters = new List<DisplayCharacter>();  // list of characters that have been removed from the line (in correct order)

            // remove words while the total width of all the words on the line exceed the max width of the line then append these words into a list of characters
            while (CalculateLineWidth(graphics, lineCharacters) > maxWidth)
            {
                List<DisplayCharacter> removedWords = RemoveLastWords(lineCharacters);
                removedCharacters.InsertRange(0, removedWords);   // inserts the removed words into a new list
            }

            // deletes every removed character from the main Characters list
            foreach (DisplayCharacter character in Characters.Where(c => c.Line == lineNumber).ToList())
            {
                if (!lineCharacters.Contains(character))
                {
                    Characters.Remove(character);
                }
            };

            return removedCharacters;
        }

        // method which calculates the total width of the line including the characters displayed
        private float CalculateLineWidth(Graphics graphics, List<DisplayCharacter> characters)
        {
            float width = 0;

            foreach (DisplayCharacter character in characters)
            {
                SizeF size = graphics.MeasureString(character.Character.ToString(), Font);

                if (character.Character == ' ')
                {
                    width += size.Width + 8;
                }
                else
                {
                    width += size.Width - 14;
                }
            }
            return width;
        }

        // method which removes the last words on an overflowing line and returns them in a separate list
        private static List<DisplayCharacter> RemoveLastWords(List<DisplayCharacter> characters)
        {
            List<DisplayCharacter> removedWords = new List<DisplayCharacter>();

            // removes trailing space
            if (characters.Count > 0 && characters.Last().Character == ' ')
            {
                removedWords.Insert(0, characters.Last());
                characters.RemoveAt(characters.Count - 1);
            }

            // adds last (removed) characters to a new list until it reaches a space (i.e. new word)
            while (characters.Count > 0 && characters.Last().Character != ' ')
            {
                removedWords.Insert(0, characters.Last());
                characters.RemoveAt(characters.Count - 1);
            }
            return removedWords;
        }

        #endregion


        // Method which calls the Overflow Prevention Functions, and then gets total word count
        public void MakeDisplayReady()
        {
            using (Graphics graphics = CreateGraphics())
            {
                float maxWidth = 1420;

                List<DisplayCharacter> removedCharacters = new List<DisplayCharacter>();

                for (int i = 0; i < NumberOfLines; i++)
                {
                    removedCharacters.AddRange(CheckLineWidth(graphics, CurrentLine + i, maxWidth));
                }

                int lastLine = CurrentLine + NumberOfLines - 1;
                List<DisplayCharacter> lastLineCharacters = Characters.Where(c => c.Line == lastLine).ToList();  // all characters which are on the last line (used to check total space available)
                List<DisplayCharacter> wordBeingChecked = new List<DisplayCharacter>();  // each individual word to be checked if it can fit, taken from the removed words

                foreach (DisplayCharacter character in removedCharacters)
                {
                    wordBeingChecked.Add(character);  // adds characters until a full word is ready to be checked
                    if (character.Character == ' ')
                    {
                        // moves to a new line if it exceeds the max width
                        if (CalculateLineWidth(graphics, lastLineCharacters) + CalculateLineWidth(graphics, wordBeingChecked) > maxWidth)
                        {
                            lastLine++;  
                            lastLineCharacters.Clear();
                        }

                        // sets the line of the word being checked to the current max line value (whether it's on the same line or on a new line)
                        foreach (DisplayCharacter c in wordBeingChecked)      
                        {
                            c.Line = lastLine;
                        }

                        Characters.AddRange(wordBeingChecked);  // adds the word being checked to the test
                        lastLineCharacters.AddRange(wordBeingChecked);  // remaining available space is shortened accordingly to new word being added to final line
                        wordBeingChecked.Clear();
                    }
                }

                // for last word in wordBeingChecked (as it doesn't include a space)
                if (wordBeingChecked.Count > 0)
                {
                    // moves to a new line if it exceeds the max width
                    if (CalculateLineWidth(graphics, lastLineCharacters) + CalculateLineWidth(graphics, wordBeingChecked) > maxWidth)
                    {
                        lastLine++;  
                        lastLineCharacters.Clear();
                    }

                    // sets the line of the word being checked to the current max line value
                    foreach (DisplayCharacter c in wordBeingChecked)
                    {
                        c.Line = lastLine;
                    }
                    Characters.AddRange(wordBeingChecked);
                }
                TotalWords = GetTotalWordCount();

                if (Characters[Characters.Count - 1].Character == ' ')
                {
                    Characters.RemoveAt(Characters.Count - 1); // removes extra space at end of test
                }
            }
            Refresh();
        }


        // OnPaint() is called automatically when control needs repainting - does not happen immediately, hence separate MakeDisplayReady() method
        protected override void OnPaint(PaintEventArgs e) 
        {
            base.OnPaint(e);

            using (Pen pen = new Pen(Color.Black, 3))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }

            float x = 20; // moves text left/right on control
            float y = 20; // moves text up/down on control

            int lastLine = CurrentLine;

            foreach (DisplayCharacter character in Characters)
            {
                // Ignore characters which are on a previous line, or a few lines ahead (only 3 lines can be seen at any one time)
                if (character.Line < CurrentLine || character.Line > CurrentLine + 2)
                {
                    continue;
                }

                // automatically creates line separations for variable number of lines in the test
                if (character.Line != lastLine)
                {
                    x = 20;
                    y = 20 + ((character.Line - CurrentLine) * 54);
                    lastLine = character.Line;
                }

                Brush brush = Brushes.Gray;

                // caret jumps after each character
                if ((character.State == CharacterState.Current) && (character.Character != ' '))  
                {
                    e.Graphics.FillRectangle(
                        Brushes.Black,
                        x + 7,
                        y,
                        2,
                        FontHeight);
                }

                // caret stays before space
                else if ((character.State == CharacterState.Current) && (character.Character == ' '))   
                {
                    e.Graphics.FillRectangle(
                        Brushes.Black,  // colour
                        x + 4,          // x
                        y,              // y
                        2,              // width
                        FontHeight);    // height
                }

                // manages character colours based on state
                switch (character.State)
                {
                    case CharacterState.Current:
                        brush = Brushes.Blue;
                        break;

                    case CharacterState.Correct:
                        brush = Brushes.Green;
                        break;

                    case CharacterState.Incorrect:
                        brush = Brushes.Red;
                        break;

                    case CharacterState.Untyped:
                        break;

                    default:
                        brush = Brushes.Gray;
                        break;
                }

                // draws the character
                e.Graphics.DrawString(                      
                    character.Character.ToString(),
                    Font,
                    brush,
                    x,
                    y);

                // measures the length of each character
                SizeF size = e.Graphics.MeasureString(character.Character.ToString(), Font);
                if (character.Character == ' ')
                {
                    x += size.Width + 8;  // increases gap for space
                }
                else
                {
                    x += size.Width - 14;  // decreases gap between letters
                }
            }
        }

        private int GetTotalWordCount()
        {
            int totalWords = 0;

            if (Characters[Characters.Count - 1].Character == ' ')
            {
                totalWords--;
            } 

            foreach (DisplayCharacter character in Characters)
            {
                if (character.Character == ' ')
                {
                    totalWords++;
                }
            }
            return totalWords + 1;
        }
    }
}
