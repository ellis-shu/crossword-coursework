using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crossword_coursework
{
    internal class MenuFoundationsClass
    {
        public class MenuFoundations
        {
            // attributes
            public string text { get; set; }
            public int lineNumber;
            public double xIndex;

            // constructor
            public MenuFoundations(string text, int lineNumber, double xIndex)
            {
                this.text = text;
                this.lineNumber = lineNumber;
                this.xIndex = xIndex;
            }

            // methods
            public string getText()
            {
                return this.text;
            }

            public void clearText()
            {
                double xPosition = 0.01 + (this.xIndex / 10); // calculates terminal position
                Console.SetCursorPosition((int)(Console.WindowWidth * xPosition), this.lineNumber); // sets the position of the cursor to the correct position
                for (int i = 0; i < this.text.Length; i++)
                {
                    Console.Write(" ");

                }
            }

            public void DisplayText()
            {
                double xPosition = 0.01 + (this.xIndex / 10); // calculates terminal position
                Console.SetCursorPosition((int)(Console.WindowWidth * xPosition), this.lineNumber); // sets the position of the cursor to the correct position
                Console.WriteLine(this.getText()); // outputs object set text
            }

            public static void FullClear()
            {
                Console.Clear();
                Console.SetCursorPosition((int)((Console.WindowWidth - "Crossword Game".Length) * 0.5), 0);
                Console.WriteLine("Crossword Game");
            }
        }
    }
}
