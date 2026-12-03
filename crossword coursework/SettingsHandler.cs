using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using crossword_coursework;
using SysJson = System.Text.Json;

using MenuFoundations = crossword_coursework.MenuFoundationsClass.MenuFoundations;
using AccountDetails =  crossword_coursework.AccountHandler.AccountDetails;
using LocalPlayerData = crossword_coursework.AccountHandler.LocalPlayerData;
using Microsoft.Win32;
using System.Threading;
using System.Xml.Linq;


namespace crossword_coursework
{
    internal class SettingsHandler
    {
        public class SettingsClass
        {
            // Attributes
            public bool hints { get; set; } = false;
            public bool autoCheck { get; set; } = false;

            // Constructor
            public SettingsClass(LocalPlayerData user) // grab from player data
            {
                this.hints = user.hints;
                this.autoCheck = user.autoCheck;
            }

            // Methods
            public void clearSettings(ref LocalPlayerData playerData) // signing out
            {
                this.hints = false;
                this.autoCheck = false;
            }

            public bool giveAdmin()
            {
                Console.WriteLine("Enter the Username of the Account to Receive Admin.");
                string usernameToReceiveAdmin = Console.ReadLine();
                bool worked = AccountDetails.giveAdmin(usernameToReceiveAdmin);
                return worked;
            }

            public void refreshAccountSettingsMenu(MenuFoundations heading, MenuFoundations hintsSetting, MenuFoundations autoCheckSetting, MenuFoundations exitDescription)
            {
                Console.ForegroundColor = ConsoleColor.White;
                string allowHints = " OFF";
                string autoChecking = " OFF";
                if (this.hints) { allowHints = " ON"; }
                if (this.autoCheck) { autoChecking = " ON"; }
                MenuFoundations.FullClear();
                heading.DisplayText();
                hintsSetting.DisplayText();
                Console.ForegroundColor = ConsoleColor.Red;
                if (this.hints)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                Console.Write(allowHints);
                Console.ForegroundColor = ConsoleColor.White;
                autoCheckSetting.DisplayText();
                Console.ForegroundColor = ConsoleColor.Red;
                if (this.autoCheck)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                Console.Write(autoChecking);
                Console.ForegroundColor = ConsoleColor.White;
                exitDescription.DisplayText();
            }
            public void accountSettings(ref LocalPlayerData playerData)
            {
                bool exitMenu = false;
                while (!exitMenu)
                {
                    MenuFoundations heading = new MenuFoundations("Account Settings", 3, 0);
                    MenuFoundations hintsSetting = new MenuFoundations("Allow Hints [H]   ", 5, 0);
                    MenuFoundations autoCheckSetting = new MenuFoundations("Auto Checking [A]   ", 8, 0);
                    MenuFoundations exitDescription = new MenuFoundations("type [Exit] to Return to the main menu.", 11, 0);
                    this.refreshAccountSettingsMenu(heading, hintsSetting, autoCheckSetting, exitDescription);
                    Console.WriteLine("");
                    string optionToToggle = Console.ReadLine().ToLower();
                    if (optionToToggle == "exit")
                    {
                        AccountDetails.saveUserData(playerData);
                        return;
                    }
                    if (optionToToggle == null)
                    {
                        Console.WriteLine("Invalid input, returning to main menu.");
                        AccountDetails.saveUserData(playerData);
                        return;
                    }

                    optionToToggle = optionToToggle[0].ToString();
                    if (optionToToggle == "h")
                    {
                        if (playerData.hints)
                        {
                            playerData.hints = false;
                            this.hints = false;
                        }
                        else
                        {
                            playerData.hints = true;
                            this.hints = true;
                        }
                    }
                    else if (optionToToggle == "a")
                    {
                        if (playerData.autoCheck)
                        {
                            playerData.autoCheck = false;
                            this.autoCheck = false;
                        }
                        else
                        {
                            playerData.autoCheck = true;
                            this.autoCheck = true;
                        }

                    }
                    else
                    {
                        Console.WriteLine(" Invalid Selection!");
                        Thread.Sleep(2500);
                    }
                }
            }
        }
    }
}
