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
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            DatabaseManager database = new DatabaseManager();
            bool tableCreated = database.CreateTables();

            if (tableCreated)
            {
                //MessageBox.Show("Test");
                Application.Run(new LoginPageForm(tableCreated));
                
                WordAnalyser analyser = new WordAnalyser();
                analyser.AnalyseFile("words.txt");
            }
            else
            {
                Application.Run(new LoginPageForm());
            }

           // Application.Run(new LoginPageForm());


            //WordAnalyser analyser = new WordAnalyser();
            //analyser.AnalyseFile("words.txt");

            //List<Word> analysedWords = analyser.AnalyseFile("words.txt");
        }
    }
}