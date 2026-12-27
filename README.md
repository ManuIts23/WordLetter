# WordLetter
WordLetter è un gioco console fatto in C# in cui ci sono 10 turni, ed ad ogni turno ti vengono date 6 lettere. Lo scopo del gioco e formare più parole possibili con le lettere date
![ScreenShot di una partita](<Immagine Start.png>) 
## Perchè lho fatto
Nasce come passatempo per allegegrire queste giornate invernali, questo sarà la base del mio percorso verso l'informatica

## Come funziona
- 10 turni, 6 lettere casuali(2 vocali assicurate)
- Le parole vengono validate in base alla presenza o no di esse nel file "Dizionario.txt", dove ce una raccolta abbastanza vasata del dizionario italiano
- Se si sbaglia la parola vengonotolti 5 punti, però si ha un 'SKIP' il quale vale solo una volta (lo skip viene utilizzato in automatico)
- Alla fine dei 10 turni il gioco ti chiedere il tuo nome per inserirlo nella classifica, si vede fino alla top 5

## Coding
-C# / .NET 8.0
-Console
-File di testo

## Problemi
Nel fare questo progetto ho riscontrato, all'inizio uno spaesamento visto che ho sempre programmato in Visual Studio, ma apparte questo non ho trovato difficolta abbastaza importanti da far notare

## Come avviarlo
1. Clonare il repository
```sh
git clone https://github.com/ManuIts23/WordLetter.git && cd WordLetter
```

2. Assicurarsi che il file "Dizionario.txt" sia all'interno della cartella

3. Avvia il gioco
```sh
dotnet run
```

## Uso AI
L'AI è stata utilizzata per fare un dubugging veloce e per dare suggerimenti per come ampliare il gioco

## English Version
WordLetter is a console game written in C#. It has 10 rounds, and at each round you are given 6 letters. The goal of the game is to form as many words as possible using the given letters.

### Why I made it
It started as a pastime to brighten up these winter days, and it will be the foundation of my journey into computer science.

### How it works
- 10 rounds and 6 random letters per round (2 vowels are guaranteed)
- Words are validated by checking whether they are present in the `Dizionario.txt` file, which contains a fairly comprehensive collection of Italian dictionary words
- If you enter an incorrect word, you lose 5 points, but you have one automatic `SKIP` that can be used once
- At the end of the 10 rounds, the game asks for your name and adds it to the leaderboard, which shows the top 5 players

### Coding
- C# / .NET 8.0
- Console
- Text files

### Problems
While creating this project, I initially felt a little lost because I had always programmed in Visual Studio, but apart from that, I did not find difficulties significant enough to mention.

### How to run it
1. Clone the repository
```sh
git clone https://github.com/ManuIts23/WordLetter.git && cd WordLetter
```

2. Make sure the `Dizionario.txt` file is inside the project folder

3. Start the game
```sh
dotnet run
```

### AI usage
AI was used for quick debugging and to provide suggestions on how to expand the game.
