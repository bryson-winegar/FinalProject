string folder = "data";
Directory.CreateDirectory(folder);

string deckName = "deck";
string filePath = GetDeckPath(folder, deckName);
List<Flashcard> deck = LoadDeck(filePath);
Console.WriteLine($"Loaded {deck.Count} card(s) from \"{deckName}\".");
bool running = true;

while (running)
{
    ShowMenu(deckName);
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1": AddCard(deck); SaveDeck(deck, filePath); break;
        case "2": ViewCards(deck); break;
        case "3": DeleteCard(deck); SaveDeck(deck, filePath); break;
        case "4": StartQuiz(deck); SaveDeck(deck, filePath); break;
        case "5": ViewHardestCards(deck); break;
        case "6":
            deckName = ChooseDeck(folder, deckName);
            filePath = GetDeckPath(folder, deckName);
            deck = LoadDeck(filePath);
            Console.WriteLine($"Now using \"{deckName}\" ({deck.Count} card(s)).");
            break;
        case "7": running = false; break;
        default: Console.WriteLine("Please enter a number from 1 to 7."); break;
    }
}

Console.WriteLine("Goodbye!");

static void ShowMenu(string deckName)
{
    Console.WriteLine();
    Console.WriteLine($"=== Flashcard Study Program: {deckName} ===");
    Console.WriteLine("1. Add a card");
    Console.WriteLine("2. View all cards");
    Console.WriteLine("3. Delete a card");
    Console.WriteLine("4. Take a quiz");
    Console.WriteLine("5. View hardest cards");
    Console.WriteLine("6. Switch or create a deck");
    Console.WriteLine("7. Quit");
    Console.Write("Choose an option: ");
}

static string PromptNonEmpty(string prompt)             
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Trim();

        if (input.Contains('|'))
        {
            Console.WriteLine("The | character isn't allowed. Try again.");
            continue;
        }

        if (input != "")
        {
            return input;
        }
        Console.WriteLine("That can't be empty. Try again.");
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

static void SaveDeck(List<Flashcard> deck, string path)    //This is a loop to go through each of the lines in the deck and save them to a file each time a card is added or deleted. 
{
    List<string> lines = new List<string>();

    foreach (Flashcard card in deck)
    {
        lines.Add($"{card.Term}|{card.Definition}|{card.TimesCorrect}|{card.TimesMissed}");
    }

    File.WriteAllLines(path, lines);
}

static List<Flashcard> LoadDeck(string path)              
{
    List<Flashcard> deck = new List<Flashcard>();

    if (!File.Exists(path))
    {
        return deck;   
    }

    string[] lines = File.ReadAllLines(path);    //Returns the files as a string array. Each line is a string in the array.

    foreach (string line in lines)
    {
        string[] parts = line.Split('|');

        if (parts.Length == 4            //Saftey check to make sure the file is formatted correctly and that the correct and missed values are integers.
            && int.TryParse(parts[2], out int correct)
            && int.TryParse(parts[3], out int missed))
        {
            Flashcard card = new Flashcard(parts[0], parts[1]);
            card.TimesCorrect = correct;
            card.TimesMissed = missed;
            deck.Add(card);
        }
    }

    return deck;
}

static void StartQuiz(List<Flashcard> deck)
{
    if (deck.Count == 0)
    {
        Console.WriteLine("No cards in the deck to quiz.");
        return;
    }
    Console.WriteLine($"Starting quiz with {Math.Min(deck.Count, 10)} card(s).");
    (int correct, int total, List<Flashcard> missed) = RunQuiz(deck);
    ShowScore(correct, total);

    if (missed.Count > 0)
    {
        Console.WriteLine();
        Console.WriteLine("Cards to review:");
        foreach (Flashcard card in missed)
        {
            Console.WriteLine($"- {card.Term}: {card.Definition}");
        }
    }
}

