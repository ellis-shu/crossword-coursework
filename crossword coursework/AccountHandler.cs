using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SysJson = System.Text.Json;

using static crossword_coursework.MenuFoundationsClass;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

/* TODO
 * check if logged in to an admin account to sign up as admin
 * figure out how to do directory for appropriate deserialization
 */
namespace crossword_coursework
{
    internal class AccountHandler
    {
        public class AccountDetails // UserData.json equivalent class
        {
            // Attributes
            public string Username { get; set; }
            public int Hashword { get; set; }
            public int AccessLevel { get; set; }
            public int CompletedCrosswords { get; set; }
            public bool Hints { get; set; }
            public bool AutoCheck { get; set; }
            

            // Constructor
            public AccountDetails(string username, int hashword, int accesslevel, bool hints, bool autoCheck)
            {
                Username = username;
                Hashword = hashword;
                AccessLevel = accesslevel;
                Hints = hints;
                AutoCheck = autoCheck;
            }

            // Methods

            public static bool giveAdmin(string username)
            {
                bool worked = false;
                string UserDataJsonStr;
                List<AccountDetails> existingAccounts;
                try
                {
                    using (StreamReader reader = new StreamReader(Directory.GetCurrentDirectory() + @"\Data\AccountData.json"))
                    {
                        UserDataJsonStr = reader.ReadToEnd();
                        existingAccounts = SysJson.JsonSerializer.Deserialize<List<AccountDetails>>(UserDataJsonStr);

                        foreach (AccountDetails account in existingAccounts)
                        {
                            if (account.Username.ToLower() == username.ToLower()) { account.AccessLevel = 2; worked = true; }
                        }
                    }
                    string accountFile = Directory.GetCurrentDirectory() + @"\Data\AccountData.json";
                    string toWriteContents = SysJson.JsonSerializer.Serialize(existingAccounts);
                    File.WriteAllText(accountFile, toWriteContents);
                    return worked;
                }
                catch { Console.WriteLine("An Error Occurred..."); Thread.Sleep(750); return false; }
            }

            public bool checkUserValue(string toCompare, string valueToCheck)
            {
                List<AccountDetails> existingAccounts;
                string UserDataJsonStr;
                try
                {
                    using (StreamReader reader = new StreamReader(Directory.GetCurrentDirectory() + @"\Data\AccountData.json"))
                    {
                        UserDataJsonStr = reader.ReadToEnd();
                        existingAccounts = SysJson.JsonSerializer.Deserialize<List<AccountDetails>>(UserDataJsonStr);

                        switch (toCompare)
                        {
                            case "Username":
                                {
                                    foreach (AccountDetails account in existingAccounts)
                                    {
                                        if (account.Username.ToLower() == valueToCheck.ToLower()) { return true; }

                                    }

                                    return false;
                                }


                            default:
                                {
                                    foreach (AccountDetails account in existingAccounts)
                                    {
                                        if (account.Username.ToLower() == this.Username)
                                        {
                                            switch (toCompare)
                                            {
                                                case "Hashword":
                                                    {

                                                        if (account.Hashword == int.Parse(valueToCheck)) { return true; }
                                                        break;
                                                    }
                                                case "AccessLevel":
                                                    {
                                                        if (account.AccessLevel == int.Parse(valueToCheck)) { return true; }
                                                        break;
                                                    }
                                                case "AdminCheck":
                                                    {
                                                        if (account.AccessLevel == 2) { return true; }
                                                        break;
                                                    }
                                                case "Hints":
                                                    {
                                                        if (account.Hints == bool.Parse(valueToCheck)) { return true; }
                                                        break;
                                                    }
                                                case "AutoCheck":
                                                    {
                                                        if (account.AutoCheck == bool.Parse(valueToCheck)) { return true; }
                                                        break;
                                                    }
                                                case "AppendValues":
                                                    {
                                                        this.CompletedCrosswords = account.CompletedCrosswords;
                                                        this.Hints = account.Hints;
                                                        this.AutoCheck = account.AutoCheck;
                                                        return true;
                                                    }
                                            }
                                            return false;
                                        }
                                    }
                                    return false;
                                }
                        }
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex); }
                return false;
            }

