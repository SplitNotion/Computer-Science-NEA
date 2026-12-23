using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypingImprovementProgram.Interfaces
{
    // This interface contains the properties which must be used and implemented by both the BaselineTestPage and the PracticeTestPage user controls.
    // It allows other classes, specifically the PerformanceAnalyser class, to interact with the data within the two TestPage classes in a consistent way, so that these classes don't need to know the type of test being conducted.
    // Consequently, there is minimal repeated code in the PerformanceAnalyser class regarding the initialised data.
    internal interface ITypingTest
    {
        int IncorrectCounter { get; }
        int TotalCharacterAttempts { get; }
        int TotalTypedCharacters { get; }
        int TotalCorrectWordCharacters { get; }
        int TotalCharacters {  get; }
        int TotalWords { get; }
        int UserID { get; }
        double TotalTestSeconds { get; }
        int TypedWords { get; }
        string TestNote { get; }
        string Difficulty { get; }
    }
}
