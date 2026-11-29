List<Flashcard> deck = new List<Flashcard>();
bool running = true;

while (running)
{
    ShowMenu();
    string choice = Console.ReadLine() ?? "";

  switch (choice)
  {
     case "1": AddCard(deck); break;
     case "2": ViewCards(deck); break;
     case "3": DeleteCard(deck); break;
     case "4": running = false; break;
     default: Console.WriteLine("Please enter a number from 1 through 4."); break;
 }
}

Console.WriteLine("Goodbye!");

static void ShowMenu()                          
{
    Console.WriteLine();
    Console.WriteLine("=== Flashcard Study Tool ===");
    Console.WriteLine("1. Add a card");
    Console.WriteLine("2. View all cards");
    Console.WriteLine("3. Delete a card");
    Console.WriteLine("4. Quit");
    Console.WriteLine("Choose an option: ");
}

static string PromptNonEmpty(string prompt)             //Both this method and the next work in tandem to ensure the user puts in actual text.
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Trim();
        if (input != "")
        {
            return input;
        }
        Console.WriteLine("Input cannot be empty. Please try again.");
    }
}

static void AddCard(List<Flashcard>deck)     //This method adds a card to the deck.
{
    string term = PromptNonEmpty("Term: ");
    string definition = PromptNonEmpty("Definition: ");
    deck.Add(new Flashcard(term, definition));
    Console.WriteLine("Card added!");
}

static void ViewCards(List<Flashcard>deck)    //This method has a gaurd in term of the If loop and then a for loop to actually display all the cards 1 by 1. 
{
    if (deck.Count == 0)
    {
        Console.WriteLine("No cards in the deck.");
        return;
    }

    for (int i = 0; i < deck.Count; i++)
    {
    Console.WriteLine($"{i + 1}. {deck[i].Term} - {deck[i].Definition}");
    }
}

static void DeleteCard(List<Flashcard>deck)   //This method once again has a guard if statement. Then runs checks to make sure the imputed number is valid. If so, it is removed from the list.
{
    if (deck.Count == 0)
    {
        Console.WriteLine("Nothing to delete.");
        return;
    }
    
    ViewCards(deck);
    Console.Write("Number of the card to delete: ");
    string input = Console.ReadLine() ?? "";

    if (int.TryParse(input, out int number) && number >= 1 && number <= deck.Count)
    {
        Flashcard removed = deck[number - 1];
        deck.RemoveAt(number - 1);
        Console.WriteLine($"Deleted \"{removed.Term}\" from the deck.");
    }
    else
    {
        Console.WriteLine("Invalid number.");
    }
}
