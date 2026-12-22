using TypingImprovementProgram.Forms.SetupPages;

namespace TypingImprovementProgram.Forms.MainPages
{
    // This class is the gateway to the user generating custom practice tests.
    // It allows the user, through the use of selectable buttons, to choose the settings they desire for the test, and then consequently generate a new practice test for them to complete.
    // This class also manages all error prevention and the disabling of settings if two or more settings selected conflict.
    public partial class PracticePage : UserControl
    {
        private const int MinCustomWords = 14;
        private const int MaxCustomWords = 100;

        private readonly int userID;
        private string difficulty = "Mixed";
        private int testTiming = -1;
        private int testWords = -1;

        public PracticePage(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            HideCustomLengthInputs();
        }

        private void btnGeneratePracticeTest_Click(object sender, EventArgs e)
        {
            // 99 meaning that it is a custom value
            if (testWords == 99)
            {
                if (txtBoxCustomLength.Text.Any(c => !char.IsDigit(c)) || txtBoxCustomLength.Text == "" || Convert.ToInt32(txtBoxCustomLength.Text) < MinCustomWords || Convert.ToInt32(txtBoxCustomLength.Text) > MaxCustomWords)
                {
                    MessageBox.Show("   Number of words must be an integer between 15-99", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }

                testWords = Convert.ToInt32(txtBoxCustomLength.Text);
            }

            this.FindForm().Hide();
            PracticeTestForm practiceTestForm = new PracticeTestForm(userID, difficulty, testTiming, testWords);
            practiceTestForm.Show();
        }


        private void btnDifficultyMixed_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel1.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnDifficultyMixed.BackColor = Color.Gray;
            difficulty = "Mixed";
        }

        private void btnDifficultyEasy_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel1.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnDifficultyEasy.BackColor = Color.Gray;
            difficulty = "Easy";
        }

        private void btnDifficultyMedium_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel1.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnDifficultyMedium.BackColor = Color.Gray;
            difficulty = "Medium";
        }

        private void btnDifficultyHard_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel1.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnDifficultyHard.BackColor = Color.Gray;
            difficulty = "Hard";
        }

        private void btnTimedNone_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel2.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnTimedNone.BackColor = Color.Gray;
            EnableLengthButtons();
            testTiming = -1;
        }

        private void btnTimed15Sec_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel2.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnTimed15Sec.BackColor = Color.Gray;
            DisableLengthButtons();
            testTiming = 15;
        }

        private void btnTimed30Sec_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel2.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnTimed30Sec.BackColor = Color.Gray;
            DisableLengthButtons();
            testTiming = 30;
        }

        private void btnTimed1Min_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel2.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnTimed1Min.BackColor = Color.Gray;
            DisableLengthButtons();
            testTiming = 60;
        }

        private void btnLengthRandom_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel3.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnLengthRandom.BackColor = Color.Gray;
            HideCustomLengthInputs();
            testWords = -1;
        }

        private void btnLength30Words_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel3.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnLength30Words.BackColor = Color.Gray;
            HideCustomLengthInputs();
            testWords = 30;
        }

        private void btnLength40Words_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel3.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnLength40Words.BackColor = Color.Gray;
            HideCustomLengthInputs();
            testWords = 40;
        }

        private void btnLengthCustom_Click(object sender, EventArgs e)
        {
            foreach (Button button in flowLayoutPanel3.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
            }
            btnLengthCustom.BackColor = Color.Gray;
            txtBoxCustomLength.Visible = true;
            lblCustomLength.Visible = true;
            testWords = 99;
        }

        private void HideCustomLengthInputs()
        {
            txtBoxCustomLength.Visible = false;
            lblCustomLength.Visible = false;
        }

        private void DisableLengthButtons()
        {
            foreach (Button button in flowLayoutPanel3.Controls.OfType<Button>())
            {
                button.BackColor = Color.DimGray;
                button.Enabled = false;
            }
            HideCustomLengthInputs();
        }

        private void EnableLengthButtons()
        {
            foreach (Button button in flowLayoutPanel3.Controls.OfType<Button>())
            {
                button.BackColor = Color.White;
                button.Enabled = true;
            }
            btnLengthRandom.BackColor = Color.Gray;
        }
    }
}
