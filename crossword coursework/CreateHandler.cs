using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.ApplicationServices;
using static crossword_coursework.AccountHandler;
using static crossword_coursework.CrosswordHandler;
using static crossword_coursework.MenuFoundationsClass;

using SysJson = System.Text.Json;

namespace crossword_coursework
{
    internal class CreateHandler
    {
        public class CreateCrossword
        {
            // Attributes
            public AccountDetails Owner { get; set; }
            public string Name { get; set; }
            public int Rows { get; set; }
            public int Columns { get; set; }
            public int Words = 0;
            public List<List<string>> WordData = new List<List<string>>();
            public GridClass grid { get; set; }

            // Constructor
            public CreateCrossword(AccountDetails owner, string name, int rows, int columns)
            {
                Owner = owner;
                Name = name;
                Rows = rows;
                Columns = columns;
                grid = new GridClass(Rows, Columns);
            }

            // Methods
            public static CreateCrossword selectCrossword()
            {
                MenuFoundations noCwFound = new MenuFoundations("No Crosswords Found!", 5, 0);
                MenuFoundations availableListHeader = new MenuFoundations("Available Crosswords:", 6, 0);
                MenuFoundations selectPrompt = new MenuFoundations("Select a crossword [By Number]: ", -1, 0);
                MenuFoundations invalidSelection = new MenuFoundations("Invalid Selection!", 9, 0);
                string crosswordsDirectory = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Data",
                    "Crosswords"
                );

                string[] files = Directory.GetFiles(crosswordsDirectory, "*.json");
                selectPrompt.lineNumber = 7 + files.Length;
                if (files.Length == 0)
                {
                    noCwFound.DisplayText();
                    return null;
                }
                availableListHeader.DisplayText();
                for (int i = 0; i < files.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {Path.GetFileNameWithoutExtension(files[i])}");
                }

                int selection;

                while (true)
                {
                    selectPrompt.DisplayText();
                    if (int.TryParse(Console.ReadLine(), out selection) &&
                        selection > 0 &&
                        selection <= files.Length)
                    {
                        break;
                    }

                    invalidSelection.DisplayText();
                }

                string json = File.ReadAllText(files[selection - 1]);

