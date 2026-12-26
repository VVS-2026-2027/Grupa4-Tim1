# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Amna Đip
* **Broj indeksa:** 19600
* **Tim / Grupa:** Grupa4 Tim1
* **Analizirana metoda:** SystemManagerController.VerifikujTutora(string id)



## 0\. Proširenje metode

Metoda SystemManagerController.VerifikujTutora(string id) nije proširivana jer već ima ciklomatsku kompleksnost iznad minimalnih 7 ($V(G) = 10$ ručno, bez brojanja lambda izraza), sadrži višestruke if iskaze, foreach petlju i rad sa JSON deserializacijom i bazom podataka.

## 1\. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** a960f5d

### 1.1. Poređenje ručnog proračuna i IDE alata

|Metrika|Ručni proračun|Rezultat IDE alata (Code Metrics)|Napomena / Razlika|
|-|:-:|:-:|-|
|**Ciklomatska kompleksnost ($V(G)$)**|10|12|Razlika nastaje jer Visual Studio broji dodatne tačke grananja unutar async/await stanja, ??= operatora ili \&\& uslova u lambda izrazima.|
|**Broj linija koda (LOC)**|56|56|-|
|**Indeks održavanja (MI)**|46|46|-|
|**Dubina nasljeđivanja / Coupling**|-|- / 25|Class Coupling je 25 na nivou metode; Depth of Inheritance se prikazuje na nivou klase.|

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**
![Kontrolni graf](../dodatak_izvjestaju/amna_djip/kontrolniGraf.jpeg)
* **Screenshot IDE Code Metrics alata:** 
![IDE Code Metrics](../dodatak_izvjestaju/amna_djip/CodeMetrics.png)
* **Raspisane putanje u kontrolom grafu:** 

&#x09;*P1 (TC-02 / TC-03): 1 -> 2 -> 3 - korisnik ne postoji ili nema ulogu tutora (vraća NotFoundResult).*

&#x09;*P2 (TC-04): 1 -> 2 -> 4 -> 5 -> 11 -> 15 - validan tutor, PredmetiNaCekanjuJson je null i nema pojedinačnog predmeta.*

&#x09;*P3 (TC-05): 1 -> 2 -> 4 -> 5 -> 6 -> 10 -> 11 -> 15 - validan tutor, JSON je "null" (prazna lista), nema pojedinačnog predmeta.*

&#x09;*P4 (TC-06): 1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 7 -> 8 -> 9 -> 10 -> 11 -> 15 - validan tutor, JSON lista sadrži postojeći i novi predmet (dodaje se samo novi), nema pojedinačnog predmeta.*

&#x09;*P5 (TC-07): 1 -> 2 -> 4 -> 5 -> 11 -> 12 -> 14 -> 15 - validan tutor, JSON lista je prazna, a pojedinačni predmet već postoji u bazi.*

&#x09;*P6 (TC-01): 1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 - validan tutor, prolazak kroz sve iteracije JSON liste i dodavanje pojedinačnog predmeta.*

### 1.3. Diskusija kvaliteta koda

**Kratka analiza (maksimalno 3 rečenice):** Ciklomatska kompleksnost metode iznosi 12 (prema IDE alatu), što je iznad praga od 7 i ukazuje na umjereno visoku složenost grananja i otežano održavanje. Indeks održavanja od 46 i visoka spregnutost klasa (Class Coupling = 25) potvrđuju da metoda kombinuje previše odgovornosti, uključujući JSON deserializaciju, provjeru uloge i više upita ka bazi podataka. Iako je tok izvršavanja jasan, metoda se može značajno pojednostaviti i učiniti lakšom za testiranje izdvajanjem pomoćnih metoda u kasnijoj fazi refaktoringa.



## 2\. White-box testiranje

**Git commit hash sa implementiranim testovima:** 45dce52

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

