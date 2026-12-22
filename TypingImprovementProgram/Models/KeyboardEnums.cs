using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypingImprovementProgram.Models
{
    // This file defines two enumerations such as Hand (Left/Right Hand) and Finger (LeftPinky, RightIndex etc.).
    // This is used for the WordDifficulty class, where two consecutive letters are compared and analysed to get a final difficulty score.
    public enum Hand
    {
        Left,
        Right
    }

    public enum Finger
    {
        LeftPinky,
        LeftRing,
        LeftMiddle,
        LeftIndex,
        RightIndex,
        RightRing,
        RightMiddle,
        RightPinky
    }
}
