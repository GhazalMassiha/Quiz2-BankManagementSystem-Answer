using Quiz2_Issue1.ApplicationServices.ServiceExceptions;
using Quiz2_Issue1.ApplicationServices.Services;
using Quiz2_Issue1.Domain.Entities;
using Quiz2_Issue1.Infrastructures.Repositories;
using Quiz2_Issue1.Interfaces.RepositoryContracts;


ICardRepository cardRepo = new EFCardRepository();
ITransactionRepository txRepo = new EFTransactionRepository();
var authenticationService = new AuthenticationService();   
var cardService = new CardService();

string LoggedInCard = null;

while (true)
{
    Console.Clear();
    string title = @"
 
  _                _         __  __                  
 | |    ___   __ _(_)_ __   |  \/  | ___ _ __  _   _ 
 | |   / _ \ / _` | | '_ \  | |\/| |/ _ \ '_ \| | | |
 | |__| (_) | (_| | | | | | | |  | |  __/ | | | |_| |
 |_____\___/ \__, |_|_| |_| |_|  |_|\___|_| |_|\__,_|
             |___/                                   
                                                 
 ";
    Console.WriteLine(title);
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.ResetColor();
    Console.WriteLine("________________________________________________");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("1.Login");
    Console.WriteLine("0.Exit");
    Console.ResetColor();
    Console.WriteLine("________________________________________________");
    Console.WriteLine();

    string input = Console.ReadLine()!;
    switch (input)
    {
        case "1":
            Console.Write("Card Number: ");
            string cardNum = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            try
            {
                Card card = authenticationService.Login(cardNum, password);
                LoggedInCard = card.CardNumber;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nLogin successful.");
                Console.ResetColor();
                Console.ReadKey();
                UserMenu();
            }
            catch (InvalidCardNumberException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
            catch (InvalidCardNumberLength ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
            catch (InvalidPasswordException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
            catch (CardNotActiveException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.ResetColor();
            }
            Console.ReadKey();
            break;

        case "0":
            Console.WriteLine("\nLogging out...");
            Console.ReadKey();
            return;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Input. Please Enter 0 or 1");
            Console.ResetColor();
            Console.ReadKey();
            break;
    }
}


void UserMenu()
{
    while (true)
    {
        Console.Clear();
        string title = @"
 
  __  __       _         __  __                   
 |  \/  | __ _(_)_ __   |  \/  | ___ _ __  _   _ 
 | |\/| |/ _` | | '_ \  | |\/| |/ _ \ '_ \| | | |
 | |  | | (_| | | | | | | |  | |  __/ | | | |_| |
 |_|  |_|\__,_|_|_| |_| |_|  |_|\___|_| |_|\__,_|
";
        Console.WriteLine(title);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.ResetColor();
        Console.WriteLine("________________________________________________");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("1. Card-To-Card");
        Console.WriteLine("2. View Transaction History");
        Console.WriteLine("3. Change Password");
        Console.WriteLine("0. Logout");
        Console.ResetColor();
        Console.WriteLine("________________________________________________");
        Console.WriteLine();

        string input = Console.ReadLine();
        switch (input)
        {
            case "1":
                Console.Write("Destination Card Number: ");
                string destCardNum = Console.ReadLine();
                Console.Write("\nAmount: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    try
                    {
                        var destHN = cardService.GetCardHolderName(destCardNum);
                        Console.WriteLine($"\nDestination Card Number Holder's Name : {destHN} \nContinue? (Y/N)");
                        string answer = Console.ReadLine()!;
                        if (answer == "Y" || answer == "y")
                        {
                            cardService.Transfer(LoggedInCard, destCardNum, amount);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nTransfer successful.");
                            Console.ResetColor();
                        }
                        if (answer == "N" || answer == "n")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nTransfer Process Stopped.Going Back To Main Menu...");
                            Console.ResetColor();
                            Console.ReadKey();
                            break;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid Input. Transfer Failed. Going Back To Main Menu...");
                            Console.ResetColor();
                            Console.ReadKey();
                            break;
                        }
                    }
                    catch (InvalidCardNumberException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    catch (InvalidCardNumberLength ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    catch (CardNotActiveException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    catch (InvalidAmountException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    catch (TransferToSameAccountException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    catch (InsufficientBalanceException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    catch (DailyTransferLimitException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    catch (RollBackException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                    }
                    finally
                    {
                        Console.ResetColor();
                    }
                }
                Console.ReadKey();
                break;

            case "2":
                try
                {
                    cardService.PrintTransactionsForCard(LoggedInCard);
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                Console.ReadKey();
                break;

            case "3":
                try
                {
                    Console.Write("Enter Old Password :");
                    string oldPass = Console.ReadLine()!;
                    Console.Write("Enter New Password:");
                    string newPass = Console.ReadLine()!;

                    cardService.ChangePassword(LoggedInCard, oldPass, newPass);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nPassword Changed Successfully.");
                    Console.ResetColor();
                }
                catch (InvalidPasswordException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                }
                catch (NewPasswordException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.ResetColor();
                }
                Console.ReadKey();
                break;

            case "0":
                Console.WriteLine("\nLogging out...");
                return;

            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid Input. Please Enter 0, 1, or 2");
                Console.ResetColor();
                Console.ReadKey();
                break;
        }
    }
}