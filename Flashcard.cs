public class Flashcard   //This is the class that stores the flashcard information and the properties related to the flashcards. 
{   
    public string Term {get; set;}
    public string Definition {get; set;}
    public int TimesCorrect {get; set;}
    public int TimesMissed {get; set;}
    public Flashcard(string term, string definition)
    {
        Term =term;
        Definition =definition;
        TimesCorrect =0;
        TimesMissed =0;
    }
}