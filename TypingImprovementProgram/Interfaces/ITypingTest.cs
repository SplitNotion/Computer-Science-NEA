using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypingImprovementProgram.Interfaces
{
    internal interface ITypingTest
    {
        int IncorrectCounter { get; }
        int TotalCharacterAttempts { get; }
        int TotalTypedCharacters { get; }  // total number of characters the user has typed (including spaces, ignoring retyped letters)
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
