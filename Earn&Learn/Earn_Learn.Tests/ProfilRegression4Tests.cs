
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Timers;
using Task21Tests.Infrastructure;

namespace Task21Tests.Controllers;

[TestClass]
public sealed class ProfilRegression4Tests
{
    private TestFixtureTask21 _fx = null!;

    [TestInitialize]
    public void Init()
    {
        _fx = new TestFixtureTask21();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _fx.Dispose();
    }

    // TC-01: Statement, Branch, Condition i MC/DC coverage.
    // Tutor ne postoji. Putanja P1.
    [TestMethod]
    public async Task Profil_NepostojeciTutor_VracaNotFound()
    {
        var result = await _fx.Tutor().Profil4("nepostojeci");

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    // TC-02: Branch, Condition i MC/DC coverage.
    // Korisnik postoji, ali nije tutor. Putanja P2.
    [TestMethod]
    public async Task Profil_KorisnikNijeTutor_VracaNotFound()
    {
        var student = _fx.AddUser("student", Uloga.Student);

        var result = await _fx.Tutor().Profil4(student.Id);

        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    // TC-03: Statement, Branch, Condition, MC/DC i Loop coverage.
    // Validan tutor bez recenzija i termina. Putanja P3.
    [TestMethod]
    public async Task Profil_ValidanTutorBezPodataka_VracaPrazanModel()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var result = await _fx.Tutor().Profil4(tutor.Id);

        Assert.IsInstanceOfType(result, typeof(ViewResult));

        var view = (ViewResult)result;
        var model = (TutorProfilViewModel)view.Model!;

        Assert.AreEqual(tutor.Id, model.Tutor.Id);
        Assert.AreEqual(0, model.Predmeti.Count);
        Assert.AreEqual(0, model.UkupnoRecenzija);
        Assert.AreEqual(0, model.Recenzije.Count);
        Assert.AreEqual(0, model.DostupniTermini.Count);
        Assert.AreEqual(0d, model.ProsjecnaOcjena);

        _fx.Users.Verify(
            x => x.UpdateAsync(tutor),
            Times.Never);
    }

    // TC-04: Branch, Statement i Data Flow coverage.
    // Ažuriranje neispravne prosječne ocjene. Putanja P4.
    [TestMethod]
    public async Task Profil_NeispravnaProsjecnaOcjena_AzuriraTutora()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 4;

        var result = (ViewResult)await _fx.Tutor().Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        Assert.AreEqual(0d, model.ProsjecnaOcjena);
        Assert.AreEqual(0d, tutor.ProsjecnaOcjena!.Value);

        _fx.Users.Verify(
            x => x.UpdateAsync(tutor),
            Times.Once);
    }

    // TC-05: Statement, Branch, Loop i Data Flow coverage.
    // Jedna recenzija s postojećim studentom. Putanja P5.
    [TestMethod]
    public async Task Profil_RecenzijaSaStudentom_VracaImeStudenta()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 4;

        var student = _fx.AddUser("student", Uloga.Student);
        student.Ime = "Adna";

        _fx.Db.Recenzija.Add(new Recenzija
        {
            idTutora = tutor.Id,
            idStudenta = student.Id,
            ocjena = 4
        });

        _fx.Db.SaveChanges();

