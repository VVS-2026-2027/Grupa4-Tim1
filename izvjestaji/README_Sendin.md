# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Sendin Pašović
* **Broj indeksa:** 19656
* **Tim / Grupa:** Grupa4-Tim1
* **Analizirana metoda:** `[TutorController.Dashboard()]` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. 

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `[fdbdd03]`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `[12]` | `[18]` | `[ne znam]` |
| **Broj linija koda (LOC)** | - | `[79]` | - |
| **Indeks održavanja (MI)** | - | `[41]` | - |
| **Dubina nasljeđivanja / Coupling** | - | `[32]` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![](../dodatak_izvjestaju/Sendin_Pasovic/ciklKomp.jpg)
* **Screenshot IDE Code Metrics alata:**
  ![](../dodatak_izvjestaju/Sendin_Pasovic/scrCodeMetrics.png)
* **Raspisane putanje u kontrolom grafu:** *(Iz nacrtanog kontrolnog grafa raspisati sve moguće putanje izvršenja koda na osnovu kojih će u nastavku biti kreirani testni slučajevi)* 
 1. Putanje prijave i verifikacije

Putanja izvršenja | Očekivani rezultat
--- | ---
Početak -> korisnik ne postoji -> Redirect | Preusmjeravanje na Home
Početak -> korisnik postoji -> nije tutor -> Redirect | Preusmjeravanje na Home
Početak -> korisnik postoji -> tutor -> nije verifikovan -> View | Prikazuje se VerifikacijaNaCekanju
Početak -> korisnik postoji -> tutor -> verifikovan -> nastavak | Nastavlja se učitavanje dashboarda

 2. Putanje kroz petlju termina

Oznaka V predstavlja putanju: Početak -> korisnik postoji -> tutor -> verifikovan
Oznaka F predstavlja izlazak iz petlje i nastavak obrade transakcija.

Putanja izvršenja | Očekivani rezultat
--- | ---
V -> nema termina -> F | Lista detalja termina ostaje prazna
V -> termin postoji -> ima ID predmeta -> predmet pronađen -> ID studenta postoji -> student pronađen -> dodaj detalje | Dodaju se naziv predmeta i ime studenta
V -> termin postoji -> ima ID predmeta -> predmet pronađen -> ID studenta postoji -> student nije pronađen -> dodaj detalje | Naziv predmeta postoji, ime studenta je null
V -> termin postoji -> ima ID predmeta -> predmet pronađen -> nema ID studenta -> dodaj detalje | Naziv predmeta postoji, ime studenta je null
V -> termin postoji -> ima ID predmeta -> predmet nije pronađen -> ID studenta postoji -> student pronađen -> dodaj detalje | Naziv predmeta je null, ime studenta postoji
V -> termin postoji -> ima ID predmeta -> predmet nije pronađen -> ID studenta postoji -> student nije pronađen -> dodaj detalje | Oba podatka su null
V -> termin postoji -> ima ID predmeta -> predmet nije pronađen -> nema ID studenta -> dodaj detalje | Oba podatka su null
V -> termin postoji -> nema ID predmeta -> ID studenta postoji -> student pronađen -> dodaj detalje | Naziv predmeta je null, ime studenta postoji
V -> termin postoji -> nema ID predmeta -> ID studenta postoji -> student nije pronađen -> dodaj detalje | Oba podatka su null
V -> termin postoji -> nema ID predmeta -> nema ID studenta -> dodaj detalje | Oba podatka su null

Nakon dodavanja detalja program se vraća na provjeru postoji li sljedeći termin. Putanje se ponavljaju dok postoje termini.

 3. Putanje filtriranja transakcija

Posmatramo uslove iz Where izraza za jednu transakciju.

Putanja izvršenja | Očekivani rezultat
--- | ---
Transakcija -> tutor ID ne odgovara | Transakcija se izostavlja
Transakcija -> tutor ID odgovara -> plaćanje nije uspješno | Transakcija se izostavlja
Transakcija -> tutor ID odgovara -> plaćanje uspješno -> iznos nije veći od 0 | Transakcija se izostavlja
Transakcija -> tutor ID odgovara -> plaćanje uspješno -> iznos veći od 0 -> godina ne odgovara | Transakcija se izostavlja
Transakcija -> tutor ID odgovara -> plaćanje uspješno -> iznos veći od 0 -> godina odgovara | Transakcija ulazi u obračun zarade

 4. Putanje kroz provjeru null vrijednosti

Putanja izvršenja | Očekivani rezultat
--- | ---
Cijena po satu postoji -> postavi cijenu | Koristi se postojeća cijena
Cijena po satu je null -> postavi 0 | Cijena je 0
Prosječna ocjena postoji -> postavi ocjenu | Koristi se postojeća ocjena
Prosječna ocjena je null -> postavi 0 | Ocjena je 0
Broj održanih časova postoji -> napravi model | Koristi se postojeći broj časova
Broj održanih časova je null -> napravi model | Broj časova je 0

5. Završna putanja

