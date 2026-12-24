using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Earn_Learn.Controllers;
using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Linq;

namespace Earn_Learn.Tests
{
    [TestClass]
    public class PretraziTutoreTests
    {
        private ApplicationDbContext _context = null!;
        private Mock<UserManager<Korisnik>> _mockUserManager = null!;
        private StudentController _controller = null!;

        private Korisnik _student = null!;
        private Korisnik _tutor = null!;

        [TestInitialize]
        public void Setup()
        {
            _context = TestHelper.CreateInMemoryContext();
            _mockUserManager = TestHelper.CreateMockUserManager();

            _student = new Korisnik
            {
                Id = "student-1",
                Ime = "Amar",
                Prezime = "Amarić",
                Email = "student@test.com",
                Uloga = Uloga.Student,
                StanjeRacuna = 100
            };

            _tutor = new Korisnik
            {
                Id = "tutor-1",
                Ime = "Selma",
                Prezime = "Selmić",
                Email = "tutor@test.com",
                Uloga = Uloga.Tutor,
                CijenaPoSatu = 25,
                ProsjecnaOcjena = 4.8,
                BrojOdrzanihCasova = 10,
                StanjeRacuna = 50,
                VerifikovanTutor = true
            };

            _context.Users.AddRange(_student, _tutor);
            _context.SaveChanges();

            _mockUserManager
                .Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(_student);

            _controller = new StudentController(
                _mockUserManager.Object,
                _context);

            TestHelper.SetupControllerContext(_controller, _student);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _context.Dispose();
        }

        [TestMethod]
        public async Task PretraziTutore_PrazanQuery_VracaPraznuListu()
        {
            // White-box metoda: Branch Coverage
            // Slučaj: query sadrži samo razmake, pa je uslov IsNullOrWhiteSpace true.

            var rezultat = await _controller.PretraziTutore("   ");

            Assert.IsInstanceOfType(rezultat, typeof(JsonResult));

            var jsonResult = (JsonResult)rezultat;
            var lista = jsonResult.Value as List<object>;

            Assert.IsNotNull(lista);
            Assert.AreEqual(0, lista.Count);
        }
        [TestMethod]
        public async Task PretraziTutore_PronadjenTutor_VracaRezultat()
        {
            // White-box metoda: Branch Coverage
            // Slučaj: Unesena je validna pretraga "Selma".
            // Početni if je false i izvršava se ostatak metode.

            var rezultat = await _controller.PretraziTutore("Selma");

            Assert.IsInstanceOfType(rezultat, typeof(JsonResult));

            var jsonResult = (JsonResult)rezultat;

            Assert.IsNotNull(jsonResult.Value);

            var lista = ((IEnumerable<object>)jsonResult.Value).ToList();

            Assert.AreEqual(1, lista.Count);

            var idTutora = lista[0]
                .GetType()
                .GetProperty("id")?
                .GetValue(lista[0])?
                .ToString();

            Assert.AreEqual("tutor-1", idTutora);
        }
        [TestMethod]
        public async Task PretraziTutore_BonusZaDesetCasova_IspravnoRangiraTutore()
        {
            // White-box metoda: Branch Coverage i Boundary Value Analysis.
            // Selma ima 9 časova (uslov >= 10 je false).
            // Amira ima tačno 10 časova (uslov >= 10 je true).

            _tutor.ProsjecnaOcjena = 5.0;
            _tutor.BrojOdrzanihCasova = 9;

            var drugiTutor = new Korisnik
            {
                Id = "tutor-2",
                Ime = "Amira",
                Prezime = "Tutor",
                Uloga = Uloga.Tutor,
                CijenaPoSatu = 20,
                ProsjecnaOcjena = 4.0,
                BrojOdrzanihCasova = 10
            };

            _context.Users.Add(drugiTutor);
            await _context.SaveChangesAsync();

            var rezultat = await _controller.PretraziTutore("a") as JsonResult;

            Assert.IsNotNull(rezultat);

            var lista = ((IEnumerable<object>)rezultat.Value!).ToList();

            Assert.AreEqual(2, lista.Count);

            var prviId = lista[0]
                .GetType()
                .GetProperty("id")?
                .GetValue(lista[0])?
                .ToString();

            Assert.AreEqual("tutor-2", prviId);
        }
        [TestMethod]
        public async Task PretraziTutore_MinimalnaCijena_FiltriraPoGranici()
        {
            // White-box metoda: testiranje uslova filtera.
            // Granične vrijednosti: 25 KM i 25,01 KM.

            // Tutorova cijena je 25 KM – treba biti pronađen.
            var rezultat1 = await _controller.PretraziTutore(
                "Selma", minCijena: 25) as JsonResult;

            Assert.IsNotNull(rezultat1);

            var lista1 = ((IEnumerable<object>)rezultat1.Value!).ToList();

            Assert.AreEqual(1, lista1.Count);

            // Minimalna cijena je 25,01 KM – tutor ne zadovoljava uslov.
            var rezultat2 = await _controller.PretraziTutore(
                "Selma", minCijena: 25.01) as JsonResult;

            Assert.IsNotNull(rezultat2);

            var lista2 = ((IEnumerable<object>)rezultat2.Value!).ToList();

            Assert.AreEqual(0, lista2.Count);
        }

