using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypingImprovementProgram.Models
{
    // This class is used to store the timing information between each individual user keystroke, storing the character which has been typed and the time since the last typed key. 
    // This can be used to analyse the user’s typing habits (hesitation especially).
    public class KeystrokeTiming
    {
        public char CharacterTyped { get; set; }
        public TimeSpan TimeSinceLastTypedKey { get; set; }

    }
}