        var result = (ViewResult)await _fx.Tutor().Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        Assert.AreEqual(1, model.UkupnoRecenzija);
        Assert.AreEqual(4d, model.ProsjecnaOcjena);
        Assert.AreEqual("Adna", model.Recenzije.Single().ImeStudenta);
    }

    // TC-06: Branch, Condition i Loop coverage.
    // Student nije pronađen. Putanja P6.
    [TestMethod]
    public async Task Profil_StudentNijePronadjen_KoristiZadanoIme()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 4;

        _fx.Db.Recenzija.Add(new Recenzija
        {
            idTutora = tutor.Id,
            idStudenta = "nepostojeci-student",
            ocjena = 4
        });

        _fx.Db.SaveChanges();

        var result = (ViewResult)await _fx.Tutor().Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        Assert.AreEqual(1, model.UkupnoRecenzija);
        Assert.AreEqual("Student", model.Recenzije.Single().ImeStudenta);
    }

    // TC-07: Branch i Condition coverage.
    // Student postoji, ali je njegovo ime null. Putanja P7.
    [TestMethod]
    public async Task Profil_StudentBezImena_KoristiZadanoIme()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 4;

        var student = _fx.AddUser("student", Uloga.Student);

        _fx.Db.Recenzija.Add(new Recenzija
        {
            idTutora = tutor.Id,
            idStudenta = student.Id,
            ocjena = 4
        });

        _fx.Db.SaveChanges();

        // Simulacija null vrijednosti u praćenom objektu.
        student.Ime = null!;

        var result = (ViewResult)await _fx.Tutor().Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        Assert.AreEqual("Student", model.Recenzije.Single().ImeStudenta);
    }

    // TC-08: Loop, Statement i Data Flow coverage.
    // Više recenzija, izračunavanje prosjeka i sortiranje. Putanja P8.
    [TestMethod]
    public async Task Profil_ViseRecenzija_RacunaProsjekISortira()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 4;

        var student1 = _fx.AddUser("student1", Uloga.Student);
        student1.Ime = "Adna";

        var student2 = _fx.AddUser("student2", Uloga.Student);
        student2.Ime = "Amna";

        _fx.Db.Recenzija.AddRange(
            new Recenzija
            {
                idTutora = tutor.Id,
                idStudenta = student1.Id,
                ocjena = 3,
                datumRecenzije = DateTime.Now.AddDays(-2)
            },
            new Recenzija
            {
                idTutora = tutor.Id,
                idStudenta = student2.Id,
                ocjena = 5,
                datumRecenzije = DateTime.Now.AddDays(-1)
            }
        );

        _fx.Db.SaveChanges();

        var result = (ViewResult)await _fx.Tutor().Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        Assert.AreEqual(2, model.UkupnoRecenzija);
        Assert.AreEqual(4d, model.ProsjecnaOcjena);
        Assert.AreEqual("Amna", model.Recenzije.First().ImeStudenta);
        Assert.AreEqual("Adna", model.Recenzije.Last().ImeStudenta);
    }

    // TC-09: Branch, Loop i Condition coverage.
    // Dostupan termin nema dodijeljen predmet. Putanja P9.
    [TestMethod]
    public async Task Profil_TerminBezPredmeta_NeDodajeUDictionary()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var termin = _fx.AddTermin(tutor.Id);
        termin.idPredmeta = null;

        _fx.Db.SaveChanges();

        var controller = _fx.Tutor();
        var result = (ViewResult)await controller.Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        var terminPredmeti =
            (Dictionary<int, string>)controller.ViewData["TerminPredmeti"]!;

        Assert.AreEqual(1, model.DostupniTermini.Count);
        Assert.AreEqual(0, terminPredmeti.Count);
    }

    // TC-10: Statement, Branch i Data Flow coverage.
    // Termin ima postojeći predmet. Putanja P10.
    [TestMethod]
    public async Task Profil_TerminSaPredmetom_DodajeNazivUDictionary()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var predmet = new Predmet
        {
            naziv = "Matematika"
        };

        _fx.Db.Predmet.Add(predmet);
        _fx.Db.SaveChanges();

        var termin = _fx.AddTermin(tutor.Id);
        termin.idPredmeta = predmet.id;

        _fx.Db.SaveChanges();

        var controller = _fx.Tutor();
        var result = (ViewResult)await controller.Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        var terminPredmeti =
            (Dictionary<int, string>)controller.ViewData["TerminPredmeti"]!;

        Assert.AreEqual(1, model.DostupniTermini.Count);
        Assert.AreEqual("Matematika", terminPredmeti[termin.id]);
    }

    // TC-11: Branch i Condition coverage.
    // Predmet dodijeljen terminu nije pronađen. Putanja P11.
    [TestMethod]
    public async Task Profil_NepostojeciPredmet_KoristiZadanuOznaku()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var termin = _fx.AddTermin(tutor.Id);
        termin.idPredmeta = 99999;

        _fx.Db.SaveChanges();

        var controller = _fx.Tutor();
        await controller.Profil4(tutor.Id);

        var terminPredmeti =
            (Dictionary<int, string>)controller.ViewData["TerminPredmeti"]!;

        Assert.AreEqual("—", terminPredmeti[termin.id]);
    }

    // TC-12: Branch i Condition coverage.
    // Predmet postoji, ali je naziv null. Putanja P12.
    [TestMethod]
    public async Task Profil_PredmetBezNaziva_KoristiZadanuOznaku()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var predmet = new Predmet
        {
            naziv = "Matematika"
        };

        _fx.Db.Predmet.Add(predmet);
        _fx.Db.SaveChanges();

        var termin = _fx.AddTermin(tutor.Id);
        termin.idPredmeta = predmet.id;

        _fx.Db.SaveChanges();

        // Simulacija null vrijednosti u praćenom objektu.
        predmet.naziv = null!;

        var controller = _fx.Tutor();
        await controller.Profil4(tutor.Id);

        var terminPredmeti =
            (Dictionary<int, string>)controller.ViewData["TerminPredmeti"]!;

        Assert.AreEqual("—", terminPredmeti[termin.id]);
    }

    // TC-13 do TC-16: Condition, Branch i MC/DC coverage.
    // Nezavisni utjecaj svakog uslova LINQ predikata.
    [TestMethod]
    [DataRow(true, true, true, 1)]
    [DataRow(false, true, true, 0)]
    [DataRow(true, false, true, 0)]
    [DataRow(true, true, false, 0)]
    public async Task Profil_FilterTermina_ProvjeravaSvakiUslov(
        bool istiTutor,
        bool buduciTermin,
        bool slobodanTermin,
        int ocekivaniBroj)
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var drugiTutor = _fx.AddUser("drugi-tutor", Uloga.Tutor);

        _fx.AddTermin(
            istiTutor ? tutor.Id : drugiTutor.Id,
            slobodanTermin
                ? StatusTermina.Slobodan
                : StatusTermina.Rezervisan,
            future: buduciTermin);

        var result = (ViewResult)await _fx.Tutor().Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        Assert.AreEqual(
            ocekivaniBroj,
            model.DostupniTermini.Count);
    }

    // TC-17: Loop, Statement i Data Flow coverage.
    // Više dostupnih termina, njihovo sortiranje i
    // popunjavanje Dictionary objekta.
    [TestMethod]
    public async Task Profil_ViseTermina_SortiraIPopunjavaDictionary()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var predmet1 = new Predmet { naziv = "Matematika" };
        var predmet2 = new Predmet { naziv = "Fizika" };

        _fx.Db.Predmet.AddRange(predmet1, predmet2);
        _fx.Db.SaveChanges();

        var termin1 = _fx.AddTermin(tutor.Id);
        termin1.idPredmeta = predmet1.id;
        termin1.datumIVrijeme = DateTime.Now.AddDays(2);

        var termin2 = _fx.AddTermin(tutor.Id);
        termin2.idPredmeta = predmet2.id;
        termin2.datumIVrijeme = DateTime.Now.AddDays(1);

        _fx.Db.SaveChanges();

        var controller = _fx.Tutor();
        var result = (ViewResult)await controller.Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        var terminPredmeti =
            (Dictionary<int, string>)controller.ViewData["TerminPredmeti"]!;

        Assert.AreEqual(2, model.DostupniTermini.Count);
        Assert.AreEqual(termin2.id, model.DostupniTermini.First().id);
        Assert.AreEqual(termin1.id, model.DostupniTermini.Last().id);

        Assert.AreEqual(2, terminPredmeti.Count);
        Assert.AreEqual("Matematika", terminPredmeti[termin1.id]);
        Assert.AreEqual("Fizika", terminPredmeti[termin2.id]);
    }

    // TC-18: Data Flow i Statement coverage.
    // Provjera pripadnosti predmeta i recenzija,
    // izračunavanje prosjeka i ažuriranje tutora.
    [TestMethod]
    public async Task Profil_ViseTutora_VracaSamoPripadajucePodatke()
    {
        var tutor = _fx.AddUser("tutor", Uloga.Tutor);
        tutor.ProsjecnaOcjena = 0;

        var drugiTutor = _fx.AddUser("drugi-tutor", Uloga.Tutor);
        var student = _fx.AddUser("student", Uloga.Student);

        var predmet1 = new Predmet { naziv = "Matematika" };
        var predmet2 = new Predmet { naziv = "Fizika" };

        _fx.Db.Predmet.AddRange(predmet1, predmet2);
        _fx.Db.SaveChanges();

        _fx.Db.KorisnikPredmet.AddRange(
            new KorisnikPredmet
            {
                idKorisnika = tutor.Id,
                idPredmeta = predmet1.id
            },
            new KorisnikPredmet
            {
                idKorisnika = drugiTutor.Id,
                idPredmeta = predmet2.id
            }
        );

        _fx.Db.Recenzija.AddRange(
            new Recenzija
            {
                idTutora = tutor.Id,
                idStudenta = student.Id,
                ocjena = 5
            },
            new Recenzija
            {
                idTutora = drugiTutor.Id,
                idStudenta = student.Id,
                ocjena = 1
            }
        );

        _fx.Db.SaveChanges();

        var result = (ViewResult)await _fx.Tutor().Profil4(tutor.Id);
        var model = (TutorProfilViewModel)result.Model!;

        Assert.AreEqual(1, model.Predmeti.Count);
        Assert.AreEqual("Matematika", model.Predmeti.Single().naziv);

        Assert.AreEqual(1, model.UkupnoRecenzija);
        Assert.AreEqual(5d, model.ProsjecnaOcjena);
        Assert.AreEqual(5d, tutor.ProsjecnaOcjena!.Value);

        _fx.Users.Verify(
            x => x.UpdateAsync(tutor),
            Times.Once);
    }

}