            public static void saveUserData(LocalPlayerData user)
            {
                string UserDataJsonStr;
                List<AccountDetails> existingAccounts;
                try
                {
                    using (StreamReader reader = new StreamReader(Directory.GetCurrentDirectory() + @"\Data\AccountData.json"))
                    {
                        UserDataJsonStr = reader.ReadToEnd();
                        existingAccounts = SysJson.JsonSerializer.Deserialize<List<AccountDetails>>(UserDataJsonStr);
                        foreach (AccountDetails account in existingAccounts)
                        {
                            if (account.Username.ToLower() == user.username.ToLower())
                            {
                                account.Hints = user.hints;
                                account.AutoCheck = user.autoCheck;
                                account.CompletedCrosswords = user.completedCrosswords;
                            }

                        }
                    }
                }
                catch (Exception exception) { Console.WriteLine(exception); return; }
                string accountFile = Directory.GetCurrentDirectory() + @"\Data\AccountData.json";
                string toWriteContents = SysJson.JsonSerializer.Serialize(existingAccounts);
                File.WriteAllText(accountFile, toWriteContents);
            }
        }
        public class LocalPlayerData // admin password is "test"
        {
            // Attributes
            public string username;
            public int hashword;
            private bool loggedIn;
            private int accessLevel; // 0 - not logged in, 1 - user, 2 - admin
            public int completedCrosswords;
            public bool hints = false;
            public bool autoCheck = false;

            // Constructor
            public LocalPlayerData(string username, int hashword, int accessLevel, int completedCrosswords, bool loggedIn, bool hints, bool autoCheck)
            {
                this.username = username;
                this.hashword = hashword;
                this.loggedIn = loggedIn;
                this.accessLevel = accessLevel;
                this.hints = hints;
                this.autoCheck = autoCheck;
                this.completedCrosswords = completedCrosswords;
            }

            // methods

            public AccountDetails createAccountDetailsObject()
            {
                AccountDetails returnDetails = new AccountDetails(this.username, this.hashword, this.accessLevel, this.hints, this.autoCheck);
                return returnDetails;
            }
            public int getAccessLevel() { return accessLevel; }

            public void setAccessLevel(int num) { this.accessLevel = num; }

            public bool loggedInCheck() { return loggedIn; }
            public void logOut()
            {
                this.loggedIn = false;
                this.accessLevel = 0;
            }
            public void logIn(string username, int accessLevel, int completedCrosswords, bool hints, bool autoCheck)
            {
                this.username = username;
                this.loggedIn = true;
                this.accessLevel = accessLevel;
                this.autoCheck = autoCheck;
                this.hints = hints;
            }

            public string isAdmin()
            {
                if (this.accessLevel == 2)
                {
                    return "admin";
                }
                return "user";
            }
        }

        public class LogInMenu : MenuFoundations
        {
            // Attributes
            public int menuType; // 1 - login, 2 - signup, 3 - logout
            public bool active;

            // Constructor
            public LogInMenu(int menuType, string text, int lineNumber, double xIndex) : base(text, lineNumber, xIndex)
            {
                this.menuType = menuType; //master attribute
                this.active = false; // master attribute
                if (lineNumber == -1)
                {
                    this.active = true;
                }
            }
            // Methods

