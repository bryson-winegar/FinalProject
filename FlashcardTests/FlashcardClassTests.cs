using Xunit;

public class FlashcardClassTests
{
    [Fact]
    public void NewCardStartsWithZeroStats()
    {
        Flashcard card = new Flashcard("Mitosis", "Cell division");

        Assert.Equal("Mitosis", card.Term);
        Assert.Equal("Cell division", card.Definition);
        Assert.Equal(0, card.TimesCorrect);
        Assert.Equal(0, card.TimesMissed);
    }
}