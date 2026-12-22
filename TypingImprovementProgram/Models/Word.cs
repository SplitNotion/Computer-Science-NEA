using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TypingImprovementProgram.Algorithms.WordAnalysis;

namespace TypingImprovementProgram.Models
{
    // This class is primarily used for the Startup Word Analysis algorithms, which goes through the initial text file containing all possible words, and analyses each word to be inserted into the database. 
    internal class Word
    {
        public string Text { get; set; }
        public int Length { get; set; }
        public Dictionary<char, int> LetterFrequency { get; set; }
        public WordDifficulty Difficulty { get; set; }   
    }
}   