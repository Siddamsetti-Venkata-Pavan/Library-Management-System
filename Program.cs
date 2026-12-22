bool running= true;

while (running)
{
    showMenu();
    Console.WriteLine("Enter your choice :");
    string? choice = Console.ReadLine();

    if (!int.TryParse(choice, out int choiceNum))
    {
        Console.WriteLine("Please enter a number.");
        continue;
    }

    switch (choice)
    {
        case "1": AddItem(); break;
        case "2": RegisterMember(); break;
        case "3": BorrowItem(); break;
        case "4": ReturnItem(); break;
        case "5": SearchItems(); break;
        case "6": ShowBorrowedItems(); break;
        case "7": GenerateReports(); break;
        case "8": running = false; Console.WriteLine("Exiting the program..."); break;
        default: Console.WriteLine("Please Enter a valid number."); break;
    }
}

void showMenu()
{
        Console.WriteLine();
        Console.WriteLine("===== LIBRARY SYSTEM =====");
        Console.WriteLine("1. Add an item");
        Console.WriteLine("2. Register a member");
        Console.WriteLine("3. Borrow an item");
        Console.WriteLine("4. Return an item");
        Console.WriteLine("5. Search items");
        Console.WriteLine("6. Show borrowed items");
        Console.WriteLine("7. Reports");
        Console.WriteLine("8. Exit");
}



void AddItem()
{
    string? itemName = Console.ReadLine();
    Console.WriteLine($"Added : {itemName}");
}

void RegisterMember(){Console.WriteLine("Registered a member.");}

void BorrowItem(){Console.WriteLine("Borrowed");}

void ReturnItem() { Console.WriteLine("Returned"); }

void SearchItems() { Console.WriteLine("Searched items."); }

void ShowBorrowedItems() { Console.WriteLine("Showing borrowed items."); }

void GenerateReports(){Console.WriteLine("Generating reports...");}