static (int correct, int total, List<Flashcard> missed) RunQuiz(List<Flashcard> deck)
{
    List<Flashcard> cards = BuildQuizOrder(deck, 10);

    int correct = 0;
    List<Flashcard> missed = new List<Flashcard>();

    for (int i = 0; i < cards.Count; i++)
    {
        Console.WriteLine();
        Console.WriteLine($"Card {i + 1} of {cards.Count}:");
        Console.WriteLine($"Term: {cards[i].Term}");
        Console.Write("Your answer: ");
        string answer = (Console.ReadLine() ?? "").Trim();

        if (string.Equals(answer, cards[i].Definition, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Correct!");
            correct++;
            cards[i].TimesCorrect++;
        }
        else
        {
            Console.WriteLine($"Incorrect. The correct answer is: {cards[i].Definition}");
            cards[i].TimesMissed++;
            missed.Add(cards[i]);
        }
    }
    return (correct, cards.Count, missed);
}
   
   static void ShowScore(int correct, int total)
{
    double percent = (double)correct / total * 100;
    Console.WriteLine();
    Console.WriteLine("=== Quiz Results ===");
    Console.WriteLine($"Score: {correct} / {total} ({percent:F0}%)");
}

static void ViewHardestCards(List<Flashcard> deck)
{
    List<Flashcard> struggling = deck.FindAll(card => card.TimesMissed > 0);

    if (struggling.Count == 0)
    {
        Console.WriteLine("No cards have been missed yet.");
        return;
    }

    struggling.Sort((a, b)=> b.TimesMissed.CompareTo(a.TimesMissed));

    Console.WriteLine();
    Console.WriteLine("=== Hardest Cards ===");
    for (int i = 0; i < struggling.Count; i++)
    {
        Flashcard card = struggling[i];
        Console.WriteLine($"{i + 1}. {card.Term} - missed {card.TimesMissed}, correct {card.TimesCorrect}");
    }
}

static int GetWeight(Flashcard card)
{
    return Math.Max(1, 1 + card.TimesMissed - card.TimesCorrect);
}

static List<Flashcard> BuildQuizOrder(List<Flashcard> deck, int maxQuestions)
{
    List<Flashcard> pool = new List<Flashcard>(deck);
    List<Flashcard> order = new List<Flashcard>();

    int count = Math.Min(maxQuestions, pool.Count);

    for (int n = 0; n < count; n++)
    {
        int totalWeight = 0;
        foreach (Flashcard card in pool)
        {
            totalWeight += GetWeight(card);
        }

        int roll = Random.Shared.Next(totalWeight);

        int running = 0;
        for (int i = 0; i < pool.Count; i++)
        {
            running += GetWeight(pool[i]);
            if (roll < running)
            {
                order.Add(pool[i]);
                pool.RemoveAt(i);
                break;
            }
        }
    }

    return order;
}

static string GetDeckPath(string folder, string deckName)
{
    return Path.Combine(folder, deckName + ".txt");
}

static bool IsValidDeckName(string name)
{
    if (name == "")
    {
        return false;
    }

    foreach (char c in name)
    {
        if (!char.IsLetterOrDigit(c) && c != ' ')
        {
            return false;
        }
    }

    return true;
}

static string CreateDeck(string folder, string currentDeck)
{
    Console.Write("New deck name (letters, numbers, spaces): ");
    string name = (Console.ReadLine() ?? "").Trim();

    if (!IsValidDeckName(name))
    {
        Console.WriteLine("That isn't a valid deck name. Staying on the current deck.");
        return currentDeck;
    }

    string path = GetDeckPath(folder, name);

    if (File.Exists(path))
    {
        Console.WriteLine("That deck already exists, switching to it.");
    }
    else
    {
        File.WriteAllText(path, "");
        Console.WriteLine($"Created deck \"{name}\".");
    }

    return name;
}

static string ChooseDeck(string folder, string currentDeck)
{
    string[] files = Directory.GetFiles(folder, "*.txt");
    Array.Sort(files);

    Console.WriteLine();
    Console.WriteLine("=== Your Decks ===");
    for (int i = 0; i < files.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {Path.GetFileNameWithoutExtension(files[i])}");
    }
    Console.WriteLine($"{files.Length + 1}. Create a new deck");
    Console.Write("Choose an option: ");

    string input = Console.ReadLine() ?? "";
    bool isNumber = int.TryParse(input, out int number);

    if (isNumber && number >= 1 && number <= files.Length)
    {
        return Path.GetFileNameWithoutExtension(files[number - 1]);
    }

    if (isNumber && number == files.Length + 1)
    {
        return CreateDeck(folder, currentDeck);
    }

    Console.WriteLine("That isn't a valid choice. Staying on the current deck.");
    return currentDeck;
}