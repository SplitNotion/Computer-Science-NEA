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
using TypingImprovementProgram.Forms.TestPages;
using TypingImprovementProgram.Models;
using TypingImprovementProgram.Interfaces;
using System.Security.Policy;

namespace TypingImprovementProgram.Forms.SetupPages
{
    public partial class PracticeTestPage : UserControl, ITypingTest
    {
        TypingDisplayControl display = new TypingDisplayControl();
        TypingTestManager typingTestManager = new TypingTestManager();
        PracticeTestGenerator generator;
        HesitationAnalyser hesitationAnalyser = new HesitationAnalyser();

        private bool testFinished = false;
        private int currentIndex = 0;
        private bool timerInUse = false;
        private int remainingTime;
        private Stopwatch totalTypingTimeStopwatch = new Stopwatch();

        public int IncorrectCounter { get; private set; }
        public int TotalCharacters { get; private set; }
        public int TotalCharacterAttempts { get; private set; }
        public int TotalWords { get; private set; }
        public int TypedWords { get; private set; }
        public int UserID { get; private set; }
        public double TotalTestSeconds { get; private set; }
        public int TotalCorrectWordCharacters { get; private set; }
        public string Difficulty { get; private set; }
        
        public int TotalTypedCharacters => currentIndex;
        public string TestNote => "Practice Test";



        // this initialises the typing display control, including its dimensions and position, plus some other fields and variables
        public PracticeTestPage()
        {
            InitializeComponent();
            lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            btnContinuePracticeTest.Visible = false;

            display.Location = new Point(30, 250);
            display.Size = new Size(1450, 200);
            TabStop = true;

            Controls.Add(display);

            KeyPress += PracticeTestPage_KeyPress; // calls key press method
        }

        public void InitialiseTest(string difficulty, int testTiming, int testWords, int userID)
        {
            this.Difficulty = difficulty;
            this.UserID = userID;
            generator = new PracticeTestGenerator(difficulty, testTiming, testWords);
            this.remainingTime = testTiming;
            CheckTimer();
            generator.GetLatestUserData(userID);

            LoadTest();
        }

        private void CheckTimer()
        {
            if (remainingTime != -1)
            {
                lblTimerDisplay.Visible = true;
                lblTimerDisplay.Text = Convert.ToString(remainingTime);
                lbltypedWordProgressCounter.Visible = false;
                timerInUse = true;
            }
        }


        private void LoadTest()
        {
            display.Characters.Clear();
            List<string> lines = generator.GeneratePracticeText();
            display.NumberOfLines = lines.Count;

            typingTestManager.LoadTest(lines, display);

            display.Characters[0].State = CharacterState.Current; // colours the first character blue
            keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, null);

            display.MakeDisplayReady();
            TotalCharacters = display.TotalCharacters;
            TotalWords = display.TotalWords;
            UpdateProgressLabel();
            lblPracticeTestPage.Text = TestNote.ToUpper();
            lblAccuracyResult.Visible = false;
            lblrawWPMResult.Visible = false;
            lblWPMResult.Visible = false;
            lblTotalMistakesResult.Visible = false;
            lblTestDurationResult.Visible = false;
            lblTestOptions.Visible = false;

            display.Invalidate(); // calls to redraw (e.g. OnPaint method)
            this.Focus();
        }


        public void UpdateProgressLabel()
        {
            lbltypedWordProgressCounter.Text = TypedWords + "/" + TotalWords;
        }

        private void CapsLockChecker(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.CapsLock && testFinished == false)
            {
                lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            }
        }

        private void PracticeTestPage_KeyPress(object? sender, KeyPressEventArgs e) // method which reacts to each keypress
        {
            char? incorrectCharacter = null;
            int correctWordCharacters = 0;

            if (currentIndex == 0)
            {
                typingTestManager.StartTiming();
                totalTypingTimeStopwatch.Start();
                TypedWords = 0;

                if (timerInUse)
                {
                    testTimer.Start();
                }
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
                typingTestManager.StopTiming();
                totalTypingTimeStopwatch.Stop();
                testFinished = true;
                btnContinuePracticeTest.Visible = true;
                TypedWords++;
                keyboardVisualiserControl1.ResetKeyColours();
                UpdateProgressLabel();
            }

            else
            {
                keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, incorrectCharacter);

                // updates number of typed words
                if (display.Characters[currentIndex - 1].Character == ' ')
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

        private void btnContinuePracticeTest_Click(object sender, EventArgs e)
        {
            display.Characters.Clear();
            btnContinuePracticeTest.Visible = false;
            display.CurrentLine = 0;

            TotalTestSeconds = totalTypingTimeStopwatch.Elapsed.TotalSeconds;
            hesitationAnalyser.AnalyseHesitaton(typingTestManager.timings);
            PerformanceAnalyser performanceAnalyser = new PerformanceAnalyser(this, hesitationAnalyser, typingTestManager);

            Controls.Remove(display);
            lbltypedWordProgressCounter.Visible = false;
            lblTimerDisplay.Visible = false;
            keyboardPanel.Visible = false;
            testFinished = true;
            ManageResultsScreen(performanceAnalyser.NetWPM, performanceAnalyser.RawWPM, performanceAnalyser.TestAccuracy);

            currentIndex = 0;
        }

        private void ManageResultsScreen(double netWPM, double rawWPM, double accuracy)
        {
            lblPracticeTestPage.Text = "RESULTS";
            lblWPMResult.Text = $"  YOUR TYPING SPEED:\n{netWPM} WPM";
            lblrawWPMResult.Text = $"  Raw WPM:\n{rawWPM}";
            lblAccuracyResult.Text = $"  Accuracy: \n{accuracy}%";
            lblTestDurationResult.Text = $"  Test Duration: \n{Math.Round(TotalTestSeconds, 1)} secs";
            lblTotalMistakesResult.Text = $"   Total Mistakes: \n {IncorrectCounter}";
            lblTestOptions.Text = $"Difficulty: {Difficulty}\nNumber of Words: {TypedWords}";

            lblTotalMistakesResult.Location = new Point(206, 465);
            lblTestDurationResult.Location = new Point(861, 465);

            lblAccuracyResult.Visible = true;
            lblrawWPMResult.Visible = true;
            lblWPMResult.Visible = true;
            lblTotalMistakesResult.Visible = true;
            lblTestDurationResult.Visible = true;
            lblTestOptions.Visible = true;
        }

        private void testTimer_Tick(object sender, EventArgs e)
        {
            remainingTime--;

            lblTimerDisplay.Text = TimeSpan.FromSeconds(remainingTime).ToString("ss");

            if (remainingTime <= 0)
            {
                testTimer.Stop();
                typingTestManager.StopTiming();
                totalTypingTimeStopwatch.Stop();
                testFinished = true;
                btnContinuePracticeTest.Visible = true;
                TypedWords++;
            }

        }
    }
}
