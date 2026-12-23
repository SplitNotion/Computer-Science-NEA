namespace TypingImprovementProgram.Forms.SetupPages
{
    // This class houses the Keyboard Visualiser, which is used as a virtual display of the user's keyboard, so they can easily tell which key they need to press next on their screen.
    public partial class KeyboardVisualiserControl : UserControl
    {
        private readonly List<KeyboardKey> keys = new List<KeyboardKey>();

        public KeyboardVisualiserControl()
        {
            InitializeComponent();
            this.Font = new Font("Arial", 24);
            CreateKeyboard();
        }

        // This class represents each indivdiual keyboard key, containing text, physical sizing bounds and boolean variables regarding its state.
        public class KeyboardKey
        {
            public string Text { get; set; }
            public Rectangle Bounds { get; set; }
            public bool IsCurrent {  get; set; }
            public bool WasIncorrect { get; set; }

            public KeyboardKey(string text, Rectangle bounds)
            {
                Text = text;
                Bounds = bounds;
                IsCurrent = false;
                WasIncorrect = false;
            }
        }

        private void CreateKeyboard()
        {
            keys.Clear();
            const int Gap = 5;
            int availableWidth = (Width - 30) - (9 * Gap);
            int keyWidth = (availableWidth) / 10;

            int keyHeight = keyWidth - 20;

            string[] rows =
            { 
              "QWERTYUIOP",
              "ASDFGHJKL",
              "ZXCVBNM,.",
            };

            // loops through rows and each character in each row to draw each individual key
            for (int row = 0; row < rows.Length; row++) 
            {
                for (int column = 0; column < rows[row].Length; column++) 
                {
                    int x = 15 + column * (keyWidth + Gap);
                    int y = (row * (keyHeight + Gap)) + 25;

                    if (row == 1)
                    {
                        x += (int)Math.Round(((keyWidth + Gap) * 0.25));
                    }

                    else if (row == 2)
                    {
                        x += (int)Math.Round(((keyWidth + Gap) * 0.75));
                    }

                    Rectangle rectangle = new Rectangle (
                        x,
                        y,
                        keyWidth, 
                        keyHeight);

                    keys.Add(new KeyboardKey(rows[row][column].ToString(), rectangle));
                }
            }
        }

        // method which paints the keys onto the display
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            foreach (KeyboardKey key in keys)
            {
                Color keyColour = Color.LightGray;

                if (key.WasIncorrect)
                {
                    keyColour = Color.Red;
                }
                else if (key.IsCurrent)
                {
                    keyColour = Color.Teal;
                }

                using (Brush brush = new SolidBrush(keyColour))
                {
                    g.FillRectangle(brush, key.Bounds);
                }

                using (Pen pen = new Pen(Color.Black))
                {
                    g.DrawRectangle(pen, key.Bounds);
                }

                using (Brush textBrush = new SolidBrush(Color.Black))
                {
                    StringFormat stringFormat = new StringFormat()
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center,
                    };

                    g.DrawString(key.Text, Font, textBrush, key.Bounds, stringFormat);
                }
            }
        }

        // method which sets the key colour of the current character, and previous incorrect character if applicable
        public void SetKeyColour(char currentCharacter, char? incorrectCharacter)
        {
            foreach (KeyboardKey key in keys)
            {
                bool newIsCurrent = key.Text.Equals(currentCharacter.ToString(), StringComparison.OrdinalIgnoreCase);

                bool newIsIncorrect = incorrectCharacter.HasValue && key.Text.Equals(incorrectCharacter.Value.ToString(), StringComparison.OrdinalIgnoreCase);

                if ((key.IsCurrent != newIsCurrent) || (key.WasIncorrect !=  newIsIncorrect))
                {
                    key.IsCurrent = newIsCurrent;
                    key.WasIncorrect = newIsIncorrect;
                    Invalidate(key.Bounds);
                }
            }
        }

        public void ResetKeyColours()
        {
            foreach (KeyboardKey key in keys)
            {
                key.IsCurrent = false;
                key.WasIncorrect = false;
            }
            Invalidate();
        }
    }
}