            public void inputCredentials(LogInMenu heading, ref string usernameInput, ref int passwordInput, ref char isAdminInput, LogInMenu usernameText, LogInMenu passwordText, LogInMenu isAdmin, LocalPlayerData user)
            {
                heading.DisplayText();
                usernameText.DisplayText();
                passwordText.DisplayText();
                Console.SetCursorPosition((int)(Console.WindowWidth * 0.05), 6);
                usernameInput = Console.ReadLine();
                Console.SetCursorPosition((int)(Console.WindowWidth * 0.05), 9);
                passwordInput = Console.ReadLine().GetHashCode();

                if (heading.getText() == "Sign Up") // case signup tab
                {
                    if (user != null && user.getAccessLevel() == 2) // admin signing up
                    {
                        isAdmin.DisplayText();
                        Console.SetCursorPosition((int)(Console.WindowWidth * 0.05), 12);
                        isAdminInput = Console.ReadLine()[0];
                        if (isAdminInput != '1' && isAdminInput != '2')
                        {
                            Console.SetCursorPosition((int)(Console.WindowWidth * 0.05), 13);
                            Console.WriteLine("Invalid input. Not admin selected.");
                            isAdminInput = '1';
                            Thread.Sleep(1000);
                        }
                    }
                }
                
                return;
            }