Putanja izvršenja | Očekivani rezultat
--- | ---
V -> obradi termine -> filtriraj transakcije -> izračunaj mjesečnu zaradu -> izračunaj godišnju zaradu -> postavi ViewBag -> napravi model -> View | Prikazuje se Tutor Dashboard
### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `[Metoda `Dashboard()` ima ciklomatsku kompleksnost 18, što premašuje uobičajeni prag od 10 i znači da je za pokrivanje svih putanja izvršavanja potrebno najmanje 18 testnih slučajeva. Visoka spregnutost klasa (32) i indeks održivosti od 41 (znatno niži od npr. 85 kod konstruktora) pokazuju da metoda radi previše stvari odjednom: provjera uloge, dohvat termina, obračun zarade i popunjavanje modela. Zbog direktnih zavisnosti od `UserManager`, `ApplicationDbContext` i `DateTime.Now`, metodu je teško izolovano testirati i održavati.]`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `[a960f5d]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da]` | `[npr. /]` | Dashboard_BezTerminaITransakcija_VracaNulteIznose() |
| **Branch (Decision) coverage** | `[Da]` | `[npr. /]` | Dashboard_NemaKorisnika_VracaHome() |
| **Condition coverage** | `[Da]` | `[npr. Nema složenih uslova ili primijenjeno]` | Dashboard_Student_VracaHome() |
| **MCDC coverage** | `[Da]` | `[npr. Nema složenih uslova ili primijenjeno]` | Dashboard_FilterTermina_ProvjeravaObaUslova() |
| **Loop coverage** | `[Da]` | `[npr. Nema petlji]` | Dashboard_BezTerminaITransakcija_VracaNulteIznose()|
| **Data flow coverage** | `[Da]` | `[npr. Nema složenih uslova ili primijenjeno]` | Dashboard_JedanTermin_PopunjavaDetalje() |
| **Path coverage** | `[Ne]` | `[Primjenjena djelimično kroz dosadašnje testove, ali ne u cjelosti zbog petlje i više grananja koje skupa stvaraju veliki broj kombinacija]` | - |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Dashboard_NemaKorisnika_VracaHome()` | `[-]` | `[Index]` | `[1 -> 2 -> 3]` |
| **TC-02** | `Dashboard_Student_VracaHome()` | `[-]` | `[Index]` | `[1 -> 2 -> 4 -> 3]` |
| **TC-03** | `Dashboard_VerifikacijaNijeTrue_VracaCekanje()` | `[false]` | `[VerifikacijaNaCekanju]` | `[1 -> 2 -> 4 -> 5 -> 6]` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![](../dodatak_izvjestaju/Sendin_Pasovic/tests.png)
  ![](../dodatak_izvjestaju/Sendin_Pasovic/codeCoverage.png)

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[BenchmarkDotNet]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[faf4f0e]` | Početno stanje metode | `[1.091 ms]` | `[556.5 KB]` | `[18]` | `[41]` |
| **1. [Minimiziranje rada unutar petlje]** | `[da723bf]` | `[Grupno učitani predmeti i studenti, pa unutar petlje rječnici što smanjuje broj upita ka bazi.]` | `[0.734 ms]` | `[320 KB]` | `[18]` | `[37]` |
| **2. [Jamming (spajanje, fuzija)]** | `[09ee5bd]` | `[Sabirane transakcije jednim prolaskom.]` | `[0.731 ms]` | `[318.69 KB]` | `[19]` | `[38]` |
| **3. [Eliminacija dijelova izraza]** | `[367091d]` | `[Uklonjen je nekorišteni upit za sve predmete i ponovljena provjera uloge.]` | `[0.651 ms]` | `[225 KB]` | `[18]` | `[38]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[367091d]`
 **Kratka analiza (maksimalno 4 rečenice):** `[McCabe metriku se uvećala u Dashboard2(), jer je dodana petlja za obradu transakcija, a opet je vraćena u prvobitno stanje kada se u Dashboard3() uklonilla suvišna provjera uloge. Indeks održavanja je pao za 4 jer da bi se ubrzalo izvršavanje kod je morao biti nešto kompleksniji. da bi se na nečemu dobilo, negdje se mora i izgubiti, a u ovom slučaju 40%-tno ubrzanje izvršavanja i 60%-tno smjanjenje alocirane memorije je vrijedno gubitka MI-a za 4. ]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[npr. Extract Method]` | `[npr. Stavka 4 - Preduga metoda]` | `[Izdvojen blok za validaciju u zasebnu metodu]` |
| **2.** | `[npr. Replace Magic Number]` | `[npr. Stavka 12 - Magični brojevi]` | `[Uvedene konstante za koeficijente]` |
| **3.** | `[...]` | `[...]` | `[...]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[broj]` | `[broj]` | `[npr. -4]` |
| **Broj linija koda (LOC)** | `[broj]` | `[broj]` | `[npr. -12]` |
| **Indeks održavanja (MI)** | `[broj]` | `[broj]` | `[npr. +15]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  `(slika)`

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Kako je refaktoring utjecao na čitljivost i metrike?]`
