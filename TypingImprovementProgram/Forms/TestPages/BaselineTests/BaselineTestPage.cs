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
    // This class is the user control which the user uses to complete the three Baseline Tests. Visibly, it is identical to the PracticeTestPage. 
    // The user control contains both the TypingDisplayControl, which displays the text for the user to type (including their progress through the text), as well as the KeyboardVisualiserControl, which, as the name suggests, is a keyboard visualisation for the user to see exactly which key that they need to type next.
    // This class manages the execution, and some processing, of what occurs in each individual test. For example, it contains the functions relating to the test starting and finishing and various event handlers. It also coordinates the performance analysis of each test.
    // This class receives its tests from the BaselineTestGenerator class only, and is preceded by the IntroductionPage class.
    // It also frequently references the TypingTestManager class for many of its methods, which contains methods identical to both this class and the PracticeTestPage class.
    // All code that is still present in these classes, which may be the same in both, all require usage of the individual control's properties and fields (such as labels), so these have not been shared in TypingTestManager for this reason.
    public partial class BaselineTestPage : UserControl, ITypingTest
    {
        readonly TypingDisplayControl display = new TypingDisplayControl();

        TypingTestManager typingTestManager = new TypingTestManager();
        readonly BaselineTestGenerator generator = new BaselineTestGenerator();
        HesitationAnalyser hesitationAnalyser = new HesitationAnalyser();

        private bool testStarted = false;
        private bool testFinished = false;
        private int currentIndex = 0;
        private readonly Stopwatch totalTypingTimeStopwatch = new Stopwatch();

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


        // constructor which initialises the typing display control, including its dimensions and position, plus some other fields and variables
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
            KeyPress += BaselineTestPage_KeyPress;
        }

        #region TestInitialisation
        // method which requests test to be generated and calls for the test words to be displayed. It also configures the page into a state ready for use.
        private void LoadTest()
        {
            // resets and requests new test to be generated
            display.Characters.Clear();
            List<string> lines = generator.GenerateBaselineText();
            display.NumberOfLines = lines.Count;

            typingTestManager.GetLetterBigramOpportunities(lines, display);

            // sets display and keyboard visualiser colours
            display.Characters[0].State = CharacterState.Current; 
            keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, null);

            display.MakeDisplayReady();

            // calls to redraw (e.g. OnPaint method) and allows for typing
            display.Refresh(); 
            this.Focus();
        }
        #endregion

        #region TestOperations
        // method which begins the test once the user first starts typing
        private void StartTest()
        {
            typingTestManager.StartTiming();
            totalTypingTimeStopwatch.Start();
            testStarted = true;
        }

        // method which allows for backspace, however disallowing over space between words and when user is already on first character
        private void ManageBackspace()
        {
            if (typingTestManager.BackspaceHandling(currentIndex, display.Characters))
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
        }

        // method which process each character after each individual keypress
        private char? ProcessCharacter(char keyChar)
        {
            TotalCharacterAttempts++;

            if (currentIndex < display.Characters.Count)
            {
                typingTestManager.RecordKey(display.Characters[currentIndex].Character);
            }

            // Assigns individual attributes to each letter
            char? incorrectCharacter = typingTestManager.LetterBigramAttributeAssignment(keyChar, currentIndex, display.Characters, out int correctWordCharacters);
            TotalCorrectWordCharacters += correctWordCharacters;

            if (incorrectCharacter != null)
            {
                IncorrectCounter++;
            }

            return incorrectCharacter;
        }

        public void UpdateProgressLabel()
        {
            lbltypedWordProgressCounter.Text = TypedWords + "/" + TotalWords;
        }
        #endregion

        #region EndofTest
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

        // method which resets the current test so that the next baseline test may be initialised and started
        private void ResetTest()
        {
            testStarted = false;
            testFinished = false;
            LoadTest();
            TotalWords = display.TotalWords;
            TotalCharacters = display.TotalCharacters;
            UpdateProgressLabel();
        }

        // method which closes baseline test screen and opens the main dashboard if all baseline tests have been completed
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

        #endregion

        #region EventHandlers
        // method which reacts accordingly to each keypress
        private void BaselineTestPage_KeyPress(object? sender, KeyPressEventArgs e) // method which reacts to each keypress
        {
            if (!testStarted)
            {
                StartTest();
            }

            if (testFinished)
            {
                return;
            }

            if (e.KeyChar == (char)Keys.Back)
            {
                ManageBackspace();
                return;
            }

            char? incorrectCharacter = ProcessCharacter(e.KeyChar);

            // whether test can continue to next character, or test should end
            bool nextCharacterExists = typingTestManager.MoveToNextCharacter(ref currentIndex, display.Characters);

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

        // method which handles when the user presses the continue button after the test finishes, and manages if new baseline test should be created, or the main pages opened
        private void btnContinueBaselineTest_Click(object sender, EventArgs e)
        {
            TotalTestSeconds = totalTypingTimeStopwatch.Elapsed.TotalSeconds;
            hesitationAnalyser.AnalyseHesitaton(typingTestManager.Timings);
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

        // checks after each keypress if Capslock button has been pressed, so that a warning display may appear/disappear
        private void CapsLockChecker(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.CapsLock)
            {
                lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            }
        }
        #endregion
    }
}
