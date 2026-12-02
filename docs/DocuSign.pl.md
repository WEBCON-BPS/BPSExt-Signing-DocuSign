# Dodatek DocuSign – instrukcja konfiguracji

Dodatek pozwala wysyłać załączniki elementów obiegu do podpisu w DocuSign, śledzić postęp podpisywania i pobierać podpisane dokumenty z powrotem do elementu. Dokumenty do podpisu trafiają do DocuSign w **kopercie** – jedna koperta może zawierać kilka dokumentów i kilku podpisujących.

## Zanim zaczniesz

- Poproś administratora o przygotowanie w WEBCON połączenia z DocuSign. Wybierzesz je w każdej akcji.
- Dodaj na formularzu dwa atrybuty tekstowe (mogą być ukryte): na identyfikator koperty i na identyfikatory wysłanych dokumentów. Korzystają z nich kolejne akcje.
- Typowy scenariusz: na ścieżce wysyłki użyj akcji **Wyślij kopertę**, elementy czekające na podpis przesuwa dalej akcja cykliczna **Sprawdź status wszystkich dokumentów**, a na ścieżce sukcesu akcja **Pobierz dokumenty** zapisuje podpisane pliki w elemencie.

## Ustawienia wspólne

Każda akcja ma grupę **Ustawienia API DocuSign**:

- **Połączenie z DocuSign** – połączenie przygotowane przez administratora.
- **Użyj serwera proxy** – zaznacz, jeśli Twoja organizacja łączy się z internetem przez serwer proxy (zapytaj administratora).

## Wyślij kopertę

Wysyła wybrane załączniki elementu do podpisu w DocuSign. Każda osoba z listy podpisujących dostaje e-mail z linkiem do podpisu. Dodaj akcję na ścieżce, po której dokumenty mają trafić do podpisu. Identyfikator utworzonej koperty zostaje zapisany na formularzu i jest potrzebny w pozostałych akcjach.

- **Ustawienia API DocuSign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Parametry wyjściowe**
  - **Zapisz identyfikator koperty w atrybucie** – atrybut tekstowy, w którym akcja zapisze identyfikator koperty.
  - **Zapisz identyfikatory wysłanych dokumentów w atrybucie** – atrybut tekstowy na informację o wysłanych plikach. Korzysta z niego akcja Pobierz dokumenty.
- **Wybór załączników**
  - **Tryb wyboru** – „Kategoria” wybiera załączniki według kategorii, „Zapytanie SQL” według zapytania przygotowanego przez administratora.
  - **Tryb kategorii** – „ID” to jedna wybrana kategoria, „Wszystkie” to wszystkie załączniki elementu, „Brak” to tylko załączniki bez kategorii.
  - **Identyfikator kategorii** – kategoria załączników do podpisu. Wymagany, gdy tryb kategorii to „ID”.
  - **Wyrażenie regularne** – opcjonalny filtr nazw plików, np. `\.pdf$` wybiera tylko pliki PDF.
  - **Zapytanie SQL** – używane tylko w trybie „Zapytanie SQL”. Zwykle przygotowuje je administrator.
- **Treść wiadomości**
  - **Temat** – temat e-maila do podpisujących, maksymalnie 100 znaków.
  - **Treść** – treść e-maila, maksymalnie 10 000 znaków.
- **Wybór odbiorców**
  - **Lista pozycji z podpisującymi** – lista pozycji na formularzu, w której każdy wiersz to jeden podpisujący. Wskaż kolumny **Imię i nazwisko**, **E-mail** i opcjonalnie **Numer telefonu**.
  - **Dodatkowa weryfikacja SMS** – zaznacz, aby przed podpisem podpisujący potwierdzał tożsamość kodem SMS. Wymaga numeru telefonu na liście.

## Wyślij kopertę do podpisu osadzonego

Wysyła wybrane załączniki do podpisu przez jedną osobę, która podpisuje je od razu w przeglądarce, bez czekania na e-mail – zwykle jest to bieżący użytkownik. Używaj jej razem z akcją **Przekierowanie do podpisu**, która otwiera stronę podpisu. Dane podpisującego akcja zapisuje w atrybutach formularza, z których korzysta potem przekierowanie.

