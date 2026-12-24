# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

- **Ime i prezime studenta:** Adna Mujić
- **Broj indeksa:** 19637
- **Tim / Grupa:** Grupa 4 – Tim 1
- **Analizirana metoda:** `TutorController.Profil(string id)`

---

## 0. Proširenje metode

Metoda `TutorController.Profil(string id)` nije proširivana jer već ima ciklomatsku kompleksnost iznad minimalno zahtijevanih 7 (V(G) = 13 prema ručnom proračunu, odnosno 15 prema Visual Studio Code Metrics alatu). Metoda sadrži uslovne iskaze, dvije foreach petlje, izračunavanje prosječne ocjene i rad sa bazom podataka.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `0bddea888c7a906df475a6ae692a0673f2ecd8c4`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 13 | 15 | Razlika od 2 nastaje zbog dva logička operatora && unutar LINQ predikata, koji nisu obuhvaćeni direktnim kontrolnim grafom metode. |
| **Broj linija koda (LOC)** | - | 75 | - |
| **Indeks održavanja (MI)** | - | 42 | - |
| **Dubina nasljeđivanja / Coupling** | - | N/A / 32 | - |


### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**

  ![Kontrolni graf](../dodatak_izvjestaju/AdnaMujic/CFG.png)

* **Screenshot IDE Code Metrics alata:**

  ![Code Metrics](../dodatak_izvjestaju/AdnaMujic/CodeMetrics.png)

* **Raspisane putanje u kontrolom grafu:**

  Ručni proračun: V(G) = E − N + 2P = 44 − 33 + 2 × 1 = 13.

| Putanja | Opis | Čvorovi sa CFG-a |
| :--- | :--- | :--- |
| P1 | Tutor ne postoji. | 1 → 2 → 4 → 33 |
| P2 | Korisnik postoji, ali nema ulogu tutora. | 1 → 2 → 3 → 4 → 33 |
| P3 | Tutor nema recenzija ni dostupnih termina, a pohranjena prosječna ocjena je ispravna. | 1 → 2 → 3 → 5 → 6 → 8 → 9 → 11 → 12 → 19 → 20 → 28 → 29 → 31 → 32 → 33 |
| P4 | Tutor nema recenzija, ali je potrebno ažurirati pohranjenu prosječnu ocjenu. | 1 → 2 → 3 → 5 → 6 → 8 → 9 → 10 → 11 → 12 → 19 → 20 → 28 → 29 → 31 → 32 → 33 |
| P5 | Tutor ima jednu recenziju, student postoji i njegovo ime nije null. | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 11 → 12 → 13 → 14 → 16 → 18 → 12 → 19 → 20 → 28 → 29 → 30 → 32 → 33 |
| P6 | Student koji je ostavio recenziju nije pronađen. | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 11 → 12 → 13 → 15 → 16 → 17 → 18 → 12 → 19 → 20 → 28 → 29 → 30 → 32 → 33 |
| P7 | Student postoji, ali je njegovo ime null. | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 11 → 12 → 13 → 14 → 16 → 17 → 18 → 12 → 19 → 20 → 28 → 29 → 30 → 32 → 33 |
| P8 | Tutor ima više recenzija, pa se foreach petlja izvršava više puta. | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 11 → 12 → 13 → 14 → 16 → 18 → 12 → 13 → 14 → 16 → 18 → 12 → 19 → 20 → 28 → 29 → 30 → 32 → 33 |
| P9 | Dostupan termin nema dodijeljen predmet. | 1 → 2 → 3 → 5 → 6 → 8 → 9 → 11 → 12 → 19 → 20 → 21 → 20 → 28 → 29 → 31 → 32 → 33 |
| P10 | Dostupan termin ima dodijeljen postojeći predmet. | 1 → 2 → 3 → 5 → 6 → 8 → 9 → 11 → 12 → 19 → 20 → 21 → 22 → 23 → 25 → 27 → 20 → 28 → 29 → 31 → 32 → 33 |
| P11 | Termin ima dodijeljen ID predmeta, ali predmet nije pronađen. | 1 → 2 → 3 → 5 → 6 → 8 → 9 → 11 → 12 → 19 → 20 → 21 → 22 → 24 → 25 → 26 → 27 → 20 → 28 → 29 → 31 → 32 → 33 |
| P12 | Predmet postoji, ali je njegov naziv null. | 1 → 2 → 3 → 5 → 6 → 8 → 9 → 11 → 12 → 19 → 20 → 21 → 22 → 23 → 25 → 26 → 27 → 20 → 28 → 29 → 31 → 32 → 33 |
| P13 | Prva provjera postojanja recenzija vraća False, a druga True. | 1 → 2 → 3 → 5 → 6 → 8 → 9 → 11 → 12 → 19 → 20 → 28 → 29 → 30 → 32 → 33 |