                CreateCrossword crossword =
                    SysJson.JsonSerializer.Deserialize<CreateCrossword>(
                        json,
                        new SysJson.JsonSerializerOptions
                        {
                            IncludeFields = true
                        });
                return crossword;
            }
            public static void handleCreateNew(ref LocalPlayerData user)
            {
                MenuFoundations askRows = new MenuFoundations("How many rows would you like? 5-10", 3, 0);
                MenuFoundations askColumns = new MenuFoundations("How many columns would you like? 5-10", 6, 0);
                MenuFoundations askName = new MenuFoundations("What is the name of this crossword?", 3, 0);
               
                int rowsAnswer = 0;
                int columnsAnswer = 0;
                string nameAnswer;

                bool validInput = false;
                do
                {
                    try
                    {
                        MenuFoundations.FullClear();
                        askRows.DisplayText();
                        rowsAnswer = int.Parse(Console.ReadLine());
                        askColumns.DisplayText();
                        columnsAnswer = int.Parse(Console.ReadLine());
                        if (columnsAnswer > 4 && columnsAnswer < 11 && rowsAnswer > 4 && rowsAnswer < 11)
                        {
                            validInput = true;
                        }
                        else
                        {
                            Console.SetCursorPosition(0, 9); Console.WriteLine("Invalid input for row or column");
                            Thread.Sleep(1000);
                        }

                    }
                    catch { validInput = false; Console.SetCursorPosition(0, 9); Console.WriteLine("Invalid input for row or column"); Thread.Sleep(1000); }
                }
                while (validInput == false);
                MenuFoundations.FullClear();
                askName.DisplayText();
                nameAnswer = Console.ReadLine();
                CreateCrossword createCrossword = new CreateCrossword(user.createAccountDetailsObject(), nameAnswer, rowsAnswer, columnsAnswer);
                createCrossword.editCrossword(user);
            }
            public void editCrossword(LocalPlayerData user)
            {
                bool creating = true;
                MenuFoundations.FullClear();
                this.grid.createGrid();
                this.grid.nodes[0][0].selected = true;
                this.grid.displayGrid("create instructions", user);
                while (creating)
                {
                    NodeClass selectedNode = this.grid.selectedNode;
                    Console.SetCursorPosition(0, (this.grid.rows * 2) + 5);
                    ConsoleKeyInfo keyPressed = Console.ReadKey(true);

                    switch (keyPressed.Key)
                    {
                        case ConsoleKey.LeftArrow:
                            this.grid.setSelectedNode(selectedNode.row, selectedNode.column - 1);
                            break;
                        case ConsoleKey.RightArrow:
                            this.grid.setSelectedNode(selectedNode.row, selectedNode.column + 1);
                            break;
                        case ConsoleKey.UpArrow:
                            this.grid.setSelectedNode(selectedNode.row - 1, selectedNode.column);
                            break;
                        case ConsoleKey.DownArrow:
                            this.grid.setSelectedNode(selectedNode.row + 1, selectedNode.column);
                            break;
                        case ConsoleKey.Escape:
                            this.grid.selectedNode.selected = false;
                            string filePath = Path.Combine(
                            Directory.GetCurrentDirectory(), "Data", "Crosswords", $"{this.Name}.Json");

                            if (!File.Exists(filePath))
                            {
                                File.Create(filePath).Close();
                            }

                            string json = SysJson.JsonSerializer.Serialize(this,
                                new SysJson.JsonSerializerOptions
                                {
                                    IncludeFields = true,
                                    WriteIndented = true
                                }
                            );

                            File.WriteAllText(filePath, json);
                            creating = false;
                            Console.WriteLine("Crossword Published! Press Any Key to continue.");
                            Console.ReadKey(true);
                            return;
                        case ConsoleKey.Enter:
                            MenuFoundations downOrAcross = new MenuFoundations("Would you like to enter a word Down [D], or Across [A]?", (this.grid.rows * 2) + 7, 0);
                            MenuFoundations escToExit = new MenuFoundations("(Press ESC to exit this menu)", (this.grid.rows * 2) + 8, 0);
                            MenuFoundations invalidKey = new MenuFoundations("Invalid Key! returning to selection.", (this.grid.rows * 2) + 9, 0);
                            MenuFoundations exiting = new MenuFoundations("Returning to selection...", (this.grid.rows * 2) + 9, 0);
                            MenuFoundations deleteWordOrOppositeSide = new MenuFoundations("Would you like to Delete this word [D] or add a word in the opposite direction from here [A]", (this.grid.rows * 2) + 7, 0);
                            MenuFoundations selectBothPopup = new MenuFoundations("Words cannot be deleted from this selection. press any key to go back", (this.grid.rows * 2) + 7, 0);
                            MenuFoundations deleteDownOrAcross = new MenuFoundations("Down [D] or Across [A]?", (this.grid.rows * 2) + 8, 0);

                            if (this.grid.selectedNode.downOrAcross == "Both") // not possible to add a word, word is already there.
                            {
                                selectBothPopup.DisplayText();
                                ConsoleKeyInfo key = Console.ReadKey(true);
                                selectBothPopup.clearText();
                                break;
                            }
                            else if (this.grid.selectedNode.partOfWord)
                            {
                                deleteWordOrOppositeSide.DisplayText();
                                ConsoleKeyInfo input = Console.ReadKey(true);
                                deleteWordOrOppositeSide.clearText();
                                switch (input.Key)
                                {
                                    case ConsoleKey.A:
                                        if (selectedNode.downOrAcross == "Down")
                                        {
                                            this.grid.addWord(selectedNode.row, selectedNode.column, "Across");
                                        }
                                        else
                                        {
                                            this.grid.addWord(selectedNode.row, selectedNode.column, "Down");
                                        }
                                        this.WordData.Add(new List<string> { selectedNode.row.ToString(), selectedNode.column.ToString(), selectedNode.downOrAcross, selectedNode.wordBelongsTo });
                                        this.Words += 1;
                                        break;
                                    case ConsoleKey.D:
                                        if (selectedNode.downOrAcross == "Across")
                                        {
                                            int columnToPass = this.grid.selectedNode.column - this.grid.selectedNode.positionInWord;
                                            this.grid.deleteWord(this.grid.selectedNode.row, columnToPass, "Across");
                                        }
                                        else
                                        {
                                            int rowToPass = this.grid.selectedNode.row - this.grid.selectedNode.positionInWord;
                                            this.grid.deleteWord(rowToPass, this.grid.selectedNode.column, "Down");
                                        }
                                        break;
                                    default:

                                        invalidKey.DisplayText();
                                        Thread.Sleep(750);
                                        invalidKey.clearText();
                                        break;
                                }
                                break;
                            }
                            downOrAcross.DisplayText();
                            escToExit.DisplayText();
                            Console.SetCursorPosition(0, (this.grid.rows * 2) + 5);
                            ConsoleKeyInfo keyInput = Console.ReadKey(true);
                            downOrAcross.clearText();
                            escToExit.clearText();
                            switch (keyInput.Key)
                            {
                                case ConsoleKey.A:
                                    this.grid.addWord(selectedNode.row, selectedNode.column, "Across");
                                    this.WordData.Add(new List<string> { selectedNode.row.ToString(), selectedNode.column.ToString(), selectedNode.downOrAcross, selectedNode.wordBelongsTo, selectedNode.wordHint });
                                    this.Words += 1;
                                    break;
                                case ConsoleKey.D:
                                    this.grid.addWord(selectedNode.row, selectedNode.column, "Down");
                                    this.WordData.Add(new List<string> { selectedNode.row.ToString(), selectedNode.column.ToString(), selectedNode.downOrAcross, selectedNode.wordBelongsTo, selectedNode.wordHint });
                                    this.Words += 1;
                                    break;
                                case ConsoleKey.Escape:
                                    exiting.DisplayText();
                                    Thread.Sleep(750);
                                    exiting.clearText();
                                    break;
                                default:
                                    invalidKey.DisplayText();
                                    Thread.Sleep(750);
                                    invalidKey.clearText();                                    
                                    break;
                            }
                            break;
                    }
                    this.grid.refreshGrid("create instructions", user);
                }
            }
        }
    }
}