- **Ustawienia API DocuSign**, **Parametry wyjściowe**, **Wybór załączników** – tak samo jak w akcji [Wyślij kopertę](#wyślij-kopertę).
- **Wybór odbiorcy**
  - **Imię i nazwisko podpisującego**, **E-mail podpisującego** – dane osoby, która podpisze dokumenty. Możesz wpisać je na stałe lub pobrać z formularza.
  - **Numer telefonu podpisującego** – potrzebny tylko przy weryfikacji SMS.
  - **Dodatkowa weryfikacja SMS** – zaznacz, aby przed podpisem podpisujący potwierdzał tożsamość kodem SMS.
- **Konfiguracja podpisu osadzonego** – cztery atrybuty tekstowe (mogą być ukryte), w których akcja zapisze dane podpisującego: **Atrybut na imię i nazwisko podpisującego**, **Atrybut na e-mail podpisującego**, **Atrybut na identyfikator odbiorcy** i **Atrybut na Client User ID**. Wskaż te same atrybuty w akcji Przekierowanie do podpisu.
- **Temat wiadomości**
  - **Temat** – nazwa koperty widoczna w DocuSign, maksymalnie 100 znaków.

## Przekierowanie do podpisu

Otwiera użytkownikowi stronę DocuSign, na której podpisuje dokumenty wysłane akcją **Wyślij kopertę do podpisu osadzonego**. Dodaj ją na ścieżce, np. „Podpisz”, w kroku, w którym element czeka na podpis. Po podpisaniu użytkownik wraca pod wskazany adres, zwykle do formularza elementu. Link do podpisu działa tylko raz, dlatego akcja tworzy nowy przy każdym użyciu ścieżki.

- **Ustawienia API DocuSign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Adres URL formularza** – adres, na który użytkownik wróci po podpisaniu.
- **Względny adres URL** – zaznacz, jeśli podajesz tylko końcówkę adresu. Początek adresu portalu WEBCON zostanie dodany automatycznie.
- **Identyfikator koperty (GUID)** – atrybut z identyfikatorem koperty.
- **Imię i nazwisko podpisującego**, **E-mail podpisującego**, **Identyfikator odbiorcy podpisującego**, **Client User ID podpisującego** – te same atrybuty, które wskazano w akcji Wyślij kopertę do podpisu osadzonego.

## Wyślij przypomnienie

Ponownie wysyła kopertę do osób, które jeszcze jej nie podpisały – dostaną kolejny e-mail z linkiem do podpisu. Dodaj akcję np. na ścieżce „Przypomnij” albo w akcji uruchamianej po przekroczeniu czasu w kroku oczekiwania na podpis.

- **Ustawienia API DocuSign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Identyfikator koperty** – atrybut z identyfikatorem koperty.

## Sprawdź status dokumentu

Sprawdza bieżący status jednej koperty i zapisuje go w atrybucie formularza, np. aby pokazać go użytkownikowi albo użyć w warunku. Status jest zapisywany po angielsku: `sent` (wysłana), `delivered` (otwarta przez odbiorcę), `completed` (podpisana przez wszystkich), `declined` (odrzucona), `voided` (unieważniona). Nie uruchamiaj akcji częściej niż raz na 15 minut dla tego samego elementu – tak często pozwala DocuSign.

- **Ustawienia API DocuSign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Parametry wejściowe**
  - **Identyfikator koperty** – atrybut z identyfikatorem koperty.
  - **Zapisz status w atrybucie** – atrybut, w którym akcja zapisze status.

## Sprawdź status wszystkich dokumentów

Akcja cykliczna, która sprawdza wszystkie elementy czekające na podpis we wskazanym kroku. Gdy koperta jest podpisana przez wszystkich, przesuwa element ścieżką sukcesu, a gdy została odrzucona lub unieważniona – ścieżką błędu. Pozostałe elementy czekają do następnego uruchomienia. Dodaj ją w akcjach cyklicznych procesu i uruchamiaj nie częściej niż co 20 minut.

- **Ustawienia API DocuSign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Sekcja obiegu**
  - **Identyfikator kroku** – identyfikator kroku, w którym elementy czekają na podpis.
  - **Identyfikator ścieżki sukcesu** – ścieżka dla elementów, których dokumenty podpisali wszyscy.
  - **Identyfikator ścieżki błędu** – ścieżka dla elementów, których koperta została odrzucona lub unieważniona.
  - **Nazwa atrybutu z identyfikatorem koperty** – nazwa w bazie danych atrybutu, w którym zapisano identyfikator koperty, np. `WFD_AttText1`. Znajdziesz ją we właściwościach atrybutu.
- **Maksymalny czas wykonania w sekundach** – po tym czasie akcja kończy pracę, a pozostałe elementy sprawdzi przy następnym uruchomieniu. Domyślnie 120.
- **Maksymalny czas życia koperty w dniach** – akcja bierze pod uwagę tylko koperty, których status zmienił się w tylu ostatnich dniach. Domyślnie 30.

## Pobierz dokumenty

Pobiera podpisane dokumenty z DocuSign i zapisuje je jako załączniki elementu w formacie PDF. Dodaj akcję na ścieżce wykonywanej po zakończeniu podpisywania, np. na ścieżce sukcesu akcji Sprawdź status wszystkich dokumentów. Podpisane pliki mogą zostać dodane obok oryginałów albo je zastąpić.

- **Ustawienia API DocuSign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Ustawienia dokumentów**
  - **Identyfikator koperty** – atrybut z identyfikatorem koperty.
  - **Identyfikatory wysłanych dokumentów** – atrybut wskazany w akcji wysyłki koperty.
- **Parametry wyjściowe**
  - **Kategoria** – kategoria załączników, do której trafią podpisane pliki. Pozostaw puste, aby nie przypisywać kategorii.
  - **Sufiks** – tekst dopisywany do nazwy pliku, domyślnie `_sign` (np. `umowa.pdf` → `umowa_sign.pdf`). Pozostaw puste, aby podpisany plik zastąpił oryginalny załącznik.

## Unieważnij kopertę

Anuluje podpisywanie: unieważnia kopertę w DocuSign, a podpisujący dostają informację, że dokumenty nie czekają już na podpis. Użyj akcji np. na ścieżce „Anuluj”. Nie można unieważnić koperty, którą podpisali już wszyscy.

- **Ustawienia API DocuSign** – zobacz [Ustawienia wspólne](#ustawienia-wspólne).
- **Identyfikator koperty** – atrybut z identyfikatorem koperty.