P13 je strukturno moguća, ali neizvodiva jer se lista recenzija ne mijenja između dvije Any() provjere; izvodivost P7 i P12 zavisi od ograničenja modela i baze. Zbog petlji broj mogućih putanja nije konačan, pa su prikazane reprezentativne putanje.


### 1.3. Diskusija kvaliteta koda

Ciklomatska kompleksnost metode iznosi 15 prema IDE alatu, što ukazuje na povećanu složenost grananja i otežano testiranje. Indeks održavanja od 42 i spregnutost klasa (Class Coupling) od 32 ukazuju na prostor za poboljšanje održivosti, posebno zato što metoda objedinjuje dohvat podataka, obradu recenzija, izračunavanje prosječne ocjene i pripremu modela za prikaz. Eliminacijom redundantnih izračunavanja, optimizacijom upita prema bazi i izdvajanjem odgovornosti u pomoćne metode moguće je unaprijediti performanse, čitljivost i testabilnost koda.

---


## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `6e7ec49`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | Svi testovi iz klase `ProfilWhiteBoxTests` (TC-01–TC-18) |
| **Branch (Decision) coverage** | Da | / | Svi testovi iz klase `ProfilWhiteBoxTests` (TC-01–TC-18) |
| **Condition coverage** | Da | / | `Profil_NepostojeciTutor_VracaNotFound`, `Profil_KorisnikNijeTutor_VracaNotFound`, `Profil_ValidanTutorBezPodataka_VracaPrazanModel`, `Profil_FilterTermina_ProvjeravaSvakiUslov` |
| **MCDC coverage** | Da | / | `Profil_NepostojeciTutor_VracaNotFound`, `Profil_KorisnikNijeTutor_VracaNotFound`, `Profil_ValidanTutorBezPodataka_VracaPrazanModel`, `Profil_FilterTermina_ProvjeravaSvakiUslov` |
| **Loop coverage** | Da | / | `Profil_ValidanTutorBezPodataka_VracaPrazanModel`, `Profil_RecenzijaSaStudentom_VracaImeStudenta`, `Profil_ViseRecenzija_RacunaProsjekISortira`, `Profil_TerminSaPredmetom_DodajeNazivUDictionary`, `Profil_ViseTermina_SortiraIPopunjavaDictionary` |
| **Data flow coverage** | Da | / | `Profil_NeispravnaProsjecnaOcjena_AzuriraTutora`, `Profil_ViseRecenzija_RacunaProsjekISortira`, `Profil_ViseTermina_SortiraIPopunjavaDictionary`, `Profil_ViseTutora_VracaSamoPripadajucePodatke` |
| **Path coverage** | Ne (potpuna pokrivenost) | Zbog dvije foreach petlje broj mogućih putanja nije ograničen fiksnim brojem. Putanja P13 je neizvodiva zbog zavisnosti dvije Any() provjere. Implementirani su testovi reprezentativnih putanja i simuliranih defanzivnih slučajeva. | TC-01–TC-12 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Profil_NepostojeciTutor_VracaNotFound` | id = "nepostojeci" | NotFoundResult (404) | P1: 1 → 2 → 4 → 33 |
| **TC-02** | `Profil_KorisnikNijeTutor_VracaNotFound` | id = "student", Uloga.Student | NotFoundResult (404) | P2: 1 → 2 → 3 → 4 → 33 |
| **TC-03** | `Profil_ValidanTutorBezPodataka_VracaPrazanModel` | Validan tutor, 0 recenzija, 0 termina, prosječna ocjena 0 | ViewResult, prazne liste, prosjek 0, bez ažuriranja tutora | P3 |
| **TC-04** | `Profil_NeispravnaProsjecnaOcjena_AzuriraTutora` | Validan tutor, pohranjena ocjena 4, 0 recenzija | Prosjek 0, UpdateAsync pozvan jednom | P4, 9 → 10 → 11 |
| **TC-05** | `Profil_RecenzijaSaStudentom_VracaImeStudenta` | Jedna recenzija, ocjena 4, student Adna | Prosjek 4, ime studenta Adna | P5 |
| **TC-06** | `Profil_StudentNijePronadjen_KoristiZadanoIme` | Jedna recenzija, student ne postoji | Ime studenta "Student" | P6 |
| **TC-07** | `Profil_StudentBezImena_KoristiZadanoIme` | Student postoji, simulirano Ime = null | Ime studenta "Student" | P7 |
| **TC-08** | `Profil_ViseRecenzija_RacunaProsjekISortira` | Dvije recenzije, ocjene 3 i 5, različiti datumi | Prosjek 4, dvije recenzije sortirane opadajuće | P8, više iteracija petlje recenzija |
| **TC-09** | `Profil_TerminBezPredmeta_NeDodajeUDictionary` | Slobodan budući termin, idPredmeta = null | Jedan dostupan termin, prazan Dictionary | P9, 20 → 21 → 20 |
| **TC-10** | `Profil_TerminSaPredmetom_DodajeNazivUDictionary` | Slobodan budući termin, predmet Matematika | Dictionary s nazivom Matematika | P10 |
| **TC-11** | `Profil_NepostojeciPredmet_KoristiZadanuOznaku` | Termin, idPredmeta = 99999 | Dictionary s vrijednošću "—" | P11 |
| **TC-12** | `Profil_PredmetBezNaziva_KoristiZadanuOznaku` | Predmet postoji, simulirano naziv = null | Dictionary s vrijednošću "—" | P12 |
| **TC-13** | `Profil_FilterTermina_ProvjeravaSvakiUslov` | Isti tutor = true, budući = true, slobodan = true | Jedan dostupan termin | Čvor 19, predikat T/T/T; ulazak u petlju 20 |
| **TC-14** | `Profil_FilterTermina_ProvjeravaSvakiUslov` | Isti tutor = false, budući = true, slobodan = true | Nema dostupnih termina | Čvor 19, predikat F/T/T; 20 → 28 |
| **TC-15** | `Profil_FilterTermina_ProvjeravaSvakiUslov` | Isti tutor = true, budući = false, slobodan = true | Nema dostupnih termina | Čvor 19, predikat T/F/T; 20 → 28 |
| **TC-16** | `Profil_FilterTermina_ProvjeravaSvakiUslov` | Isti tutor = true, budući = true, slobodan = false | Nema dostupnih termina | Čvor 19, predikat T/T/F; 20 → 28 |
| **TC-17** | `Profil_ViseTermina_SortiraIPopunjavaDictionary` | Dva slobodna buduća termina, Matematika i Fizika | Dva sortirana termina, dvije stavke u Dictionary | 20 → 21 → 22 → 23 → 25 → 27 → 20, više iteracija |
| **TC-18** | `Profil_ViseTutora_VracaSamoPripadajucePodatke` | Dva tutora, različiti predmeti i recenzije, ocjene 5 i 1 | Samo pripadajući predmet i recenzija, prosjek 5, ažuriranje tutora | Čvorovi 5–10, obrada recenzija i kreiranje modela 32 |

Oznake P1–P12 odgovaraju detaljno raspisanim putanjama iz poglavlja 1.2. Testovi TC-07 i TC-12 simuliraju defanzivne null scenarije u memoriji, bez pohranjivanja nevalidnih vrijednosti u bazu.

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**

![Rezultati white-box testova](../dodatak_izvjestaju/AdnaMujic/WhiteBox/WhiteBoxTests.png)

![Pokrivenost koda](../dodatak_izvjestaju/AdnaMujic/WhiteBox/CodeCoverage.png)

18/18 uspješnih testova; Coverlet: 100% pokrivenosti linija (pokazatelj statement coverage) i 100% pokrivenosti grana instrumentiranog direktnog toka metode Profil (MoveNext). Condition, MC/DC, Loop i Data Flow provjereni su dizajnom testnih scenarija, bez automatskog mjerenja njihovih zasebnih procenata.

[TRX rezultati](../dodatak_izvjestaju/AdnaMujic/WhiteBox/ProfilWhiteBox.trx) · [Cobertura izvještaj](../dodatak_izvjestaju/AdnaMujic/WhiteBox/coverage.cobertura.xml)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** Stopwatch, GC.GetTotalAllocatedBytes i MSTest. Za svaku metodu izvršeno je 50 pripremnih i 1000 mjerenih iteracija u Release konfiguraciji, koristeći EF Core InMemory bazu; u tabeli su prosječno vrijeme i alocirana memorija po pozivu (alokacije na nivou procesa).

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline – Profil** | `9705fe8` | Početno stanje metode bez optimizacija. | 3,7591 ms | 795.692,77 B | 15 | 43 (ponovljeno mjerenje) |
| **1. Eliminacija redundantnog računanja – Profil1** | `1ca1904` | Uklonjeno je ponovno računanje prosječne ocjene korištenjem prethodno izračunate vrijednosti. | 4,1860 ms | 798.130,52 B | 14 | 44 |
| **2. Projekcija podataka – Profil2** | `13ca510` | Primjenom Select prije ToListAsync dohvaćaju se samo potrebni identifikatori predmeta. | 4,1276 ms | 794.489,67 B | 14 | 44 |
| **3. Eliminacija N+1 upita – Profil3** | `d920b38` | Pojedinačni dohvat studenata i predmeta unutar petlji zamijenjen je grupnim dohvatom i Dictionary kolekcijama. | 2,2012 ms | 237.900,30 B | 15 | 39 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `d920b38`

**Kratka analiza:**

Najznačajnije poboljšanje ostvareno je eliminacijom N+1 upita, pri čemu je u zajedničkom mjerenju vrijeme izvršavanja smanjeno za 80,73%, a alocirana memorija za 71,11% u odnosu na originalnu metodu. Prve dvije optimizacije pojednostavile su kod, dok je treća povećala broj operacija potrebnih za pripremu Dictionary kolekcija, zbog čega je indeks održavanja smanjen sa 43 na 39, uz nepromijenjenu konačnu ciklomatsku kompleksnost od 15. Razlike između pojedinačnih i zajedničkih mjerenja ukazuju na varijabilnost izvršnog okruženja, JIT kompilacije i upravljanja memorijom. Rezultati predstavljaju mjerenja u EF Core InMemory okruženju sa alokacijama na nivou procesa, a ne direktna mjerenja performansi produkcijske MySQL baze.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `e3563f5`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Routine Level Refactorings – Extract a routine (slajdovi 24–25) | Metoda Profil3 podijeljena je na šest pomoćnih metoda sa jasno definisanim odgovornostima. |
| **2.** | Rename Variable | Data Level Refactorings – Rename a variable with a clearer or more informative name (slajdovi 18–19) | Uvedeni su opisniji nazivi varijabli i parametara, poput tutorId, imenaStudenata, naziviPredmeta i prosjecnaOcjena. |
| **3.** | Replace Magic Literal | Data Level Refactorings – Replace a magic number with a named constant (slajdovi 18–19) | String literali "Student" i "—" zamijenjeni su imenovanim konstantama podrazumijevanoIme i podrazumijevaniNaziv. |
| **4.** | Simplify Algorithm | Routine Level Refactorings – Substitute a simple algorithm for a complex algorithm (slajdovi 24–25) | Eksplicitne petlje za formiranje kolekcija pojednostavljene su korištenjem LINQ metoda Select, Where i ToDictionary. |
| **5.** | Encapsulation | Class Interface Refactorings – Hide routines that are not intended to be used outside the class (slajd 28) | Pomoćne metode deklarisane su kao private, jer predstavljaju interne detalje implementacije klase TutorController. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 15 | 3 | -12 |
| **Broj linija koda (LOC)** | 111 | 35 | -76 |
| **Indeks održavanja (MI)** | 39 | 58 | +19 |

**Screenshot finalnog stanja Code Metrics alata:**

![Finalne metrike](../dodatak_izvjestaju/AdnaMujic/Refactoring/CodeMetrics_Finalno.png)

### 4.3. Zaključak o refaktoringu

Refaktorisanjem je ciklomatska kompleksnost glavne metode smanjena sa 15 na 3, dok je indeks održavanja povećan sa 39 na 58. Izdvajanjem odgovornosti u pomoćne metode poboljšane su čitljivost, organizacija i mogućnost održavanja koda, uz očuvanje optimizacija iz prethodnih faza. Funkcionalna ispravnost u definisanim scenarijima potvrđena je uspješnim izvršavanjem svih 18 regresijskih testova nakon refaktoringa.