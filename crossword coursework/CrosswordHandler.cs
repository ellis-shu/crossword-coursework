using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls.Expressions;
using Microsoft.Win32;
using static crossword_coursework.AccountHandler;
using static crossword_coursework.CreateHandler;
using static crossword_coursework.MenuFoundationsClass;
using SysJson = System.Text.Json;

namespace crossword_coursework
{
    internal class CrosswordHandler
    {
        public class WordClass
        {
            // Attributes
            public string word { get; set; }
            public string downOrAcross { get; set; }
            public int wordLength { get; set; }
            public int startRow { get; set; }
            public int startColumn { get; set; }
            public bool wordFound = false;

            // Constructor
            public WordClass(string word, string downOrAcross, int wordLength, int startRow, int startColumn)
            {
                this.word = word;
                this.downOrAcross = downOrAcross;
                this.wordLength = wordLength;
                this.startRow = startRow;
                this.startColumn = startColumn;
            }

            // Methods
        }
        public class NodeClass
        {
            // Attributes
            public int row { get; set; }
            public int column { get; set; }
            public bool selected { get; set; }
            public bool partOfWord { get; set; }
            public string downOrAcross { get; set; }
            public char nodeKey { get; set; }
            public char userInput = '\0';
            public int positionInWord { get; set; }
            public string wordHint { get; set; }
            public string wordBelongsTo { get; set; }

            // Constructor
            public NodeClass(int row, int column)
            {
                this.row = row;
                this.column = column;
                this.selected = false;
            }


        }
        public class GridClass
        {
            // Attributes
            public int rows { get; set; }
            public int columns { get; set; }
            public NodeClass[][] nodes { get; set; }

            public NodeClass selectedNode { get; set; }

            // Constructor
            public GridClass(int rows, int columns)
            {
                this.rows = rows;
                this.columns = columns;
                nodes = new NodeClass[rows][];
                for (int r = 0; r < rows; r++)
                {
                    nodes[r] = new NodeClass[columns];
                }
            }