        [TestMethod]
        public async Task PretraziTutore_MaksimalnaCijena_FiltriraPoGranici()
        {
            // White-box metoda: Branch Coverage i Boundary Value Analysis.
            // Selmina cijena je 25 KM.
            // Provjeravamo granicu od 25 KM i vrijednost 24,99 KM.

            // Maksimalna cijena 25 KM – tutor treba biti pronađen.
            var rezultat1 = await _controller.PretraziTutore(
                "Selma", maxCijena: 25) as JsonResult;

            Assert.IsNotNull(rezultat1);

            var lista1 = ((IEnumerable<object>)rezultat1.Value!).ToList();

            Assert.AreEqual(1, lista1.Count);

            // Maksimalna cijena 24,99 KM – tutor ne smije biti pronađen.
            var rezultat2 = await _controller.PretraziTutore(
                "Selma", maxCijena: 24.99) as JsonResult;

            Assert.IsNotNull(rezultat2);

            var lista2 = ((IEnumerable<object>)rezultat2.Value!).ToList();

            Assert.AreEqual(0, lista2.Count);
        }
        [TestMethod]
        public async Task PretraziTutore_MinimalnaOcjena_FiltriraPoGranici()
        {
            // White-box metoda: Branch Coverage i Boundary Value Analysis.
            // Selmina prosječna ocjena je 4.8.

            // Minimalna ocjena 4.8 – tutor treba biti pronađen.
            var rezultat1 = await _controller.PretraziTutore(
                "Selma", minRejting: 4.8) as JsonResult;

            Assert.IsNotNull(rezultat1);

            var lista1 = ((IEnumerable<object>)rezultat1.Value!).ToList();

            Assert.AreEqual(1, lista1.Count);

            // Minimalna ocjena 4.81 – tutor ne zadovoljava uslov.
            var rezultat2 = await _controller.PretraziTutore(
                "Selma", minRejting: 4.81) as JsonResult;

            Assert.IsNotNull(rezultat2);

            var lista2 = ((IEnumerable<object>)rezultat2.Value!).ToList();

            Assert.AreEqual(0, lista2.Count);
        }
        [TestMethod]
        public async Task PretraziTutore_ViseTutora_SortiraOpadajucePoRangu()
        {
            // White-box metoda: Branch Coverage.
            // Provjeravamo ispravnost grananja i sortiranja u Bubble Sort algoritmu.

            var tutor2 = new Korisnik
            {
                Id = "tutor-2",
                Ime = "Amira",
                Prezime = "Amirić",
                Uloga = Uloga.Tutor,
                ProsjecnaOcjena = 4.0,
                BrojOdrzanihCasova = 10,
                CijenaPoSatu = 20
            };

            var tutor3 = new Korisnik
            {
                Id = "tutor-3",
                Ime = "Amina",
                Prezime = "Aminić",
                Uloga = Uloga.Tutor,
                ProsjecnaOcjena = 4.9,
                BrojOdrzanihCasova = 30,
                CijenaPoSatu = 30
            };

            _context.Users.AddRange(tutor2, tutor3);
            await _context.SaveChangesAsync();

            var rezultat = await _controller.PretraziTutore("a") as JsonResult;

            Assert.IsNotNull(rezultat);

            var lista = ((IEnumerable<object>)rezultat.Value!).ToList();

            Assert.AreEqual(3, lista.Count);

            var rangiraniId = lista
                .Select(t => t.GetType()
                    .GetProperty("id")!
                    .GetValue(t)!.ToString())
                .ToList();

            Assert.AreEqual("tutor-3", rangiraniId[0]);
            Assert.AreEqual("tutor-1", rangiraniId[1]);
            Assert.AreEqual("tutor-2", rangiraniId[2]);
        }
        [TestMethod]
        public async Task PretraziTutore_NepostojeciTutor_VracaPraznuListu()
        {
            // White-box metoda: Loop Coverage.
            // Slučaj: Upit je validan, ali nema odgovarajućih tutora.
            // foreach i obje for petlje izvršavaju se nula puta.

            var rezultat = await _controller.PretraziTutore(
                "NepostojeciTutor") as JsonResult;

            Assert.IsNotNull(rezultat);

            var lista = ((IEnumerable<object>)rezultat.Value!).ToList();

            Assert.AreEqual(0, lista.Count);
        }
        [TestMethod]
        public async Task PretraziTutore_ViseOdPetTutora_VracaSamoPet()
        {
            // White-box metoda: Statement Coverage.
            // Slučaj: Pretraga pronalazi više od pet tutora.
            // Provjeravamo ograničenje rezultata na maksimalno pet.

            var dodatniTutori = Enumerable.Range(2, 6)
                .Select(i => new Korisnik
                {
                    Id = $"tutor-{i}",
                    Ime = $"Amira{i}",
                    Prezime = "Test",
                    Uloga = Uloga.Tutor,
                    ProsjecnaOcjena = 4.5,
                    BrojOdrzanihCasova = 15,
                    CijenaPoSatu = 25
                })
                .ToList();

            _context.Users.AddRange(dodatniTutori);
            await _context.SaveChangesAsync();

            var rezultat = await _controller.PretraziTutore("a") as JsonResult;

            Assert.IsNotNull(rezultat);

            var lista = ((IEnumerable<object>)rezultat.Value!).ToList();

            Assert.AreEqual(5, lista.Count);
        }

