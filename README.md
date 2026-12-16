# Minutnik (Avalonia)

Projekt zrealizowany w ramach **Budowy 1 / Zadania 3.1** w oparciu o siedem zasad aplikacji minutnika oraz ręcznie dopisaną historię cykli (`ListBox` + `List<string>`).

## Pomiary tokenów i limity modelu

- **Data pomiaru:** 2026-12-16
- **Narzędzie do zliczania tokenów:** [Tokenizer Playground](https://huggingface.co/spaces/Xenova/the-tokenizer-playground) (`gpt-4 / gpt-3.5-turbo / text-embedding-ada-002`)
- **Użyty model:** Gemini 4 Hydrogen (Antigravity)

| Wielkość | Wynik | Uwagi / źródło |
| --- | --- | --- |
| Pierwsza wiadomość po polsku | **163 tokeny** (461 znaków) | ~2,83 znaku na token |
| Pierwsza wiadomość po angielsku | **100 tokenów** (481 znaków) | ~4,81 znaku na token |
| Okno kontekstu modelu | **1 048 576 tokenów** (1M, wspólne dla wejścia, myślenia i wyjścia) | [Google AI Studio — Gemini 4 Hydrogen](https://aistudio.google.com/docs/whats-new-gemini-4-hydrogen) |
| Maksymalna długość odpowiedzi | **64K tokenów** synchronicznie (do **1M** w trybie long decode) | [Google AI Studio — Gemini 4 Hydrogen](https://aistudio.google.com/docs/whats-new-gemini-4-hydrogen) (strona `https://antigravity.google/docs/models.md` nie podaje tych limitów liczbowo) |

### Treść mierzonych wiadomości
- **PL:** `Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.`
- **EN:** `Build a timer in this Avalonia project. It should count 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One start/pause button, a second reset button. Time displayed as mm:ss, cycle counter visible next to it. After work finishes, the break should start automatically. UI in Polish, code identifiers in English, no extra libraries. All logic directly in MainWindow.axaml.cs, without separate helper classes.`

## Próba wpisania `25,5` oraz `25.5` w pole długości

Walidacja w `MainWindow.axaml.cs` używa `int.TryParse(text?.Trim(), out minutes) && minutes > 0` (testowane przy kulturze systemu `pl-PL`):

- **Wpisanie `25,5`:** `int.TryParse` zwraca `false` (przecinek nie jest akceptowany jako liczba całkowita). Aplikacja nie zawiesza się, zachowuje poprzednią poprawną długość (`25` minut / `25:00`) i wyświetla komunikat `Podaj dodatnią liczbę całkowitą minut.`.
- **Wpisanie `25.5`:** `int.TryParse` zwraca `false` (kropka również nie jest liczbą całkowitą). Aplikacja nie zawiesza się, zachowuje poprzednią poprawną długość (`25` minut / `25:00`) i wyświetla komunikat `Podaj dodatnią liczbę całkowitą minut.`.