            public void handleUser(ref LocalPlayerData user)
            {
                // text displays
                LogInMenu usernameText = new LogInMenu(1, "Username:", 5, 0.25);
                LogInMenu passwordText = new LogInMenu(1, "Password:", 8, 0.25);
                LogInMenu isAdmin = new LogInMenu(1, "Admin Account? (2 for admin, 1 for normal user):", 11, 0.25);
                LogInMenu userAlreadyTaken = new LogInMenu(1, "User Already Taken! did you mean to log in?", 3, 0.25);
                LogInMenu userAlreadyExists = new LogInMenu(1, "User does not Exist! did you mean to sign up?", 3, 0.25); // add ask to take to signup instead
                LogInMenu invalidCredentials = new LogInMenu(1, "Username Or Password is Incorrect", 3, 0.25);
                LogInMenu tryAgain = new LogInMenu(1, "Would you like to try again?", 3, 0.25);
                LogInMenu yesOrNo = new LogInMenu(1, "[Y] Yes    [N] No", 4, 0.3);

                // variables
                string usernameInput = "";
                int passwordInput = -1;
                char isAdminInput = '1';
                bool userMatches = false;
                bool passwordMatches = false;
                bool isLogInAdmin = false;
                bool exitMenu = false; // used for switching login to signup and vice versa

                while (exitMenu == false)
                {
                    switch (this.menuType)
                    {

                        case 1: // login

                            // heading
                            LogInMenu loginHeader = new LogInMenu(1, "Log in", 3, 0);
                            while (userMatches == false || passwordMatches == false)
                            {
                                MenuFoundations.FullClear(); // clear console (only needed for reiterations)
                                userMatches = false; passwordMatches = false;
                                this.inputCredentials(loginHeader, ref usernameInput, ref passwordInput, ref isAdminInput, usernameText, passwordText, null, null);
                                AccountDetails logInCredentials = new AccountDetails(usernameInput, passwordInput, -1, false, false);
                                userMatches = logInCredentials.checkUserValue("Username", logInCredentials.Username);
                                passwordMatches = logInCredentials.checkUserValue("Hashword", logInCredentials.Hashword.ToString());
                                if (userMatches == false || passwordMatches == false)
                                {
                                    Console.WriteLine("\nUsername Or Password is Incorrect.");
                                    Thread.Sleep(1500);
                                    MenuFoundations.FullClear();
                                    tryAgain.DisplayText();
                                    yesOrNo.DisplayText();
                                    char continueKey = char.ToUpper(Console.ReadLine()[0]);
                                    if (continueKey == 'N')
                                    {
                                        return;
                                    }
                                }
                                else
                                {
                                    logInCredentials.checkUserValue("AppendValues", "");
                                    user = new LocalPlayerData(logInCredentials.Username, logInCredentials.Hashword, logInCredentials.AccessLevel, logInCredentials.CompletedCrosswords, true, logInCredentials.Hints, logInCredentials.AutoCheck);
                                }
                                isLogInAdmin = logInCredentials.checkUserValue("AdminCheck", logInCredentials.AccessLevel.ToString());
                                if (isLogInAdmin)
                                {
                                    user.setAccessLevel(2);
                                }
                            }
                            Console.WriteLine("\nYou are now logged in as " + user.username + ", with the access level of " + user.isAdmin());
                            Thread.Sleep(2000);
                            return;

                        case 2: // signup
                            // heading
                            LogInMenu signupHeader = new LogInMenu(2, "Sign Up", 3, 0);
                            userMatches = true; 
                            while (userMatches == true)
                            {
                                MenuFoundations.FullClear(); // clear console (only needed for reiterations)

                                this.inputCredentials(signupHeader, ref usernameInput, ref passwordInput, ref isAdminInput, usernameText, passwordText, isAdmin, user);
                                AccountDetails signUpCredentials = new AccountDetails(usernameInput, passwordInput, int.Parse(isAdminInput.ToString()), false, false); // run if successful
                                userMatches = signUpCredentials.checkUserValue("Username", signUpCredentials.Username);

                                if ((userMatches == true) && user.loggedInCheck() == false) // wont login when on signup page
                                {
                                    signUpCredentials = null;
                                    MenuFoundations.FullClear();
                                    userAlreadyTaken.DisplayText();
                                    yesOrNo.DisplayText();
                                    bool skipTryAgainText = false;
                                    char continueKey = char.ToUpper(Console.ReadLine()[0]);
                                    if (continueKey == 'Y')
                                    {
                                        this.menuType = 1;
                                        skipTryAgainText = true;
                                        userMatches = false; // for exitCase

                                    }
                                    if (!skipTryAgainText) // Asks try again
                                    {
                                        MenuFoundations.FullClear();
                                        tryAgain.DisplayText();
                                        yesOrNo.DisplayText();
                                        continueKey = char.ToUpper(Console.ReadLine()[0]);
                                        if (continueKey == 'N')
                                        {
                                            return;
                                        }
                                    }
                                }
                                if (user.loggedInCheck() == true && userMatches == true) // prevents login access when already logged in
                                {
                                    char tryAgainKey;
                                    MenuFoundations.FullClear();
                                    tryAgain.DisplayText();
                                    yesOrNo.DisplayText();
                                    tryAgainKey = char.ToUpper(Console.ReadLine()[0]);
                                    if (tryAgainKey == 'N')
                                    {
                                        return;
                                    }
                                }
                                if (userMatches == false)
                                {
                                    string accountFile = Directory.GetCurrentDirectory() + @"\Data\AccountData.json";
                                    string currentFileContents = File.ReadAllText(accountFile); // comes before streamwriter as file in use otherwise
                                    StreamWriter writer = new StreamWriter(accountFile);
                                    string toWriteContents = currentFileContents.Insert(currentFileContents.Length-1, ",\n" + SysJson.JsonSerializer.Serialize(signUpCredentials)); // somehow works, dont mess with accountdata.json
                                    writer.Write(toWriteContents); 
                                    writer.Close();
                                    bool loggedIn = user.loggedInCheck();
                                    if (loggedIn)
                                    {
                                        Console.WriteLine("\nAccount registered!");
                                        Thread.Sleep(1000);
                                    }
                                    else
                                    {
                                        Console.WriteLine("\nAccount Registered, and logged in!"); // complete the log in for this
                                        user.logIn(signUpCredentials.Username, signUpCredentials.AccessLevel, signUpCredentials.CompletedCrosswords, signUpCredentials.Hints, signUpCredentials.AutoCheck);
                                        Thread.Sleep(1000);
                                    }
                                }

                                return;
                            }


                            break;
                        case 3: // logout
                            AccountDetails.saveUserData(user);
                            user.logOut();
                            LogInMenu signedOutText = new LogInMenu(3, "Saved data and Signed Out", 3, 0.25);
                            signedOutText.DisplayText();
                            Thread.Sleep(250);
                            return;
                        default:
                            Console.WriteLine("Invalid menu type.");
                            break;
                    }
                }
            }
        }
    }
}