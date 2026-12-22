# Sealed Fate

Rock-paper-scissors with any odd number of moves. iLearning task 4, ASP.NET Core (.NET 10).

Live: https://itransition-task4-ilzx.onrender.com (free hosting, the first load can take a minute)

The computer picks its card before you do and shows an HMAC of it. After your move you get the key and can check that the card wasn't changed.

Cards go in a circle. Each one beats the half before it and loses to the half after it. You can add, rename and reorder cards in Settings.

## Check the HMAC yourself

HMAC-SHA256, the message is the computer's move, the key is hex bytes (not text):

```
printf '%s' 'Paper' | openssl dgst -sha256 -mac HMAC -macopt hexkey:<key>
```

## Run

```
docker build -t sealed-fate .
docker run --rm -p 8080:8080 sealed-fate
```

Then open http://localhost:8080

Tests: `dotnet test`
