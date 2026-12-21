using System.Diagnostics;
using TypingImprovementProgram.Algorithms.WordAnalysis;
using TypingImprovementProgram.Database;
using TypingImprovementProgram.Models;
using System.Runtime.InteropServices;
using TypingImprovementProgram.Forms;
using TypingImprovementProgram.Forms.SetupPages;
using TypingImprovementProgram.Forms.LoginPages;
namespace TypingImprovementProgram
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool tableCreated = DatabaseManager.CreateTables();

            if (tableCreated)
            {
                Application.Run(new LoginPageForm(tableCreated));
                
                WordAnalyser analyser = new WordAnalyser();
                analyser.AnalyseFile("words.txt");
            }
            else
            {
                Application.Run(new LoginPageForm());
            }
        }
    }
}