using System.Text.Json;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Mvc;
using Task21Tests.Infrastructure;

namespace Task21Tests.Controllers;

[TestClass]
public sealed class DashboardWhiteBoxTests
{
    private TestFixtureTask21 _fx = null!;

    [TestInitialize]
    public void Initialize() => _fx = new TestFixtureTask21();

    [TestCleanup]
    public void Cleanup() => _fx.Dispose();

    private Korisnik PrijaviTutora()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        _fx.LoginAs(tutor);
        return tutor;
    }

    private void DodajTransakciju(string tutorId, StatusPlacanja status, double iznos, DateTime datum)
    {
        _fx.Db.Transakcija.Add(new Transakcija
        {
            idTutora = tutorId, statusPlacanja = status, iznos = iznos, datumUplate = datum
        });
        _fx.Db.SaveChanges();
    }

    // White box: branch i condition coverage. Korisnik ne postoji, prvi uslov je tačan.
    [TestMethod]
    public async Task Dashboard_NemaKorisnika_VracaHome()
    {
        var result = (RedirectToActionResult)await _fx.Tutor().Dashboard();
        Assert.AreEqual("Home", result.ControllerName);
        Assert.AreEqual("Index", result.ActionName);
    }

    // White box: branch i condition coverage. Korisnik postoji, uloga nije Tutor.
    [TestMethod]
    public async Task Dashboard_Student_VracaHome()
    {
        _fx.LoginAs(_fx.AddUser("student", Uloga.Student));
        var result = (RedirectToActionResult)await _fx.Tutor().Dashboard();
        Assert.AreEqual("Home", result.ControllerName);
        Assert.AreEqual("Index", result.ActionName);
    }

    // White box: branch coverage. Tutor nije verifikovan pa se prikazuje stranica čekanja.
    [DataTestMethod]
    [DataRow(false)]
    [DataRow(null)]
    public async Task Dashboard_VerifikacijaNijeTrue_VracaCekanje(bool? verified)
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.VerifikovanTutor = verified;
        _fx.LoginAs(tutor);
        var result = (ViewResult)await _fx.Tutor().Dashboard();
        Assert.AreEqual("VerifikacijaNaCekanju", result.ViewName);
    }

    // White box: statement i loop coverage. Prazna petlja termina i prazna zarada.
    [TestMethod]
    public async Task Dashboard_BezTerminaITransakcija_VracaNulteIznose()
    {
        PrijaviTutora();
        var controller = _fx.Tutor();
        var result = (ViewResult)await controller.Dashboard();
        var model = (TutorDashboardViewModel)result.Model!;
        Assert.AreEqual(0, model.NadolazaciTermini.Count);
        Assert.AreEqual(0d, (double)controller.ViewBag.ZaradaOvajMjesec);
        Assert.AreEqual(0d, (double)controller.ViewBag.ZaradaOvaGodina);
        var mjeseci = JsonSerializer.Deserialize<double[]>((string)controller.ViewBag.ZaradaPoMjesecima)!;
        Assert.AreEqual(12, mjeseci.Length);
        Assert.IsTrue(mjeseci.All(x => x == 0));
    }

    // White box: branch i data flow coverage. Jedan termin s pronađenim ili nedostajućim predmetom i studentom.
    [DataTestMethod]
    [DataRow(1, "student", "Administracija računarskih mreža", "Test Korisnik")]
    [DataRow(1, "nepostojeci", "Administracija računarskih mreža", null)]
    [DataRow(1, "", "Administracija računarskih mreža", null)]
    [DataRow(999999, "student", null, "Test Korisnik")]
    [DataRow(999999, "nepostojeci", null, null)]
    [DataRow(999999, "", null, null)]
    [DataRow(null, "student", null, "Test Korisnik")]
    [DataRow(null, "nepostojeci", null, null)]
    [DataRow(null, "", null, null)]
    public async Task Dashboard_JedanTermin_PopunjavaDetalje(int? predmetId, string studentId,
        string? ocekivaniPredmet, string? ocekivaniStudent)
    {
        var tutor = PrijaviTutora();
        _fx.AddUser("student");
        var termin = _fx.AddTermin(tutor.Id, StatusTermina.Rezervisan, studentId);
        termin.idPredmeta = predmetId;
        _fx.Db.SaveChanges();
        var result = (ViewResult)await _fx.Tutor().Dashboard();
        var detalji = ((TutorDashboardViewModel)result.Model!).NadolazaciTermini.Single();
        Assert.AreEqual(termin.id, detalji.Termin.id);
        Assert.AreEqual(ocekivaniPredmet, detalji.ImePredmeta);
        Assert.AreEqual(ocekivaniStudent, detalji.ImeStudenta);
    }

    // White box: loop coverage. Jedanaest termina daje deset najranijih zbog Take(10).
    [TestMethod]
    public async Task Dashboard_ViseTermina_ObradjujeNajviseDeset()
    {
        var tutor = PrijaviTutora();
        var pocetak = DateTime.Now.AddDays(2);
        for (int i = 0; i < 11; i++)
            _fx.Db.Termin.Add(new Termin { idTutora = tutor.Id, datumIVrijeme = pocetak.AddHours(i) });
        _fx.Db.SaveChanges();
        var result = (ViewResult)await _fx.Tutor().Dashboard();
        var termini = ((TutorDashboardViewModel)result.Model!).NadolazaciTermini;
        Assert.AreEqual(10, termini.Count);
        CollectionAssert.AreEqual(Enumerable.Range(0, 10).Select(i => pocetak.AddHours(i)).ToList(),
            termini.Select(t => t.Termin.datumIVrijeme).ToList());
    }

    // White box: MC/DC i condition coverage. Svaki uslov filtera termina samostalno mijenja ishod.
    [DataTestMethod]
    [DataRow(true, true, 1)]
    [DataRow(false, true, 0)]
    [DataRow(true, false, 0)]
    public async Task Dashboard_FilterTermina_ProvjeravaObaUslova(bool istiTutor, bool buduci, int broj)
    {
        var tutor = PrijaviTutora();
        _fx.AddTermin(istiTutor ? tutor.Id : "drugi", future: buduci);
        var result = (ViewResult)await _fx.Tutor().Dashboard();
        Assert.AreEqual(broj, ((TutorDashboardViewModel)result.Model!).NadolazaciTermini.Count);
    }

    // White box: MC/DC i condition coverage. Svaki od četiri uslova samostalno isključuje transakciju.
    [DataTestMethod]
    [DataRow(true, true, true, true, 25d)]
    [DataRow(false, true, true, true, 0d)]
    [DataRow(true, false, true, true, 0d)]
    [DataRow(true, true, false, true, 0d)]
    [DataRow(true, true, true, false, 0d)]
    public async Task Dashboard_FilterTransakcija_ProvjeravaSvakiUslov(bool istiTutor, bool uspjesna,
        bool pozitivan, bool istaGodina, double ocekivano)
    {
        var tutor = PrijaviTutora();
        var sada = DateTime.Now;
        DodajTransakciju(istiTutor ? tutor.Id : "drugi",
            uspjesna ? StatusPlacanja.Uspjesno : StatusPlacanja.Odbijeno,
            pozitivan ? 25 : 0, istaGodina ? sada : sada.AddYears(-1));
        var controller = _fx.Tutor();
        await controller.Dashboard();
        Assert.AreEqual(ocekivano, (double)controller.ViewBag.ZaradaOvaGodina);
    }

    // White box: data flow i statement coverage. Zbir po mjesecima koristi samo uključene transakcije.
    [TestMethod]
    public async Task Dashboard_ViseUplata_ObracunavaMjesecnuIGodisnjuZaradu()
    {
        var tutor = PrijaviTutora();
        var sada = DateTime.Now;
        int drugiMjesec = sada.Month == 1 ? 2 : 1;
        DodajTransakciju(tutor.Id, StatusPlacanja.Uspjesno, 10, sada);
        DodajTransakciju(tutor.Id, StatusPlacanja.Uspjesno, 15, sada);
        DodajTransakciju(tutor.Id, StatusPlacanja.Uspjesno, 30, new DateTime(sada.Year, drugiMjesec, 1));
        DodajTransakciju(tutor.Id, StatusPlacanja.Odbijeno, 100, sada);
        var controller = _fx.Tutor();
        await controller.Dashboard();
        var mjeseci = JsonSerializer.Deserialize<double[]>((string)controller.ViewBag.ZaradaPoMjesecima)!;
        Assert.AreEqual(25d, mjeseci[sada.Month - 1]);
        Assert.AreEqual(30d, mjeseci[drugiMjesec - 1]);
        Assert.AreEqual(25d, (double)controller.ViewBag.ZaradaOvajMjesec);
        Assert.AreEqual(55d, (double)controller.ViewBag.ZaradaOvaGodina);
    }

    // White box: branch coverage za ?? i data flow coverage. Vrijednosti se prenose u ViewBag i model.
    [DataTestMethod]
    [DataRow(true, true, true)]
    [DataRow(false, false, false)]
    [DataRow(true, false, true)]
    [DataRow(false, true, false)]
    public async Task Dashboard_NullableVrijednosti_PostavljaVrijednostiIliNulu(bool cijena,
        bool ocjena, bool casovi)
    {
        var tutor = PrijaviTutora();
        tutor.CijenaPoSatu = cijena ? 20 : null;
        tutor.ProsjecnaOcjena = ocjena ? 4.5 : null;
        tutor.BrojOdrzanihCasova = casovi ? 7 : null;
        var controller = _fx.Tutor();
        var result = (ViewResult)await controller.Dashboard();
        var model = (TutorDashboardViewModel)result.Model!;
        Assert.AreEqual(cijena ? 20d : 0d, (double)controller.ViewBag.CijenaPoSatu);
        Assert.AreEqual(ocjena ? 4.5 : 0d, (double)controller.ViewBag.ProsjecnaOcjena);
        Assert.AreEqual(ocjena ? 4.5 : 0d, model.ProsjecnaOcjena);
        Assert.AreEqual(casovi ? 7 : 0, model.BrojCasova);
    }
}