|Tehnika testiranja|Primjenjiva? (Da/Ne)|Obrazloženje (ako nije primjenjiva)|Naziv unit test metoda u kodu|
|-|:-:|-|:-:|
|**Statement coverage**|Da|/|VerifikujTutora\_ValidanTutor\_VerifikujeIDodajePredmete,<br />VerifikujTutora\_NepostojeciTutor\_VracaNotFound, VerifikujTutora\_KorisnikNijeTutor\_VracaNotFound, VerifikujTutora\_NullJsonINemaPojedinacnogPredmeta\_VerifikujeTutora, VerifikujTutora\_JsonNullLista\_NeDodajePredmeteIResetujeJson, VerifikujTutora\_JsonSaPostojecimPredmetom\_NeDupliraPredmete, VerifikujTutora\_PojedinacniPredmetVecPostoji\_NeDupliraIResetujeId|
|**Branch (Decision) coverage**|Da|/|Sve navedene metode pokrivaju True/False grane svih if uslova i foreach petlje.|
|**Condition coverage**|Da|/|VerifikujTutora\_NepostojeciTutor\_VracaNotFound, VerifikujTutora\_KorisnikNijeTutor\_VracaNotFound, VerifikujTutora\_NullJsonINemaPojedinacnogPredmeta\_VerifikujeTutora, VerifikujTutora\_ValidanTutor\_VerifikujeIDodajePredmete|
|**MCDC coverage**|Da|/|VerifikujTutora\_NepostojeciTutor\_VracaNotFound, VerifikujTutora\_KorisnikNijeTutor\_VracaNotFound, VerifikujTutora\_NullJsonINemaPojedinacnogPredmeta\_VerifikujeTutora, VerifikujTutora\_ValidanTutor\_VerifikujeIDodajePredmete|
|**Loop coverage**|Da|/|VerifikujTutora\_JsonNullLista\_NeDodajePredmeteIResetujeJson, VerifikujTutora\_ValidanTutor\_VerifikujeIDodajePredmete, VerifikujTutora\_JsonSaPostojecimPredmetom\_NeDupliraPredmete|
|**Data flow coverage**|Da|/|VerifikujTutora\_ValidanTutor\_VerifikujeIDodajePredmete, VerifikujTutora\_NullJsonINemaPojedinacnogPredmeta\_VerifikujeTutora, VerifikujTutora\_PojedinacniPredmetVecPostoji\_NeDupliraIResetujeId|
|**Path coverage**|Ne|Zbog foreach petlje broj mogućih puteva izvršavanja je neograničen (zavisi od dužine JSON liste).||

### 2.2. Dizajnirani testni slučajevi (Pregled)

|ID testa|Naziv unit test metode u kodu|Ulazni parametri|Očekivani izlaz / ponašanje|Koju granu / putanju pokriva (čvorovi sa CFG-a)|
|-|-|-|-|-|
|**TC-01**|VerifikujTutora\_ValidanTutor\_VerifikujeIDodajePredmete|id = "tutor-1", Uloga.Tutor, PredmetiNaCekanjuJson = "\[1, 2]", PredmetNaCekanjaId = 3|RedirectToAction("ZahtjeviZaVerifikaciju"), VerifikovanTutor = true, JSON = "\[]", PredmetNaCekanjaId = null, dodana 3 zapisa|1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15|
|**TC-02**|VerifikujTutora\_NepostojeciTutor\_VracaNotFound|id = "nepostojeci", \_userManager.FindByIdAsync vraća null|NotFoundResult (404)|1 -> 2 -> 3|
|**TC-03**|VerifikujTutora\_KorisnikNijeTutor\_VracaNotFound|id = "admin-1", korisnik postoji ali ima Uloga.SystemManager|NotFoundResult (404)|1 -> 2 -> 3|
|**TC-04**|VerifikujTutora\_NullJsonINemaPojedinacnogPredmeta\_VerifikujeTutora|id = "tutor-1", Uloga.Tutor, PredmetiNaCekanjuJson = null, PredmetNaCekanjaId = null|RedirectToAction("ZahtjeviZaVerifikaciju"), VerifikovanTutor = true, JSON = "\[]", dodano 0 zapisa|1 -> 2 -> 4 -> 5 -> 11 -> 15|
|**TC-05**|VerifikujTutora\_JsonNullLista\_NeDodajePredmeteIResetujeJson|id = "tutor-1", Uloga.Tutor, PredmetiNaCekanjuJson = "null", PredmetNaCekanjaId = null|RedirectToAction("ZahtjeviZaVerifikaciju"), VerifikovanTutor = true, JSON = "\[]", dodano 0 zapisa|1 -> 2 -> 4 -> 5 -> 6 -> 10 -> 11 -> 15|
|**TC-06**|VerifikujTutora\_JsonSaPostojecimPredmetom\_NeDupliraPredmete|id = "tutor-1", Uloga.Tutor, PredmetiNaCekanjuJson = "\[1, 2]", PredmetNaCekanjaId = null (predmet 1 već postoji u bazi)|RedirectToAction("ZahtjeviZaVerifikaciju"), JSON = "\[]", dodan samo predmet 2 (ukupno 2 zapisa)|1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 7 -> 8 -> 9 -> 10 -> 11 -> 15|
|**TC-07**|VerifikujTutora\_PojedinacniPredmetVecPostoji\_NeDupliraIResetujeId|id = "tutor-1", Uloga.Tutor, PredmetiNaCekanjuJson = "\[]", PredmetNaCekanjaId = 3 (predmet 3 već postoji u bazi)|RedirectToAction("ZahtjeviZaVerifikaciju"), PredmetNaCekanjaId = null, bez duplikata (ukupno 1 zapis)|1 -> 2 -> 4 -> 5 -> 11 -> 12 -> 14 -> 15|

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**

![White-box testovi i pokrivenost](../dodatak_izvjestaju/amna_djip/white-box_testovi_i_pokrivenost.png)
![Pokrivenost koda 1](../dodatak_izvjestaju/amna_djip/pokrivenost_kod.png)
![Pokrivenost koda 2](../dodatak_izvjestaju/amna_djip/pokrivenost_kod2.png)