        [TestMethod]
        public async Task PretraziTutore_PrezimeIPredmet_PronalaziTutore()
        {
            // White-box metoda: Condition Coverage.
            // Provjeravamo granu pretrage po prezimenu i granu pretrage po predmetu.

            var tutor = new Korisnik
            {
                Id = "tutor-prezime",
                Ime = "Tarik",
                Prezime = "Kovac",
                Uloga = Uloga.Tutor,
                CijenaPoSatu = 30,
                ProsjecnaOcjena = 4.6,
                BrojOdrzanihCasova = 5
            };
            var postojeciIdEvi = _context.Predmet
                .Select(p => p.id)
                .ToList();

            int noviPredmetId = postojeciIdEvi.Count == 0
                ? 1
                : postojeciIdEvi.Max() + 1;

            var predmet = new Predmet
            {
                id = noviPredmetId,
                naziv = "Fizika"
            };

            _context.Users.Add(tutor);
            _context.Predmet.Add(predmet);

            _context.KorisnikPredmet.Add(new KorisnikPredmet
            {
                idKorisnika = tutor.Id,
                idPredmeta = predmet.id
            });

            await _context.SaveChangesAsync();

            // Pretraga po prezimenuint noviPredmetId = _context.Predmet
            var rezultatPrezime =
                await _controller.PretraziTutore("Kovac") as JsonResult;

            Assert.IsNotNull(rezultatPrezime);

            var listaPrezime =
                ((IEnumerable<object>)rezultatPrezime.Value!).ToList();

            Assert.AreEqual(1, listaPrezime.Count);

            // Pretraga po predmetu.
            var rezultatPredmet =
                await _controller.PretraziTutore("Fizika") as JsonResult;

            Assert.IsNotNull(rezultatPredmet);

            var listaPredmet =
                ((IEnumerable<object>)rezultatPredmet.Value!).ToList();

            Assert.AreEqual(1, listaPredmet.Count);
        }
        [TestMethod]
        public async Task PretraziTutore_NullCijenaINullOcjena_IspravnoFiltrira()
        {
            // White-box metoda: Branch Coverage i Condition Coverage.
            // Slučaj: Tutor nema definisanu cijenu ni prosječnu ocjenu.

            var tutor = new Korisnik
            {
                Id = "tutor-null",
                Ime = "Nedim",
                Prezime = "Test",
                Uloga = Uloga.Tutor,
                CijenaPoSatu = null,
                ProsjecnaOcjena = null,
                BrojOdrzanihCasova = 0
            };

            _context.Users.Add(tutor);
            await _context.SaveChangesAsync();

            // Minimalna cijena: tutor treba biti isključen.
            var rezultat1 = await _controller.PretraziTutore(
                "Nedim", minCijena: 10) as JsonResult;

            Assert.IsNotNull(rezultat1);

            var lista1 = ((IEnumerable<object>)rezultat1.Value!).ToList();

            Assert.AreEqual(0, lista1.Count);

            // Maksimalna cijena: tutor također treba biti isključen.
            var rezultat2 = await _controller.PretraziTutore(
                "Nedim", maxCijena: 50) as JsonResult;

            Assert.IsNotNull(rezultat2);

            var lista2 = ((IEnumerable<object>)rezultat2.Value!).ToList();

            Assert.AreEqual(0, lista2.Count);

            // Minimalna ocjena: tutor treba biti isključen.
            var rezultat3 = await _controller.PretraziTutore(
                "Nedim", minRejting: 3.0) as JsonResult;

            Assert.IsNotNull(rezultat3);

            var lista3 = ((IEnumerable<object>)rezultat3.Value!).ToList();

            Assert.AreEqual(0, lista3.Count);
        }
        [TestMethod]
        public async Task PretraziTutore_BezDodatnihFiltera_VracaTutora()
        {
            // White-box metoda: Branch Coverage.
            // Slučaj: Sva tri opciona filtera imaju vrijednost null.
            // Lijeva strana uslova filtera je true.

            var tutor = new Korisnik
            {
                Id = "tutor-bez-filtera",
                Ime = "Nedim",
                Prezime = "Test",
                Uloga = Uloga.Tutor,
                CijenaPoSatu = null,
                ProsjecnaOcjena = null,
                BrojOdrzanihCasova = 0
            };

            _context.Users.Add(tutor);
            await _context.SaveChangesAsync();

            var rezultat = await _controller.PretraziTutore("Nedim") as JsonResult;

            Assert.IsNotNull(rezultat);

            var lista = ((IEnumerable<object>)rezultat.Value!).ToList();

            Assert.AreEqual(1, lista.Count);

            var idTutora = lista[0]
                .GetType()
                .GetProperty("id")?
                .GetValue(lista[0])?
                .ToString();

            Assert.AreEqual("tutor-bez-filtera", idTutora);
        }
    }
}