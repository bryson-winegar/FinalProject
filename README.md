# Flashcard Quiz Program

## Project Summary
A console app in C3 that helps students study. Users create flashcard dekcs, take shuffled quizzes based off those flashcards, and remembers which cards the user is truggling with that makes them show up more often. Decks are saved as text files so they are not lost in short term memory. 

**Status:** Core features are done (add, view, and delete cards, quizes, missed card tracking, saving, loading, and creating multiple decks) A progress view was cut for time. 

## Feature Plan
Classses / 'Flashcard' holds the term, definition, and the correct/missed counts 
Lists / 'List<Flashcard>' holds the active deck, could use an array but List would be easier to manage
Methods / Each menu action
Loops and switch / The 'while' menu loop, 'for' loop for the quiz, and 'switch' for menu choices
Tuples / 'RunQuiz' returns the score and the list of missed cards
Lambdas / 'FindAll' and 'Sort' to list the hardest cards first
Random / A weighted random draw so missed cards appear more often
Text Files / Save and load each deck, one card per line
Unit tests / A separate 'FlashcardTests' project checks the 'Flashcard' class

## Solution Structure
- 'FlashcardApp': console program (main)
- 'FlashcardLibrary': the 'Flashcard' class (library)
- 'FlashcardTests': xUnit tests