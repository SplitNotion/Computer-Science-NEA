using System.Diagnostics;
using TypingImprovementProgram.Algorithms.TestAnalysis;
using TypingImprovementProgram.Algorithms.TestGeneration;
using TypingImprovementProgram.Forms.TestPages;
using TypingImprovementProgram.Models;
using TypingImprovementProgram.Interfaces;

namespace TypingImprovementProgram.Forms.SetupPages
{
    // This class is the user control which the user uses to complete any Practice Test which the user requests to generate. Visibly, it is identical to the PracticeTestPage (excluding the Timed Test Mode and the results screen which is displayed after test completion)
    // The user control contains both the TypingDisplayControl, which displays the text for the user to type (including their progress through the text), as well as the KeyboardVisualiserControl, which, as the name suggests, is a keyboard visualisation for the user to see exactly which key that they need to type next.
    // This class manages the execution, and some processing, of what occurs in each test. For example, it contains the functions relating to the test starting and finishing and various event handlers. It also coordinates the performance analysis of each test.
    // This class receives its tests from the PracticeTestGenerator class only.
    // It also frequently references the TypingTestManager class for many of its methods, which contains methods identical to both this class and the BaselineTestPage class.
    // All code that is still present in these classes, which may be the same in both, all require usage of the individual control's properties and fields (such as labels), so these have not been shared in TypingTestManager for this reason.

    public partial class PracticeTestPage : UserControl, ITypingTest
    {
        readonly TypingDisplayControl display = new TypingDisplayControl();

        readonly TypingTestManager typingTestManager = new TypingTestManager();
        readonly HesitationAnalyser hesitationAnalyser = new HesitationAnalyser();
        PracticeTestGenerator generator;

        private bool testStarted = false;
        private bool testFinished = false;
        private int currentIndex = 0;
        private bool timerInUse = false;
        private int remainingTime;
        private readonly Stopwatch totalTypingTimeStopwatch = new Stopwatch();

        public int IncorrectCounter { get; private set; }
        public int TotalCharacters { get; private set; }
        public int TotalCharacterAttempts { get; private set; }
        public int TotalWords { get; private set; }
        public int TypedWords { get; private set; }
        public double TotalTestSeconds { get; private set; }
        public int TotalCorrectWordCharacters { get; private set; }

        public int UserID { get; private set; }
        public string Difficulty { get; private set; }

        public int TotalTypedCharacters => currentIndex;
        public string TestNote => "Practice Test";


        // constructor which initialises the typing display control, including its dimensions and position, plus some other fields and variables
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

        #region TestInitialisation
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

        // method which checks if test is timed, so that a timer is displayed and used for the test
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

        // method which requests test to be generated and calls for the test words to be displayed. It also configures the page into a state ready for use.
        private void LoadTest()
        {
            // resets and requests new test to be generated
            display.Characters.Clear();
            List<string> lines = generator.GeneratePracticeText();
            display.NumberOfLines = lines.Count;

            typingTestManager.GetLetterBigramOpportunities(lines, display);

            // sets display and keyboard visualiser colours
            display.Characters[0].State = CharacterState.Current; 
            keyboardVisualiserControl1.SetKeyColour(display.Characters[currentIndex].Character, null);

            // configures the page ready for use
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

            // calls to redraw (e.g. OnPaint method) and allows for typing
            display.Invalidate(); 
            this.Focus();
        }
        #endregion

        #region TestOperations
        // method which begins the test once the user first starts typing
        private void StartTest()
        {
            typingTestManager.StartTiming();
            totalTypingTimeStopwatch.Start();
            TypedWords = 0;

            if (timerInUse)
            {
                testTimer.Start();
            }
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
            int correctWordCharacters = 0;
            TotalCharacterAttempts++;

            if (currentIndex < display.Characters.Count)
            {
                typingTestManager.RecordKey(display.Characters[currentIndex].Character);
            }

            // Assigns individual attributes to each letter
            char? incorrectCharacter = typingTestManager.LetterBigramAttributeAssignment(keyChar, currentIndex, display.Characters, out correctWordCharacters);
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
            btnContinuePracticeTest.Visible = true;
            TypedWords++;
        }

        private void DisplayTestResultsScreen(double netWPM, double rawWPM, double accuracy)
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
        #endregion

        #region EventHandlers
        // method which reacts accordingly to each keypress
        private void PracticeTestPage_KeyPress(object? sender, KeyPressEventArgs e) 
        {
            if (testFinished)
            {
                return;
            }

            if (!testStarted)
            {
                StartTest();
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

        // method which handles when the user presses the continue button after the test finishes
        private void btnContinuePracticeTest_Click(object sender, EventArgs e)
        {
            display.Characters.Clear();
            btnContinuePracticeTest.Visible = false;
            display.CurrentLine = 0;

            TotalTestSeconds = totalTypingTimeStopwatch.Elapsed.TotalSeconds;
            hesitationAnalyser.AnalyseHesitaton(typingTestManager.Timings);
            PerformanceAnalyser performanceAnalyser = new PerformanceAnalyser(this, hesitationAnalyser, typingTestManager);

            Controls.Remove(display);
            lbltypedWordProgressCounter.Visible = false;
            lblTimerDisplay.Visible = false;
            keyboardPanel.Visible = false;
            DisplayTestResultsScreen(performanceAnalyser.NetWPM, performanceAnalyser.RawWPM, performanceAnalyser.TestAccuracy);

            currentIndex = 0;
        }

        // checks after each keypress if Capslock button has been pressed, so that a warning display may appear/disappear
        private void CapsLockChecker(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.CapsLock && testFinished == false)
            {
                lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            }
        }

        // handles timed test timer function (updates once per second)
        private void testTimer_Tick(object sender, EventArgs e)
        {
            remainingTime--;

            lblTimerDisplay.Text = TimeSpan.FromSeconds(remainingTime).ToString("ss");

            if (remainingTime <= 0)
            {
                testTimer.Stop();
                FinishTest();
            }
        }
        #endregion
    }
}