## 3\. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** System.Diagnostics.Stopwatch (vrijeme izvršavanja) i GC.GetAllocatedBytesForCurrentThread() (alocirana memorija) — 1000 iteracija mjerenja nakon 50 warmup iteracija.



### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

|Faza / Tehnika tuninga|Git Commit Hash|Opis izmjene (1 rečenica)|Vrijeme izvršavanja ($\\mu s$ / $ms$)|Alocirana memorija (B / KB)|McCabe ($V(G)$)|Indeks održavanja (MI)|
|-|:-:|-|:-:|:-:|:-:|:-:|
|**0. Baseline (prije tuninga)**|bc6cb7d|Početno stanje metode|50,10us|4,47KB|12|46|
|**1. Batch upit + HashSet**|1f80726|Zamjena N+1 upita (AnyAsync u petlji) jednim batch upitom u HashSet radi brže provjere duplikata i učitavanja postojećih predmeta samo ako postoje novi za dodavanje|57,76us|4,49KB|12|46|
|**2. Objedinjavanje lista**|04d044e|Objedinjavanje JSON liste predmeta i pojedinačnog predmeta na čekanju u jednu listu (zaDodavanje) kako bi se uklonilo dupliranje koda i provjera duplikata izvršila u jednoj petlji.|102,86us|4,52KB|10|47|
|**3. Dekompozicija metode + LINQ Except**|9bf2c88|Dekompozicija metode izdvajanjem logike za prikupljanje predmeta u pomoćnu metodu IzdvojiPredmeteNaCekanju i zamjena ručnog HashSet grananja sa LINQ .Distinct().Except() radi smanjenja McCabe kompleksnosti i povećanja čitljivosti (MI).|83,40us|4,50KB|5|53|

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** 9bf2c88

**Kratka analiza (maksimalno 4 rečenice):** Vrijeme izvršavanja je osciliralo između 50,10 µs i 102,86 µs zbog rada na malom uzorku i varijacija procesora, dok je memorija ostala stabilna (4,47–4,52 KB). Eliminacija N+1 upita i objedinjavanje lista ipak osiguravaju bolju skalabilnost kod većeg broja predmeta. Najveći napredak je u kvalitetu koda: uklanjanjem dupliranja McCabe je pao sa 12 na 10, a MI porastao sa 46 na 47. Dekompozicijom metode i korištenjem LINQ-a u finalnoj verziji McCabe je smanjen na 5, a MI je porastao na 53.


## 4\. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** 75e7772

### 4.1. Pregled refaktoring koraka po checklisti

|Redni br.|Naziv refaktoring tehnike|Stavka iz checkliste (Predavanje 8-1)|Kratki opis promjene u kodu|
|:-:|-|-|-|
|**1.**|Extract Method|Stavka 2 - Rutina je preduga|Izdvojena logika za dodavanje novih predmeta u bazu u zasebnu metodu DodajNovePredmeteAsync, uz korištenje AddRange|
|**2.**|Replace Magic Number Literal with Constant|Stavka 1 - Zamijeniti magične brojeve/string literale imenovanom konstantom|Uvedena konstanta PraznaJsonLista = "\[]" umjesto ponavljanja literalnog stringa u provjerama i dodjelama.|
|**3.**|Decompose Conditional|Stavka 2 - Pomjeriti kompleksni logički izraz u dobro imenovanu logičku funkciju|Provjera postojanja i uloge tutora izdvojena u pomoćnu metodu JeValidanTutor(tutor) radi veće čitljivosti i nižeg McCabe-a.|

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

|Metrika (Code Metrics)|Poslije Code Tuninga (Faza 3)|Poslije Refaktoringa (Faza 4)|Promjena ($\\Delta$)|
|-|:-:|:-:|:-:|
|**Ciklomatska kompleksnost ($V(G)$)**|5|3|-2|
|**Broj linija koda (LOC)**|35|21|-14|
|**Indeks održavanja (MI)**|53|59|+6|

**Screenshot finalnog stanja Code Metrics alata:**
![Code Metrics poslije refaktorizacije](../dodatak_izvjestaju/amna_djip/CodeMetrics_refaktorizacija.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza (maksimalno 3 rečenice):** Primijenjeni refaktoring koraci značajno su poboljšali čitljivost i modularnost koda izdvajanjem logike u jasno imenovane metode te eliminacijom ponovljenog string literala uvođenjem konstante PraznaJsonLista. Dekompozicijom složenih uslova i skraćivanjem glavnih metoda smanjena je ciklomatika (McCabe kompleksnost) i broj linija po metodi (LOC), čime je kod postao lakši za razumijevanje i testiranje. Time je uklonjen tehnički dug bez promjene vanjskog ponašanja sistema, što buduće izmjene čini sigurnijim i jeftinijim za održavanje.

