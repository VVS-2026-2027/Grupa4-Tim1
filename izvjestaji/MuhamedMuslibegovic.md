# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** [Muhamed Muslibegović]
* **Broj indeksa:** [19385]
* **Tim / Grupa:** [Tim1]
* **Analizirana metoda:** `StudentController.PretraziTutore()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. 

# Earn&Learn – analiza metode `StudentController.PretraziTutore()`

## 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost (V(G))** | **20** | **20** | Rezultati su identični; razlika je 0. Ručno brojanje obuhvata eksplicitne kontrolne strukture, kratko-spojne operatore `&&` i `||` te tri operatora `??`, prema usvojenom načinu obračuna. |
| **Broj linija koda (LOC)** | – | **78** | Code Metrics prikazuje 78 izvornih linija. Alat je prikazao i 34 izvršive linije. |
| **Indeks održavanja (MI)** | – | **39** | Visual Studio vrijednost 39 svrstava u zeleni raspon 20–100. Ipak, MI treba posmatrati zajedno s kompleksnošću i drugim metrikama; ne znači da metoda nema prostora za poboljšanje. |
| **Dubina nasljeđivanja / Class Coupling** | – | **Class Coupling: 23**; **Depth of Inheritance: 3 na nivou klase** |
### Analiza poređenja

Vrijednost ciklomatske kompleksnosti 20 ukazuje na složen tok izvršavanja i potrebu za većim brojem testnih slučajeva radi provjere različitih putanja. Indeks održavanja (MI = 39) nalazi se u zelenoj kategoriji Visual Studija, ali Class Coupling od 23 i 78 linija koda ukazuju na veći broj zavisnosti i mogućnost pojednostavljenja metode. Izdvajanje pojedinih funkcionalnosti u zasebne metode ili servise moglo bi poboljšati čitljivost, testabilnost i održivost koda.
---

## 1.2. Kontrolni graf i IdeMetrics
  ![Kontrolni graf](../dodatak_izvjestaju/MuhamedM/CFG1.png)
  ![Kontrolni graf](../dodatak_izvjestaju/MuhamedM/CFG2.png)
  ![Kontrolni graf](../dodatak_izvjestaju/MuhamedM/CFG3.png)
  ![Code Metrics](../dodatak_izvjestaju/MuhamedM/CodeMetrics.png)

* **Raspisane putanje u kontrolom grafu:**

Na osnovu kontrolnog grafa metode `PretraziTutore()` izdvojeno je 20 reprezentativnih baznih putanja

### Oznake odluka

- **D1** – da li je `query` prazan ili sadrži samo razmake?
- **D2** – da li ime tutora sadrži traženi tekst?
- **D3** – da li prezime tutora sadrži traženi tekst?
- **D4** – da li zapis u tabeli `KorisnikPredmet` pripada trenutnom tutoru?
- **D5** – da li povezani predmet ima odgovarajući ID i naziv koji sadrži traženi tekst?
- **D6/D7** – da li je minimalna cijena izostavljena; ako nije, da li tutor zadovoljava minimalnu cijenu?
- **D8/D9** – da li je maksimalna cijena izostavljena; ako nije, da li tutor zadovoljava maksimalnu cijenu?
- **D10/D11** – da li je minimalna ocjena izostavljena; ako nije, da li tutor zadovoljava minimalnu ocjenu?
- **D12** – da li je prosječna ocjena `null` u izrazu `ProsjecnaOcjena ?? 0`?
- **D13** – da li je cijena `null` u izrazu `CijenaPoSatu ?? 0`?
- **D14** – da li je broj održanih časova `null` u izrazu `BrojOdrzanihCasova ?? 0`?
- **D15** – postoji li sljedeći tutor u `foreach` petlji?
- **D16** – ima li tutor najmanje 10 održanih časova i pravo na bonus?
- **D17** – da li je uslov vanjske `for` petlje `i < n - 1` ispunjen?
- **D18** – da li je uslov unutrašnje `for` petlje `j < n - i - 1` ispunjen?
- **D19** – da li je rang trenutnog tutora manji od ranga sljedećeg tutora, pa je potrebna zamjena?



### Zajednički završeci putanja

Radi preglednosti koriste se dva kratka zapisa:

- **Završetak Z1 – jedan tutor prolazi filtere:** `D12(NE) → D13(NE) → D14(NE) → D15(DA) → izračunaj rang → D16(NE) → D15(NE) → n = 1 → D17(NE) → Take(5) → Select → return Json → KRAJ`. Ovaj primjer pretpostavlja jednog tutora koji ima manje od 10 održanih časova i vrijednosti koje nisu `null`.
- **Završetak Z0 – nema tutora nakon filtriranja:** `D15(NE) → n = 0 → D17(NE) → Take(5) → Select → return Json → KRAJ`.

### Putanje P1–P20

**P1 – Prazan upit**

`POČETAK → D1(DA) → vrati praznu JSON listu → KRAJ`.

Očekivani rezultat: metoda se odmah završava i ne izvršava ostatak pretrage.

**P2 – Tutor pronađen po imenu**

`POČETAK → D1(NE) → normalizacija upita → D2(DA) → D6(DA) → D8(DA) → D10(DA) → Z1`.

Očekivani rezultat: tutor čije ime sadrži upit prolazi tekstualni filter; opcionalni filteri su izostavljeni.

**P3 – Tutor pronađen po prezimenu**

`POČETAK → D1(NE) → normalizacija upita → D2(NE) → D3(DA) → D6(DA) → D8(DA) → D10(DA) → Z1`.

Očekivani rezultat: tutor čije prezime sadrži upit prolazi tekstualni filter.

**P4 – Tutor pronađen preko predmeta**

`POČETAK → D1(NE) → normalizacija upita → D2(NE) → D3(NE) → D4(DA) → D5(DA) → D6(DA) → D8(DA) → D10(DA) → Z1`.

Očekivani rezultat: ime i prezime ne odgovaraju upitu, ali tutor predaje predmet čiji naziv odgovara upitu.

**P5 – Tutor ima vezu s predmetom, ali naziv predmeta ne odgovara upitu**

`POČETAK → D1(NE) → D2(NE) → D3(NE) → D4(DA) → D5(NE) → zapis se izostavlja → Z0`.

Očekivani rezultat: tutor se ne pojavljuje u rezultatima jer nijedan njegov predmet ne zadovoljava traženi tekst.

**P6 – Tutor nema odgovarajuću vezu u tabeli KorisnikPredmet**

`POČETAK → D1(NE) → D2(NE) → D3(NE) → D4(NE) → tekstualni kriterij nije zadovoljen → Z0`.

Očekivani rezultat: tutor se izostavlja jer nije pronađena odgovarajuća veza s predmetom.

**P7 – Minimalna cijena je zadana i tutor je zadovoljava**

`POČETAK → D1(NE) → D2(DA) → D6(NE) → D7(DA) → D8(DA) → D10(DA) → Z1`.

Očekivani rezultat: cijena tutora nije `null` i veća je ili jednaka zadanoj minimalnoj cijeni; tutor prolazi filter.

**P8 – Tutor ne zadovoljava minimalnu cijenu**

`POČETAK → D1(NE) → D2(DA) → D6(NE) → D7(NE) → zapis se izostavlja → Z0`.

Očekivani rezultat: tutor se ne pojavljuje u rezultatima jer mu cijena ne zadovoljava minimalni uslov ili je `null`.

**P9 – Maksimalna cijena je zadana i tutor je zadovoljava**

`POČETAK → D1(NE) → D2(DA) → D6(DA) → D8(NE) → D9(DA) → D10(DA) → Z1`.

Očekivani rezultat: cijena tutora nije `null` i manja je ili jednaka zadanoj maksimalnoj cijeni.

**P10 – Tutor ne zadovoljava maksimalnu cijenu**

`POČETAK → D1(NE) → D2(DA) → D6(DA) → D8(NE) → D9(NE) → zapis se izostavlja → Z0`.

Očekivani rezultat: tutor se izostavlja jer je njegova cijena veća od maksimalne dozvoljene ili je `null`.

**P11 – Minimalna ocjena je zadana i tutor je zadovoljava**

`POČETAK → D1(NE) → D2(DA) → D6(DA) → D8(DA) → D10(NE) → D11(DA) → Z1`.

Očekivani rezultat: prosječna ocjena tutora nije `null` i veća je ili jednaka minimalnoj ocjeni.

**P12 – Tutor ne zadovoljava minimalnu ocjenu**

`POČETAK → D1(NE) → D2(DA) → D6(DA) → D8(DA) → D10(NE) → D11(NE) → zapis se izostavlja → Z0`.

Očekivani rezultat: tutor se izostavlja jer mu je ocjena ispod zadane minimalne ili je `null`.

**P13 – Prosječna ocjena je null**

`POČETAK → uspješna pretraga i filtriranje → D12(DA) → koristi se 0 → D13(NE) → koristi se postojeća cijena → D14(NE) → koristi se postojeći broj časova → nastavak obrade tutora`.

Očekivani rezultat: `ProsjecnaOcjena` u DTO objektu dobija vrijednost 0.

**P14 – Cijena po satu je null**

`POČETAK → uspješna pretraga i filtriranje → D12(NE) → postojeća ocjena → D13(DA) → koristi se 0 → D14(NE) → postojeći broj časova → nastavak obrade tutora`.

Očekivani rezultat: `CijenaPoSatu` u DTO objektu dobija vrijednost 0.

**P15 – Broj održanih časova je null**

`POČETAK → uspješna pretraga i filtriranje → D12(NE) → postojeća ocjena → D13(NE) → postojeća cijena → D14(DA) → koristi se 0 → D15(DA) → izračunavanje ranga → D16(NE) → D15(NE) → n = 1 → D17(NE) → završetak Z1`.

Očekivani rezultat: `BrojOdrzanihCasova` u DTO objektu dobija vrijednost 0, pa tutor ne dobija bonus.

**P16 – Tutor dobija bonus za najmanje 10 održanih časova**

`POČETAK → uspješna pretraga i filtriranje → D15(DA) → izračunaj osnovni rang → D16(DA) → dodaj 1 bod → D15(NE) → n = 1 → D17(NE) → Take(5) → Select → return Json → KRAJ`.

Očekivani rezultat: rang tutora uvećava se za jedan bod.

**P17 – Foreach obrađuje više tutora**

`POČETAK → dva tutora prolaze pretragu i filtriranje → D15(DA) → obradi prvog tutora → D16(NE) → povratak na D15 → D15(DA) → obradi drugog tutora → D16(DA) → dodaj bonus → povratak na D15 → D15(NE) → n = 2 → D17(DA) → D18(DA) → D19(NE) → bez zamjene → j++ → D18(NE) → i++ → D17(NE) → Take(5) → Select → return Json → KRAJ`.

Očekivani rezultat: `foreach` prolazi kroz oba tutora, a bonus se dodjeljuje samo tutoru koji ima najmanje 10 časova.

**P18 – Dva tutora nisu sortirana opadajuće**

`POČETAK → dva tutora prolaze pretragu i rangiranje → D15(DA) → D16(NE) → D15(DA) → D16(NE) → D15(NE) → n = 2 → D17(DA) → postavi i = 0 → D18(DA) → D19(DA) → zamijeni susjedne tutore → j++ → D18(NE) → i++ → D17(NE) → Take(5) → Select → return Json → KRAJ`.

Očekivani rezultat: tutori mijenjaju mjesta tako da tutor s većim rangom dođe prvi.

**P19 – Tri tutora zahtijevaju više poređenja i ponovljeni prolaz**

`POČETAK → tri tutora prolaze pretragu i rangiranje → D15 se ponavlja za svakog tutora → n = 3 → D17(DA) → D18(DA) → D19(NE) → j++ → D18(DA) → D19(DA) → zamjena → j++ → D18(NE) → i++ → D17(DA) → D18(DA) → D19(NE) → j++ → D18(NE) → i++ → D17(NE) → Take(5) → Select → return Json → KRAJ`.

Očekivani rezultat: unutrašnja petlja obavlja više poređenja, a vanjska petlja se ponavlja. Na kraju su tutori sortirani opadajuće.

**P20 – Četiri tutora i više prolaza Bubble Sort algoritma**

Primjer početnih rangova: `[1, 4, 2, 3]`.

`POČETAK → četiri tutora prolaze pretragu i rangiranje → D15 se ponavlja za svakog tutora → n = 4 → D17(DA) → D18(DA) → D19(DA) → zamjena → D18(DA) → D19(DA) → zamjena → D18(DA) → D19(DA) → zamjena → D18(NE) → i++ → D17(DA) → D18(DA) → D19(NE) → D18(DA) → D19(DA) → zamjena → D18(NE) → i++ → D17(DA) → D18(DA) → D19(NE) → D18(NE) → i++ → D17(NE) → Take(5) → Select → return Json → KRAJ`.

Očekivani rezultat: algoritam prolazi kroz više iteracija obje `for` petlje i na kraju dobija redoslijed rangova `[4, 3, 2, 1]`.

---
# 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `[unijeti hash commita nakon implementacije testova]`

Testiranje je provedeno nad metodom `PretraziTutore()` iz klase `StudentController`. Korišteni su MSTest, Entity Framework InMemory za simulaciju baze podataka i Moq za simulaciju zavisnosti. Implementirano je 12 testnih metoda u klasi `PretraziTutoreTests`; prema ranije dobijenim rezultatima, svih 12 testova je uspješno prošlo.

## 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva / napomena) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | _ | Svih 12 testnih metoda |
| **Branch (Decision) coverage** | Da | _ | `PretraziTutore_PrazanQuery_VracaPraznuListu`; `PretraziTutore_PronadjenTutor_VracaRezultat`; `PretraziTutore_BonusZaDesetCasova_IspravnoRangiraTutore`; `PretraziTutore_MinimalnaCijena_FiltriraPoGranici`; `PretraziTutore_MaksimalnaCijena_FiltriraPoGranici`; `PretraziTutore_MinimalnaOcjena_FiltriraPoGranici`; `PretraziTutore_ViseTutora_SortiraOpadajucePoRangu`; `PretraziTutore_NullCijenaINullOcjena_IspravnoFiltrira`; `PretraziTutore_BezDodatnihFiltera_VracaTutora` |
| **Condition coverage** | Da | __ | `PretraziTutore_PrezimeIPredmet_PronalaziTutore`; `PretraziTutore_MinimalnaCijena_FiltriraPoGranici`; `PretraziTutore_MaksimalnaCijena_FiltriraPoGranici`; `PretraziTutore_MinimalnaOcjena_FiltriraPoGranici`; `PretraziTutore_NullCijenaINullOcjena_IspravnoFiltrira`; `PretraziTutore_BezDodatnihFiltera_VracaTutora` |
| **MC/DC coverage** | Ne | Testovi nisu posebno konstruisani tako da se uticaj svakog pojedinačnog atomskog uslova u složenom izrazu izoluje, uz nepromijenjene ostale uslove. Zbog toga se MC/DC pokrivenost ne može tvrditi. | _ |
| **Loop coverage** | Da | _ | `PretraziTutore_NepostojeciTutor_VracaPraznuListu`; `PretraziTutore_ViseTutora_SortiraOpadajucePoRangu`; `PretraziTutore_ViseOdPetTutora_VracaSamoPet`; `PretraziTutore_BonusZaDesetCasova_IspravnoRangiraTutore` |
| **Data flow coverage** | Ne | Nije provedena sistematska analiza svih definicija i korištenja promjenljivih (def-use parova).  | __ |
| **Path coverage** | Da  | _ | Svih 12 testnih metoda |


## 2.2. Dizajnirani testni slučajevi (Pregled)

U koloni „Koju granu / putanju pokriva” navedeni su relevantni čvorovi iz kontrolnog grafa metode `PretraziTutore()`. Oznake D1–D19 odgovaraju oznakama na kontrolnom grafu. Navedeni čvorovi predstavljaju glavne provjeravane grane, a ne nužno potpunu sekvencu svih čvorova tokom svakog izvršavanja.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :---: | :--- | :--- | :--- | :--- |
| **TC-01** | `PretraziTutore_PrazanQuery_VracaPraznuListu` | `query = null`, prazan string ili razmaci | Metoda odmah vraća praznu JSON listu; ostatak obrade se ne izvršava. | `D1 (DA)` – rani povratak. |
| **TC-02** | `PretraziTutore_PronadjenTutor_VracaRezultat` | Validan `query` koji odgovara imenu postojećeg tutora; dodatni filteri nisu potrebni. | Tutor se pronalazi i vraća se rezultat s očekivanim podacima. | `D1 (NE) → D2 (DA)` – nastavak izvršavanja i pronalazak po imenu. |
| **TC-03** | `PretraziTutore_BonusZaDesetCasova_IspravnoRangiraTutore` | Dva tutora: jedan s 9, a drugi s 10 održanih časova; validan `query`. | Tutor s 9 časova ne dobija bonus, a tutor s 10 časova dobija dodatni bod na rang. | `D15 (DA) → D16 (NE)` za 9 časova i `D16 (DA)` za 10 časova; zatim `D15 (NE)` nakon obrade svih tutora. |
| **TC-04** | `PretraziTutore_MinimalnaCijena_FiltriraPoGranici` | `query` koji odgovara tutorima; `minCijena = 25`; tutori s cijenom na granici i iznad/ispod granice. | U rezultatima ostaju tutori čija je cijena najmanje 25 KM; tutor ispod granice se isključuje. | `D6 (NE) → D7 (DA/NE)` – aktivan minimalni filter i njegove grane. |
| **TC-05** | `PretraziTutore_MaksimalnaCijena_FiltriraPoGranici` | `query` koji odgovara tutorima; `maxCijena = 25`; tutori s cijenom na granici i ispod/iznad granice. | U rezultatima ostaju tutori čija je cijena najviše 25 KM; tutor iznad granice se isključuje. | `D8 (NE) → D9 (DA/NE)` – aktivan maksimalni filter i njegove grane. |
| **TC-06** | `PretraziTutore_MinimalnaOcjena_FiltriraPoGranici` | `query` koji odgovara tutorima; `minRejting = 4.80`; tutori s ocjenom na granici i iznad/ispod granice. | Vraćaju se tutori koji zadovoljavaju minimalnu ocjenu; tutor ispod granice se isključuje. | `D10 (NE) → D11 (DA/NE)` – aktivan filter minimalne ocjene i njegove grane. |
| **TC-07** | `PretraziTutore_ViseTutora_SortiraOpadajucePoRangu` | Validan `query` i više tutora s različitim rangovima, raspoređenih tako da je potrebna zamjena. | Tutori se sortiraju opadajuće po rangu; veći rang dolazi prije manjeg. | `D15 (DA)`, `D16 (DA/NE)`, `D17 (DA/NE)`, `D18 (DA/NE)`, `D19 (DA/NE)` – rangiranje i prolazi Bubble Sort algoritma. |
| **TC-08** | `PretraziTutore_NepostojeciTutor_VracaPraznuListu` | Validan `query` za koji ne postoji odgovarajući tutor. | Lista pronađenih tutora je prazna; petlje za rangiranje i sortiranje nemaju iteracija; vraća se prazna lista. | `D1 (NE)` → tekstualni kriterij nije zadovoljen → `D15 (NE)` i `D17 (NE)` – nula iteracija. |
| **TC-09** | `PretraziTutore_ViseOdPetTutora_VracaSamoPet` | Validan `query` koji odgovara više od pet tutora (najmanje šest). | Nakon rangiranja i sortiranja vraća se najviše pet najbolje rangiranih tutora. | `D15`, `D17`, `D18`, `D19` – obrada i sortiranje više tutora; zatim `Take(5)` – ograničenje rezultata. |
| **TC-10** | `PretraziTutore_PrezimeIPredmet_PronalaziTutore` | `query` koji odgovara prezimenu jednog tutora i nazivu predmeta povezanog s drugim tutorom. | Tutor se pronalazi i po prezimenu i po predmetu, što provjerava alternativne kriterije tekstualne pretrage. | Putanja prezimena: `D2 (NE) → D3 (DA)`. Putanja predmeta: `D2 (NE) → D3 (NE) → D4 (DA) → D5 (DA)`. |
| **TC-11** | `PretraziTutore_NullCijenaINullOcjena_IspravnoFiltrira` | Tutori kod kojih su cijena i/ili prosječna ocjena `null`; | Tutor s nedostajućom vrijednošću ne prolazi odgovarajući aktivni filter; metoda se izvršava bez izuzetka. | `D7`, `D9` i/ili `D11` – provjera da vrijednost nije `null` i da zadovoljava filter. Ako tutor prođe filtere, projekcija dodatno obuhvata `D12–D14`. |
| **TC-12** | `PretraziTutore_BezDodatnihFiltera_VracaTutora` | Validan `query`; `minCijena = null`, `maxCijena = null`, `minRejting = null`. | Dodatni filteri se preskaču i tutor koji odgovara tekstualnoj pretrazi vraća se u rezultatima. | `D6 (DA) → D8 (DA) → D10 (DA)` – preskakanje sva tri opcionalna filtera. |

## 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a:** prikaz svih 12 uspješno izvršenih testova.

![Rezultati white-box testova](../dodatak_izvjestaju/MuhamedM/testoviprolaze.png)

**Screenshot Code Coverage alata:** priložiti rezultat pokrivenosti koda ako je mjerenje izvršeno u Visual Studiju.

![Pokrivenost koda](../dodatak_izvjestaju/MuhamedM/Codecoverage.png)

---
## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `Stopwatch` za mjerenje vremena izvršavanja i `GC.GetAllocatedBytesForCurrentThread()` za mjerenje alocirane memorije. 

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (ms) | Alocirana memorija (B) | McCabe (V(G)) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline – Bubble Sort** | `[unijeti hash commita za RangirajTutore1]` | Početna verzija računa rang, sortira cijelu listu Bubble Sort algoritmom i vraća prvih pet tutora. | **6,368669** | **184** | **6** | **57** |
| **1. Early Exit Optimization** | `[unijeti hash commita za RangirajTutore2]` | U Bubble Sort dodana je zastavica koja prekida sortiranje ako tokom prolaza nije bilo zamjena. | **6,254479** | **184** | **7** | **54** |
| **2. OrderByDescending()** | `[unijeti hash commita za RangirajTutore3]` | Ručni Bubble Sort zamijenjen je LINQ metodom `OrderByDescending()`, nakon čega se uzima prvih pet elemenata. | **0,111394** | **20.424** | **3** | **65** |
| **3. Top-5 Selection** | `[unijeti hash commita za RangirajTutore4]` | Umjesto sortiranja cijele liste, algoritam tokom jednog prolaska održava samo pet najbolje rangiranih tutora. | **0,049337** | **240** | **7** | **57** |



### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `[unijeti hash commita koji sadrži implementirane tuning verzije]`

**Kratka analiza (maksimalno 4 rečenice):** Early Exit je donio neznatno ubrzanje od približno 1,79% bez promjene memorije, ali je zbog dodatnog uslova ciklomatska kompleksnost porasla sa 6 na 7, a MI pao sa 57 na 54. `OrderByDescending()` je bio približno 57 puta brži od baseline verzije te je imao nižu kompleksnost (3) i viši MI (65), ali uz znatno veću alokaciju memorije (20.424 B). Top-5 Selection ostvario je najbolje vrijeme (0,049337 ms), uz 240 B memorije, ali su mu CC i MI iznosili 7 i 57. Rezultati pokazuju kompromis između brzine, memorije i održivosti, a prije produkcijske primjene potrebno je ponoviti mjerenje na realnom ograničenju od 20 tutora.

---
## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash nakon izvršenog commita]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | **Extract Method – izdvajanje metode** | **Extract a routine** | Izračunavanje ranga tutora izdvojeno je u zasebnu metodu `IzracunajRang(TutorSearchDto tutor)`, koja računa ponderisani rang i dodaje bonus za najmanje 10 održanih časova. |
| **2.** | **Extract Method – izdvajanje metode** | **Extract a routine** | Logika umetanja tutora među pet najbolje rangiranih izdvojena je u metodu `UmetniUTopPet(...)`, čime je glavna metoda `RangirajTutore5()` kraća i preglednija. |
| **3.** | **Pass whole object rather than specific fields** | **Pass a whole object rather than specific fields** | Pomoćnim metodama prosljeđuje se cijeli objekat `TutorSearchDto`, umjesto da se pojedinačna svojstva tutora šalju kao odvojeni parametri. |

Dodatno su brojevi koji predstavljaju poslovna pravila izdvojeni u imenovane konstante: `TEZINA_OCJENE`, `TEZINA_CASOVA`, `MINIMALNO_CASOVA_ZA_BONUS`, `BONUS_ZA_ISKUSTVO` i `MAKSIMALNO_TUTORA`. Time se izbjegavaju neobjašnjeni („magični“) brojevi i olakšava izmjena pravila na jednom mjestu. Ova promjena je navedena kao dodatno poboljšanje; nije predstavljena kao posebna stavka checkliste ako se takva stavka ne nalazi u dostavljenoj checklisti.

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena (Δ) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost (V(G))** | 7 | 2 | **-5** |
| **Broj linija koda (LOC – Lines of Source Code)** | 43 | 16 | **-27** |
| **Indeks održavanja (MI)** | 57 | 73 | **+16** |

**Osnova poređenja:** upoređene su metode `RangirajTutore4()` nakon tuninga (Top-5 Selection) i `RangirajTutore5()` nakon refaktoringa. Vrijednosti su metrike tih metoda, a ne zbirne metrike cijele klase `TutorSearchTuningService`. Nakon izdvajanja pomoćnih metoda, ukupne metrike klase mogu se razlikovati od metrika glavne metode.

**Screenshot finalnog stanja Code Metrics alata:**

![Finalne metrike](../dodatak_izvjestaju/MuhamedM/Refaktor.png)



### 4.3. Zaključak o refaktoringu

Refaktoringom su iz glavne metode izdvojeni izračunavanje ranga i umetanje tutora među pet najboljih, pa je njen kod postao kraći i pregledniji. Ciklomatska kompleksnost metode smanjena je sa 7 na 2, broj izvornih linija sa 43 na 16, dok je indeks održavanja porastao sa 57 na 73. Funkcionalna ekvivalentnost refaktorisane verzije provjerena je MSTest-om poređenjem rezultata,koji  uspješno prošao.



