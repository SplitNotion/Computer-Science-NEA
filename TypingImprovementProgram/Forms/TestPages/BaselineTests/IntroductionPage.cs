namespace TypingImprovementProgram.Forms.SetupPages
{
    //  This class simply displays the IntroductionPage before the BaselineTest, which describes what the BaselineTest is and how it works.
    public partial class IntroductionPage : UserControl
    {
        public event EventHandler IfIntroductionAcceptClicked;

        public IntroductionPage()
        {
            InitializeComponent();
        }

        private void btnIntroductionAccept_Click(object sender, EventArgs e)
        {
            IfIntroductionAcceptClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
