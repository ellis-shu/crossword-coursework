// Developed in Visual Studio 2022

/* TODO order
 * start settings tab and figure out what settings to allow users
 * saving settings to AccountData.Json
 * design the crossword displaying
 * design the crossword creating
 * design the crossword playing
 * 
 */

using System;
using System.Collections.Generic;
using System.Threading;
using static crossword_coursework.AccountHandler;
using static crossword_coursework.CrosswordHandler;
using static crossword_coursework.MenuFoundationsClass;
using static crossword_coursework.SettingsHandler;
using static crossword_coursework.CreateHandler;

namespace crossword_coursework
{
    internal class MainMenuHandler
    {

        public class MainMenu : MenuFoundations
        {
            // Attributes
            public bool selectable; // display/hide tabs based on user 
            private bool hasChildren;
            public bool selected = false;
            public bool active;
            public MainMenu parent;
            public List<MainMenu> children;
            public string redirect; // master redirector

            // Constructor
            public MainMenu(string text, double xIndex, bool hasChildren, int lineNumber, bool active, MainMenu parent, bool selectable) : base(text, lineNumber, xIndex)
            {
                {
                    this.hasChildren = hasChildren;
                    this.active = active;
                    this.parent = parent;
                    this.selectable = selectable;
                    if (this.hasChildren) // tab
                    {
                        this.children = new List<MainMenu>();
                    }
                    if (this.parent != null) // child
                    {
                        this.parent.children.Add(this);
                    }
                }
            }
            // Methods
            public void DisplayChildrenText() // dropdown
            {
                double xPosition = 0.01 + (this.parent.xIndex / 10);
                Console.SetCursorPosition((int)(Console.WindowWidth * xPosition), this.lineNumber);
                if (this.selectable == false) // not selectable indicator
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }
                Console.WriteLine(this.getText());
                Console.ForegroundColor = ConsoleColor.White;
            }

