using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TypingImprovementProgram.Algorithms.TestAnalysis;
using TypingImprovementProgram.Algorithms.TestGeneration;
using TypingImprovementProgram.Database;
using TypingImprovementProgram.Forms.TestPages;
using TypingImprovementProgram.Interfaces;
using TypingImprovementProgram.Models;

namespace TypingImprovementProgram.Forms.SetupPages
{
    public partial class BaselineTestPage : UserControl, ITypingTest
    {
        TypingDisplayControl display = new TypingDisplayControl();
        TypingTestManager typingTestManager = new TypingTestManager();
        BaselineTestGenerator generator = new BaselineTestGenerator();
        HesitationAnalyser hesitationAnalyser = new HesitationAnalyser();

        private bool testFinished = false;
        private int currentIndex = 0;
        private Stopwatch totalTypingTimeStopwatch = new Stopwatch();

        public int IncorrectCounter { get; private set; }
        public int TotalCharacters { get; private set; }
        public int TotalCharacterAttempts { get; private set; }
        public int TotalWords { get; private set; }
        public int TypedWords { get; private set; }
        public int UserID { get; private set; }
        public double TotalTestSeconds { get; private set; }
        public int TotalCorrectWordCharacters { get; private set; }

        public int TotalTypedCharacters => currentIndex;
        public string TestNote => "Baseline Test";
        public string Difficulty => "Fixed";


        // this initialises the typing display control, including its dimensions and position, plus some other fields and variables
        public BaselineTestPage(int userID)
        {
            InitializeComponent();
            this.UserID = userID;
            lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            btnContinueBaselineTest.Visible = false;

            display.Location = new Point(30, 250);
            display.Size = new Size(1450, 200);
            TabStop = true;

            Controls.Add(display);
            LoadTest();

            TotalCharacters = display.TotalCharacters;
            TotalWords = display.TotalWords;

            UpdateProgressLabel();
            KeyPress += BaselineTestPage_KeyPress; // calls key press method
        }

        private void LoadTest()
        {
            display.Characters.Clear();
            List<string> lines = generator.GenerateBaselineText();
            display.NumberOfLines = lines.Count;

            typingTestManager.LoadTest(lines, display);

            display.Characters[0].State = CharacterState.Current; // colours the first character blue
            keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, null);

            display.MakeDisplayReady();

            display.Refresh(); // calls to redraw (e.g. OnPaint method)
            this.Focus();

        }

        public void UpdateProgressLabel()
        {
            lbltypedWordProgressCounter.Text = TypedWords + "/" + TotalWords;
        }

        private void CapsLockChecker(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.CapsLock)
            {
                lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            }
        }

        private void BaselineTestPage_KeyPress(object? sender, KeyPressEventArgs e) // method which reacts to each keypress
        {
            char? incorrectCharacter = null;
            int correctWordCharacters = 0;

            if (currentIndex == 0)
            {
                typingTestManager.StartTiming();
                totalTypingTimeStopwatch.Start();
            }

            if (testFinished)
            {
                return;
            }


            #region Backspace Key Function
            // allows for backspace, however disallowing over space between words
            if (e.KeyChar == (char)Keys.Back)
            {
                if (typingTestManager.BackspaceHandling(currentIndex, display.Characters) == true)
                {
                    currentIndex--;

                    if (currentIndex > 0 && display.Characters[currentIndex - 1].State == CharacterState.Incorrect)
                    {
                        keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, display.Characters[currentIndex - 1].Character);
                    }
                    else
                    {
                        keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, null);
                    }
                }
                display.Refresh();
                return;
            }
            #endregion

            TotalCharacterAttempts++;
            if (currentIndex < display.Characters.Count)
            {
                typingTestManager.RecordKey(display.Characters[currentIndex].Character);
            }

            incorrectCharacter = typingTestManager.CharacterBigramAttributeAssignment(e.KeyChar, currentIndex, display.Characters, out correctWordCharacters); // Character Assignment
            TotalCorrectWordCharacters += correctWordCharacters;

            if (incorrectCharacter != null)
            {
                IncorrectCounter++;
            }

            bool nextCharacterExists = typingTestManager.MoveToNextCharacter(ref currentIndex, display.Characters); // whether test can continue to next character, or test should end

            // end of test event
            if (!nextCharacterExists)
            {
                FinishTest();
            }
            else
            {
                keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, incorrectCharacter);

                // updates number of typed words
                if (currentIndex > 0 && display.Characters[currentIndex - 1].Character == ' ')
                {
                    TypedWords++;
                    UpdateProgressLabel();
                }

                // shifts all text lines up when second row is completed
                if (display.Characters[currentIndex].Line > display.CurrentLine + 1)
                {
                    display.CurrentLine++;
                }
            }
            display.Refresh();
        }

        private void FinishTest()
        {
            typingTestManager.StopTiming();
            totalTypingTimeStopwatch.Stop();
            testFinished = true;
            btnContinueBaselineTest.Visible = true;
            TypedWords++;
            keyboardVisualiserControl1.ResetKeyColours();
            UpdateProgressLabel();

        }

        private void btnContinueBaselineTest_Click(object sender, EventArgs e)
        {
            TotalTestSeconds = totalTypingTimeStopwatch.Elapsed.TotalSeconds;
            hesitationAnalyser.AnalyseHesitaton(typingTestManager.timings);
            PerformanceAnalyser performanceAnalyser = new PerformanceAnalyser(this, hesitationAnalyser, typingTestManager);

            totalTypingTimeStopwatch.Reset();
            IncorrectCounter = 0;
            TotalCharacterAttempts = 0;
            TotalCorrectWordCharacters = 0;
            typingTestManager = new TypingTestManager();
            hesitationAnalyser = new HesitationAnalyser();

            display.Characters.Clear();
            currentIndex = 0;
            btnContinueBaselineTest.Visible = false;
            display.CurrentLine = 0;
            TypedWords = 0;


            if (generator.testNumber != 3)
            {
                ResetTest();
            }
            else
            {
                CompleteBaselineTests();
            }
        }

        private void ResetTest()
        {
            testFinished = false;
            LoadTest();
            TotalWords = display.TotalWords;
            TotalCharacters = display.TotalCharacters;
            UpdateProgressLabel();
        }

        private void CompleteBaselineTests()
        {
            Controls.Remove(display);
            lbltypedWordProgressCounter.Visible = false;
            keyboardPanel.Visible = false;
            testFinished = true;

            DatabaseManager.CompletedBaselineTest(UserID);

            this.FindForm().Hide();
            MainPagesForm mainPagesForm = new MainPagesForm(UserID);
            mainPagesForm.Show();
        }

    }
}
