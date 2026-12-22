# Sealed Fate

Itransition iLearning, task 4. A one-player rock-paper-scissors game for the web (ASP.NET Core, .NET 10) with any odd number of moves. The computer proves it played fair with an HMAC.

## How to play

1. The game opens with Rock / Paper / Scissors.
2. The computer picks its move first and shows only its HMAC.
3. Pick your move. The computer's move, the result and the secret key are revealed.
4. Press **Verify**: your browser recomputes the HMAC and compares it with the one shown before your move.

In **Settings** you can add, remove and rename moves and drag them to change the order. New moves are named after random zodiac signs, then constellations and stars. The number of moves must be odd and at least 3, otherwise the settings can't be saved.

## Rules

Moves sit on a circle in the order from the settings. For `n` moves, your move `i` and the computer's move `j`:

```
d = (j - i + n) % n,  h = (n - 1) / 2
d == 0        draw
1 <= d <= h   computer wins
otherwise     you win
```

So each move beats the `h` moves before it and loses to the `h` moves after it. The **Rules** button shows the full table for the current moves.

## Checking the HMAC

- Algorithm: HMAC-SHA256
- Key: 256 random bits from `RandomNumberGenerator`, shown as hex. Use the **hex bytes** as the key, not the hex text.
- Message: the computer's move name exactly as shown, in UTF-8
- Result: lowercase hex

```
printf '%s' 'Paper' | openssl dgst -sha256 -mac HMAC -macopt hexkey:<key>
```

The move and key stay on the server (in memory, 10 minutes) and are sent only after you pick your move. Each round can be played once.

## Project layout

```
src/Task4/            Program.cs (API), Rules.cs, Fairness.cs (HMAC), MoveNames.cs
src/Task4/wwwroot/    the game page (Bootstrap, SortableJS, WebCrypto)
tests/Task4.Tests/    xUnit: rules for 3/5/7 moves, RFC 4231 vectors, names, API round trip
```

## Run locally

```
docker build -t sealed-fate .
docker run --rm -p 8080:8080 sealed-fate
```

Open http://localhost:8080. The app listens on `PORT` (8080 by default).

## Tests

```
dotnet test
```

Without a local .NET SDK:

```
docker run --rm -v "$PWD:/repo" -w /repo mcr.microsoft.com/dotnet/sdk:10.0 dotnet test
```