            public void DisplayChildren() // loops displaychildrentext for all children
            {
                foreach (MainMenu child in this.children)
                {
                    child.DisplayChildrenText();
                }
            }
            public void DisplayMenu() // displays all tabs
            {
                if (this.active) // checks if master
                {
                    foreach (var child in this.children)
                    {
                        if (!child.selectable) // not selectable indicator
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                        }
                        child.DisplayText();
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
            }

            public void LoggedInAccessibility(LocalPlayerData user)
            {
                if (user.loggedInCheck() == true)
                {
                    this.children[1].selectable = true; // playtab
                    this.children[3].selectable = true; // settingstab
                    this.children[0].children[2].selectable = true; // logout
                    this.children[0].children[0].selectable = false; // login


                    if (user.isAdmin() == "admin")
                    {
                        this.children[2].selectable = true; // createtab
                        this.children[3].children[1].selectable = true; // admin settings
                    }

                    return;
                }
                // if the user is not logged in
                this.children[1].selectable = false;
                this.children[3].selectable = false;
                this.children[0].children[2].selectable = false;
                this.children[0].children[0].selectable = true;
                this.children[2].selectable = false;
                this.children[3].children[1].selectable = false;

            }
            public void SelectFunction(int tabNumber)
            {
                if (!this.selectable) // accessibility check
                {
                    Console.SetCursorPosition(0, 8);
                    if (this.getText() == " Play [P]" || this.getText() == "Settings [S]" || this.getText() == "Log Out [3]")
                    {
                        Console.WriteLine("You must be logged in to access this option.");
                    }
                    else if (this.getText() == "Log In [1]")
                    {
                        Console.WriteLine("You are already logged in!");
                    }
                    else
                    {
                        Console.WriteLine("You do not have access to this option. Perhaps you are not an admin?");
                    }
                    Thread.Sleep(1250);
                    Console.SetCursorPosition(0, 8);
                    Console.Write("                                                                                                    ");
                    return;
                }

                if (this.hasChildren && tabNumber == -1) // tab object
                {

                    if (!this.selected) // if the tab is not already selected
                    {
                        foreach (var child in this.parent.children)
                        {
                            if (child.selected == true) // checks if any other tab is selected
                            {
                                Console.SetCursorPosition(0, 8);
                                Console.WriteLine("Selection Invalid! Cannot select 2 tabs at once."); // cannot select 2 tabs at once
                                Thread.Sleep(500);
                                Console.SetCursorPosition(0, 8);
                                Console.Write("                                                                     ");
                                return;
                            }
                        }
                        Console.ForegroundColor = ConsoleColor.Blue; // highlight tab indicate selected
                        this.DisplayText();
                        Console.ForegroundColor = ConsoleColor.White; // children should not be highlighted
                        this.DisplayChildren();
                        this.selected = true;
                        return;
                    }
                    // runs if the tab is already selected (closes the dropdown by resetting menu)
                    MenuFoundations.FullClear();
                    this.parent.DisplayMenu();
                    this.selected = false;
                }

                if (this.active) // master node
                {
                    foreach (var child in this.children) // checks if there is a selected tab
                    {
                        if (child.selected)
                        {
                            if (child.children.Count < tabNumber)
                            {
                                Console.SetCursorPosition(0, 8);
                                Console.WriteLine("Selection Invalid!");
                                Thread.Sleep(500);
                                Console.SetCursorPosition(0, 8);
                                Console.Write("                  ");
                                return;
                            }
                            child.children[tabNumber - 1].SelectFunction(tabNumber); // -1 due to zero index (option 3 in an array is stored in index 2)
                            return;
                        }

                    }
                    Console.SetCursorPosition(0, 8);
                    Console.WriteLine("Selection Invalid! No tab is currently selected."); // no tab is selected so no number can be selected
                    Thread.Sleep(500);
                    Console.SetCursorPosition(0, 8);
                    Console.Write("                                                                       ");
                }

                if (!this.hasChildren)
                {
                    switch (this.getText()) // checks the text to see which option was selected
                    {
                        case "Log In [1]":
                            MenuFoundations.FullClear();
                            this.parent.parent.active = false;
                            this.parent.parent.redirect = "accounthandler";
                            this.parent.selected = false;
                            break;

                        case "Sign Up [2]":
                            MenuFoundations.FullClear();
                            this.parent.parent.active = false;
                            this.parent.parent.redirect = "accounthandler";
                            this.parent.selected = false;
                            break;

                        case "Log Out [3]":
                            MenuFoundations.FullClear();
                            this.parent.parent.active = false;
                            this.parent.parent.redirect = "accounthandler";
                            this.parent.selected = false;
                            break;

                        case "Account Settings [1]":
                            this.parent.parent.active = false;
                            this.parent.parent.redirect = "settingshandler";
                            this.parent.selected = false;
                            break;

                        case " Play Crossword [1]":
                            this.parent.parent.active = false;
                            this.parent.parent.redirect = "playhandler";
                            this.parent.selected = false;
                            break;

                        case "New Crossword [1]":
                            this.parent.parent.active = false;
                            this.parent.parent.redirect = "createhandler";
                            this.parent.selected = false;
                            break;

                        case "Set Player Admin [2]":
                            this.parent.parent.active = false;
                            this.parent.parent.redirect = "giveadminhandler";
                            this.parent.selected = false;
                            break;

                        case "xLog In [2]":
                            break;

                        case "cLog In [3]":
                            break;
                    }

                }
            }
        }
        static void Main(string[] args)
        {
            LocalPlayerData user = new LocalPlayerData("-1", 0, 0, 0, false, false, false);
            // Menu node objects
            MainMenu mainMenuMaster = new MainMenu("", -1, true, -1, true, null, true);
            MainMenu accountTab = new MainMenu("Account [A]", 0, true, 3, false, mainMenuMaster, true);
            MainMenu playTab = new MainMenu(" Play [P]", 1, true, 3, false, mainMenuMaster, false);
            MainMenu createTab = new MainMenu("Create [C]", 2, true, 3, false, mainMenuMaster, false);
            MainMenu settingsTab = new MainMenu("Settings [S]", 3, true, 3, false, mainMenuMaster, false);
            MainMenu quitTab = new MainMenu("Quit [Q]", 4.25, false, 3, false, mainMenuMaster, true);

            // menu tab children

            // account
            MainMenu logIn = new MainMenu("Log In [1]", 0, false, 4, false, accountTab, true);
            MainMenu signUp = new MainMenu("Sign Up [2]", 0, false, 5, false, accountTab, true);
            MainMenu LogOut = new MainMenu("Log Out [3]", 0, false, 6, false, accountTab, false);

            // play
            MainMenu demo = new MainMenu(" Play Crossword [1]", 0, false, 4, false, playTab, true);

            // create
            MainMenu createNewCrossword = new MainMenu("New Crossword [1]", 0, false, 4, false, createTab, true);


            // settings
            MainMenu accountSettings = new MainMenu("Account Settings [1]", 0, false, 4, false, settingsTab, true);
            MainMenu adminSettings = new MainMenu("Set Player Admin [2]", 0, false, 5, false, settingsTab, false);
            // other variables init
            char selectionFirst = '1';
            bool playing = true;

            // main code
            while (playing)
            // here have accessibility function run to allow/deny access to specific tabs and options
            // depending on user data
            {
                Console.Clear(); // when returning to menu
                Console.SetCursorPosition((int)((Console.WindowWidth - "Crossword Game".Length) * 0.5), 0);
                Console.WriteLine("Crossword Game");
                mainMenuMaster.DisplayMenu();

                while (mainMenuMaster.active)
                {
                    Console.SetCursorPosition(0, 7); // select option setup
                    Console.WriteLine("\nSelect option: ");
                    string selection = Console.ReadLine();
                    Console.SetCursorPosition(0, 9);
                    Console.Write(new string(' ', Console.WindowWidth));
                    if (selection != "") // if there is a selection
                    {
                        selectionFirst = char.ToUpper(selection[0]); // prevent capital sensitive input requirement

                        switch (selectionFirst)
                        {
                            // TABS
                            case 'A':
                                accountTab.SelectFunction(-1);
                                break;

                            case 'P':
                                playTab.SelectFunction(-1);
                                break;

                            case 'C':
                                createTab.SelectFunction(-1);
                                break;

                            case 'S':
                                settingsTab.SelectFunction(-1);
                                break;

                            case 'Q':
                                playing = false;
                                MenuFoundations.FullClear();
                                mainMenuMaster.active = false;
                                mainMenuMaster.redirect = "quit";
                                Console.WriteLine("Bye!");
                                break;

                            // CHILDREN
                            case '1':
                                mainMenuMaster.SelectFunction(1);
                                break;
                            case '2':
                                mainMenuMaster.SelectFunction(2);
                                break;
                            case '3':
                                mainMenuMaster.SelectFunction(3);
                                break;


                            default:
                                Console.SetCursorPosition(0, 8);
                                Console.WriteLine("Selection Invalid!");
                                Thread.Sleep(500);
                                Console.SetCursorPosition(0, 8);
                                Console.Write("                  ");
                                break;

                        }
                    }

                }
                MenuFoundations.FullClear();

                switch (mainMenuMaster.redirect) // redirects code to correct file according to user input
                {
                    case "quit":
                        AccountDetails.saveUserData(user);
                        Console.WriteLine("Data Saved if you were signed in.");
                        break;

                    case "accounthandler":
                        LogInMenu accountMaster = new LogInMenu(int.Parse(selectionFirst.ToString()), "", -1, -1);
                        accountMaster.handleUser(ref user);
                        mainMenuMaster.LoggedInAccessibility(user);
                        break;

                    case "giveadminhandler":
                        SettingsClass giveAdminMaster = new SettingsClass(user);
                        bool worked = giveAdminMaster.giveAdmin();
                        if (worked)
                        {
                            Console.WriteLine("Player was given Admin.");
                        }
                        else
                        {
                            Console.WriteLine("Player was not givenAdmin.");
                        }
                        Thread.Sleep(1000);
                        break;

                    case "settingshandler":
                        SettingsClass settingsMaster = new SettingsClass(user);
                        settingsMaster.accountSettings(ref user);
                        break;

                    case "playhandler":
                        CreateCrossword toPlay = CreateCrossword.selectCrossword();
                        MenuFoundations.FullClear();
                        bool win = toPlay.grid.playCrossword(toPlay, user);
                        if (win)
                        {
                            MenuFoundations.FullClear();
                            Console.SetCursorPosition((int)((Console.WindowWidth - "You completed the crossword!".Length) / 2), Console.WindowHeight / 2);
                            Console.WriteLine("You completed the crossword!");
                            Thread.Sleep(1000);
                            user.completedCrosswords += 1;
                            AccountDetails.saveUserData(user);
                        }
                        break;

                    case "createhandler":
                        switch (selectionFirst)
                        {
                            case '1':
                                CreateCrossword.handleCreateNew(ref user);
                                break;
                        }
                        break;


            }
            mainMenuMaster.active = true;
        }

    }
}
}
