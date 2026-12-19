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
