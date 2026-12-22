using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypingImprovementProgram.Models
{
    // This class represents every individual character which is displayed during a typing test.
    // It stores the character which should be typed, the state of the character (e.g. Typed, Untyped, Correct and Incorrect) designated by an Enum, and the line of the test which the character appears on.
    public class DisplayCharacter
    {
        public char Character { get; set; } 
        public CharacterState State { get; set; } = CharacterState.Untyped; 
        public int Line { get; set; }
    }

    // enum for all different states a char object can have
    public enum CharacterState 
    {
        Untyped,
        Current,
        Correct,
        Incorrect,
    }
}