            // Methods
            public void setSelectedNode(int row, int column)
            {
                if (0 <= row && rows - 1 >= row && 0 <= column && columns - 1 >= column)
                {
                    this.selectedNode.selected = false;
                    this.nodes[row][column].selected = true;
                    this.selectedNode = this.nodes[row][column];
                }
            }
            public void createGrid()
            {
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        this.nodes[i][j] = new NodeClass(i, j);
                    }
                }
                selectedNode = nodes[0][0];
            }
            public void displayGrid(string infoToShow, LocalPlayerData user)
            {
                for (int i = 0; i < rows; i++)
                {
                    Console.SetCursorPosition(10, 6 + i + i);

                    for (int j = 0; j < columns; j++)
                    {
                        if (this.nodes[i][j].selected)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                        }
                        if (this.nodes[i][j].partOfWord)
                        {
                            if (infoToShow == "create instructions")
                            {
                                Console.Write("   " + this.nodes[i][j].nodeKey + "   ");
                            }
                            else
                            {
                                if (this.nodes[i][j].userInput != '\0')
                                {
                                    Console.Write("   {0}   ", this.nodes[i][j].userInput);
                                }
                                else
                                {
                                    Console.Write("   ?   ");
                                }
                            }
                        }
                        else
                        {
                            Console.Write("   *   ");
                        }
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
                MenuFoundations arrowGuidance = new MenuFoundations("Use Arrow Keys to Move", 5, 6.75);
                MenuFoundations selectWordGuidance = new MenuFoundations("Use [A] or [D] to select direction", 6, 6.75);
                MenuFoundations selectWordGuidance2 = new MenuFoundations("Use numbers for row/column", 5, 6.75);
                MenuFoundations selectGuidance = new MenuFoundations("Use Enter To select", 6, 6.75); // change linenum to 7 when playing
                MenuFoundations publishGuidance = new MenuFoundations("Use ESC to finish and publish!", 7, 6.75);
                MenuFoundations exitGuidance = new MenuFoundations("Use Q to Quit!", 8, 6.75);
                MenuFoundations submitGuidance = new MenuFoundations("Use ESC to submit puzzle!", 9, 6.75);
                MenuFoundations hintsGuidance = new MenuFoundations("use [H] for a hint (random letter)", 10, 6.75);
                switch (infoToShow)
                {
                    case "create instructions":
                        arrowGuidance.DisplayText();
                        selectGuidance.DisplayText();
                        publishGuidance.DisplayText();
                        break;
                    case "play instructions":
                        selectWordGuidance.DisplayText();
                        selectWordGuidance2.DisplayText();
                        selectGuidance.lineNumber = 7;
                        selectGuidance.DisplayText();
                        exitGuidance.DisplayText();
                        submitGuidance.DisplayText();
                        if (user.hints)
                        {
                            hintsGuidance.DisplayText();
                        }
                        break;
                }
            }

            public void refreshGrid(string infoToShow, LocalPlayerData user)
            {
                for (int i = 0; i < rows; i++)
                {
                    Console.SetCursorPosition(10, 6 + i + i);

                    for (int j = 0; j < columns; j++)
                    {
                        Console.Write("     ");
                    }
                }
                this.displayGrid(infoToShow, user);
            }

            public void deleteWord(int startRow, int startColumn, string direction)
            {
                string word = this.nodes[startRow][startColumn].wordBelongsTo;
                for (int i = 0; i < word.Length; i++)
                {
                    if (direction == "Across")
                    {
                        if (this.nodes[startRow][startColumn + i].downOrAcross == "Both")
                        {
                            this.nodes[startRow][startColumn + i].downOrAcross = "Down";
                            this.nodes[startRow][startColumn + i].wordHint = "unknown";
                            this.nodes[startRow][startColumn + i].positionInWord = -1;
                            this.nodes[startRow][startColumn + i].wordBelongsTo = "unknown";
                        }
                        else
                        {
                            this.nodes[startRow][startColumn + i].nodeKey = '\0';
                            this.nodes[startRow][startColumn + i].partOfWord = false;
                            this.nodes[startRow][startColumn + i].wordBelongsTo = null;
                            this.nodes[startRow][startColumn + i].wordHint = null;
                            this.nodes[startRow][startColumn + i].downOrAcross = null;
                            this.nodes[startRow][startColumn + i].positionInWord = 0;
                        }
                    }
                    else
                    {
                        if (this.nodes[startRow][startColumn + i].downOrAcross == "Both")
                        {
                            this.nodes[startRow][startColumn + i].downOrAcross = "Across";
                            this.nodes[startRow][startColumn + i].wordHint = "unknown";
                            this.nodes[startRow][startColumn + i].positionInWord = -1;
                            this.nodes[startRow][startColumn + i].wordBelongsTo = "unknown";
                        }
                        else
                        {
                            this.nodes[startRow + i][startColumn].nodeKey = '\0';
                            this.nodes[startRow + i][startColumn].partOfWord = false;
                            this.nodes[startRow + i][startColumn].wordBelongsTo = null;
                            this.nodes[startRow + i][startColumn].wordHint = null;
                            this.nodes[startRow + i][startColumn].downOrAcross = null;
                            this.nodes[startRow + i][startColumn].positionInWord = 0;
                        }

                    }
                }
            }
            public void addWord(int startRow, int startColumn, string direction)
            {
                MenuFoundations enterWord = new MenuFoundations("Enter the Word you would like to Submit:", (rows * 2) + 7, 0);
                MenuFoundations enterHint = new MenuFoundations("Enter the Hint you would like to submit:", (rows * 2) + 10, 0);
                MenuFoundations outOfBounds = new MenuFoundations("Word Entered is Out Of Bounds or Not Long Enough!!", (rows * 2) + 10, 0);
                MenuFoundations exitOffer = new MenuFoundations("Press ESC to exit, or any other key to continue.", (rows * 2) + 11, 0);
                string enteredWord = null;
                string enteredHint = null;
                while (true)
                {
                    enterWord.DisplayText();
                    enterHint.DisplayText();
                    Console.SetCursorPosition(0, (rows * 2) + 8);
                    enteredWord = Console.ReadLine();
                    Console.SetCursorPosition(0, (rows * 2) + 11);
                    enteredHint = Console.ReadLine();
                    Console.SetCursorPosition(0, (rows * 2) + 8);
                    for (int i = 0; i < enteredWord.Length; i++)
                    {
                        Console.Write(" ");
                    }
                    Console.SetCursorPosition(0, (rows * 2) + 11);
                    for (int i = 0; i < enteredHint.Length; i++)
                    {
                        Console.Write(" ");
                    }
                    enterWord.clearText();
                    enterHint.clearText();
                    if (direction == "Across")
                    {
                        if (enteredWord.Length + startColumn > columns || enteredWord.Length < 2)
                        {
                            outOfBounds.DisplayText();
                            exitOffer.DisplayText();
                            ConsoleKeyInfo exitKey = Console.ReadKey(true);
                            outOfBounds.clearText();
                            exitOffer.clearText();
                            if (exitKey.Key == ConsoleKey.Escape)
                            {
                                enterWord.clearText();
                                return;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < enteredWord.Length; i++)
                            {
                                NodeClass nodeEditing = this.nodes[startRow][startColumn + i];
                                nodeEditing.nodeKey = enteredWord[i];
                                nodeEditing.partOfWord = true;
                                nodeEditing.wordHint = enteredHint;
                                nodeEditing.positionInWord = i;
                                nodeEditing.wordBelongsTo = enteredWord;
                                if (nodeEditing.downOrAcross != "Down")
                                {
                                    nodeEditing.downOrAcross = "Across";
                                }
                                else
                                {
                                    nodeEditing.downOrAcross = "Both";
                                }
                            }
                            return;
                        }
                    }
                    else
                    {
                        if (enteredWord.Length + startRow > rows || enteredWord.Length < 2)
                        {
                            outOfBounds.DisplayText();
                            exitOffer.DisplayText();
                            ConsoleKeyInfo exitKey = Console.ReadKey(true);
                            outOfBounds.clearText();
                            exitOffer.clearText();
                            if (exitKey.Key == ConsoleKey.Escape)
                            {
                                enterWord.clearText();
                                return;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < enteredWord.Length; i++)
                            {
                                NodeClass nodeEditing = this.nodes[startRow + i][startColumn];
                                nodeEditing.nodeKey = enteredWord[i];
                                nodeEditing.partOfWord = true;
                                nodeEditing.wordHint = enteredHint;
                                nodeEditing.wordBelongsTo = enteredWord;
                                nodeEditing.positionInWord = i;
                                if (nodeEditing.downOrAcross != "Across")
                                {
                                    nodeEditing.downOrAcross = "Down";
                                }
                                else
                                {
                                    nodeEditing.downOrAcross = "Both";
                                }
                            }
                            return;
                        }
                    }
                }
            }

            // Playing crossword
            public bool playCrossword(CreateCrossword crossword, LocalPlayerData user)
            {
                bool completed = false;
                bool quit = false;
                while (!completed && !quit)
                {
                    this.displayGrid("play instructions", user);
                    Console.SetCursorPosition(0, (this.rows * 2) + 5);

                    MenuFoundations directionAsk = new MenuFoundations("Across [A] or Down [D]?", this.rows * 2 + 5, 0);
                    if (user.hints)
                    {
                        directionAsk.text += " (Use [H] for a hint)";
                    }
                    MenuFoundations rowAsk = new MenuFoundations("Enter row number:", this.rows * 2 + 7, 0);
                    MenuFoundations columnAsk = new MenuFoundations("Enter column number:", this.rows * 2 + 9, 0);
                    MenuFoundations noWord = new MenuFoundations("No word starts at this position.", this.rows * 2 + 5, 0);
                    MenuFoundations enterGuess = new MenuFoundations("Enter your guess (CANCEL to cancel):", this.rows * 2 + 7, 0);
                    MenuFoundations notAllRight = new MenuFoundations("Not all entries are correct!", this.rows * 2 + 7, 0);

                    string hiddenWord = null;
                    string wordClue = null;
                    bool invalidInput = false;
                    string direction = "";

                    directionAsk.DisplayText();
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    bool continueloop = true;
                    switch (key.Key)
                    {
                        case ConsoleKey.A:
                            direction = "Across";
                            break;

                        case ConsoleKey.D:
                            direction = "Down";
                            break;

                        case ConsoleKey.H:
                            if (user.hints)
                            {
                                Random rand = new Random();
                                bool gotUnknownNode = false;
                                int randomWordSelect = -1;
                                int nextPointInWord = 0;
                                int completedWordCount = 0;
                                List<NodeClass> wordNodes = new List<NodeClass>();


                                while (!gotUnknownNode && completedWordCount < crossword.Words)
                                {
                                    randomWordSelect = rand.Next(0, crossword.Words);

                                    string word = crossword.WordData[randomWordSelect][3];

                                    int startRow = int.Parse(crossword.WordData[randomWordSelect][0]);
                                    int startColumn = int.Parse(crossword.WordData[randomWordSelect][1]);
                                    direction = crossword.WordData[randomWordSelect][2];

                                    for (int i = 0; i < word.Length; i++)
                                    {
                                        int letterRow = startRow;
                                        int letterColumn = startColumn;

                                        if (direction == "Across")
                                            letterColumn += i;
                                        else
                                            letterRow += i;

                                        if (char.ToUpper(nodes[letterRow][letterColumn].userInput) != char.ToUpper(nodes[letterRow][letterColumn].nodeKey))
                                        {
                                            gotUnknownNode = true;
                                            nextPointInWord = i;
                                            break;
                                        }
                                    }
                                    if (!wordNodes.Exists(node => node == this.nodes[startRow][startColumn]))
                                    {
                                        completedWordCount++;
                                        wordNodes.Add(this.nodes[startRow][startColumn]);
                                    }
                                    else if (wordNodes.Count(node => node == this.nodes[startRow][startColumn]) < 2 && this.nodes[startRow][startColumn].downOrAcross == "Both")
                                    {
                                        completedWordCount++;
                                        wordNodes.Add(this.nodes[startRow][startColumn]);
                                    }
                                }
                                
                                if (crossword.WordData[randomWordSelect][2] == "Across")
                                {
                                    int randomRow = int.Parse(crossword.WordData[randomWordSelect][0]);
                                    int randomColumn = int.Parse(crossword.WordData[randomWordSelect][1]) + nextPointInWord;
                                    NodeClass randomNode = this.nodes[randomRow][randomColumn];
                                    if (randomNode.partOfWord)
                                    {
                                        randomNode.userInput = char.ToUpper(randomNode.nodeKey);
                                    }
                                }
                                else
                                {
                                    int randomRow = int.Parse(crossword.WordData[randomWordSelect][0]) + nextPointInWord;
                                    int randomColumn = int.Parse(crossword.WordData[randomWordSelect][1]);
                                    NodeClass randomNode = this.nodes[randomRow][randomColumn];
                                    if (randomNode.partOfWord)
                                    {
                                        randomNode.userInput = char.ToUpper(randomNode.nodeKey);
                                    }
                                }
                            }
                            continueloop = false;
                            break;
                        case ConsoleKey.Q:
                            quit = true;
                            continue;
                        case ConsoleKey.Escape:
                            bool allCorrect = true;
                            for (int i = 0; i < this.rows; i++)
                            {
                                for (int j = 0; j < this.columns; j++)
                                {
                                    if (char.ToUpper(this.nodes[i][j].userInput) != char.ToUpper(this.nodes[i][j].nodeKey))
                                    {
                                        allCorrect = false;
                                    }
                                }
                            }
                            if (allCorrect)
                            {
                                completed = true;
                            }
                            else
                            {
                                notAllRight.DisplayText();
                                Thread.Sleep(1000);
                                notAllRight.clearText();
                            }
                                continue;
                        default:
                            continueloop = false;
                            break;
                    }
                    int row = 0;
                    int column = 0;
                    if (continueloop)
                    {
                        try
                        {
                            rowAsk.DisplayText();
                            Console.SetCursorPosition(0, this.rows * 2 + 8);
                            row = int.Parse(Console.ReadLine()) - 1;

                            Console.SetCursorPosition(0, this.rows * 2 + 8);
                            for (int i = 0; i < row.ToString().Length; i++)
                            {
                                Console.Write(" ");
                            }

                            columnAsk.DisplayText();
                            Console.SetCursorPosition(0, this.rows * 2 + 10);
                            column = int.Parse(Console.ReadLine()) - 1;

                            Console.SetCursorPosition(0, this.rows * 2 + 10);
                            for (int i = 0; i < column.ToString().Length; i++)
                            {
                                Console.Write(" ");
                            }
                        }
                        catch
                        {
                            Console.WriteLine("Invalid input."); invalidInput = true;
                        }
                        bool startHere = false;
                        columnAsk.clearText();
                        rowAsk.clearText();
                        directionAsk.clearText();

                        if (invalidInput == false)
                        {
                            foreach (List<string> wordData in crossword.WordData)
                            {
                                int storedRow = int.Parse(wordData[0]);
                                int storedColumn = int.Parse(wordData[1]);
                                string storedDirection = wordData[2];
                                hiddenWord = wordData[3];
                                wordClue = wordData[4];

                                if (storedRow == row &&
                                    storedColumn == column &&
                                    storedDirection == direction)
                                {
                                    startHere = true;
                                    break;
                                }
                            }

                            if (startHere)
                            {

                                Console.SetCursorPosition(0, (this.rows * 2) + 5);
                                Console.WriteLine("Hint: " + wordClue);

                                Console.SetCursorPosition(0, (this.rows * 2) + 5);
                                for (int i = 0; i < ("Hint: " + wordClue).Length; i++)
                                {
                                    Console.Write(" ");
                                }

                                enterGuess.DisplayText();
                                string userGuess = "";
                                while (userGuess.Length != hiddenWord.Length)
                                {
                                    userGuess = Console.ReadLine();
                                    Console.SetCursorPosition(0, this.rows * 2 + 8);
                                    for (int i = 0; i < userGuess.Length; i++)
                                    {
                                        Console.Write(" ");
                                    }
                                    enterGuess.clearText();
                                    if (userGuess.ToUpper() != "CANCEL" && userGuess.Length == hiddenWord.Length)
                                    {
                                        if (user.autoCheck)
                                        {
                                            if (userGuess.ToUpper() == hiddenWord.ToUpper())
                                            {
                                                for (int i = 0; i < userGuess.Length; i++)
                                                {
                                                    if (direction == "Across")
                                                    {
                                                        crossword.grid.nodes[row][column + i].userInput = char.ToUpper(userGuess[i]);
                                                    }
                                                    else
                                                    {
                                                        crossword.grid.nodes[row + i][column].userInput = char.ToUpper(userGuess[i]);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            for (int i = 0; i < userGuess.Length; i++)
                                            {
                                                if (direction == "Across")
                                                {
                                                    crossword.grid.nodes[row][column + i].userInput = char.ToUpper(userGuess[i]);
                                                }
                                                else
                                                {
                                                    crossword.grid.nodes[row + i][column].userInput = char.ToUpper(userGuess[i]);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                noWord.DisplayText();
                                Thread.Sleep(750);
                            }
                        }
                    }
                    noWord.clearText();
                    this.refreshGrid("play instructions", user);
                }
                if (completed)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
