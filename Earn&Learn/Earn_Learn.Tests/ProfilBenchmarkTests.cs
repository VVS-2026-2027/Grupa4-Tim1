using System.Diagnostics;
using Earn_Learn.Controllers;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Task21Tests.Infrastructure;

namespace Task21Tests.Controllers;

[TestClass]
[DoNotParallelize]
public class ProfilBenchmarkTests
{
    [TestMethod]
    public async Task Benchmark_Profil_Pocetno()
    {
        await Izmjeri("Profil - originalna metoda",
            (controller, id) => controller.Profil(id));
    }

    private static async Task Izmjeri(
        string naziv,
        Func<TutorController, string, Task<IActionResult>> metoda)
    {
        using var fixture = new TestFixtureTask21();

        const string tutorId = "benchmark-tutor";
        const int warmup = 50;
        const int ponavljanja = 1000;

        var tutor = fixture.AddUser(tutorId, Uloga.Tutor);
        tutor.ProsjecnaOcjena = 4;

        // Povezivanje tutora s postojećim predmetima
        for (int i = 1; i <= 10; i++)
        {
            fixture.Db.KorisnikPredmet.Add(new KorisnikPredmet
            {
                idKorisnika = tutorId,
                idPredmeta = i
            });
        }

        fixture.Db.SaveChanges();

        // Priprema studenata, recenzija i termina
        for (int i = 1; i <= 30; i++)
        {
            string studentId = $"student-{i}";

            fixture.AddUser(studentId, Uloga.Student);

            fixture.Db.Recenzija.Add(new Recenzija
            {
                idStudenta = studentId,
                idTutora = tutorId,
                ocjena = 4,
                komentar = $"Recenzija {i}",
                datumRecenzije = DateTime.UtcNow.AddDays(-i)
            });

            var termin = fixture.AddTermin(tutorId);
            termin.idPredmeta = ((i - 1) % 10) + 1;
        }

        fixture.Db.SaveChanges();

        var controller = fixture.Tutor();

        // Zagrijavanje prije mjerenja
        for (int i = 0; i < warmup; i++)
        {
            fixture.Db.ChangeTracker.Clear();
            await fixture.Db.Users.FindAsync(tutorId);

            fixture.Users.Invocations.Clear();

            await metoda(controller, tutorId);
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        double ukupnoVrijeme = 0;
        long ukupnaMemorija = 0;

        // Mjerenje performansi
        for (int i = 0; i < ponavljanja; i++)
        {
            fixture.Db.ChangeTracker.Clear();
            await fixture.Db.Users.FindAsync(tutorId);

            fixture.Users.Invocations.Clear();

            long memorijaPrije = GC.GetTotalAllocatedBytes(true);
            long pocetak = Stopwatch.GetTimestamp();

            var rezultat = await metoda(controller, tutorId);

            ukupnoVrijeme += Stopwatch
                .GetElapsedTime(pocetak).TotalMilliseconds;

            long memorijaPoslije = GC.GetTotalAllocatedBytes(true);

            ukupnaMemorija += memorijaPoslije - memorijaPrije;

            Assert.IsInstanceOfType(rezultat, typeof(ViewResult));
        }

        Console.WriteLine("==================================");
        Console.WriteLine($"Metoda: {naziv}");
        Console.WriteLine($"Broj ponavljanja: {ponavljanja}");
        Console.WriteLine($"Ukupno vrijeme: {ukupnoVrijeme:F4} ms");
        Console.WriteLine($"Prosjecno vrijeme: {ukupnoVrijeme / ponavljanja:F4} ms");
        Console.WriteLine($"Ukupno alocirana memorija: {ukupnaMemorija} B");
        Console.WriteLine($"Prosjecna memorija: {(double)ukupnaMemorija / ponavljanja:F2} B");
        Console.WriteLine("==================================");
    }

    [TestMethod]
    public async Task Benchmark_Profil1()
    {
        await Izmjeri("Profil1 - eliminacija redundantnog racunanja",
            (controller, id) => controller.Profil1(id));
    }

    [TestMethod]
    public async Task Benchmark_Profil2()
    {
        await Izmjeri("Profil2 - projekcija podataka",
            (controller, id) => controller.Profil2(id));
    }


    [TestMethod]
    public async Task Benchmark_Profil3()
    {
        await Izmjeri("Profil3 - eliminacija N+1 upita",
            (controller, id) => controller.Profil3(id));
    }

    [TestMethod]
    public async Task Benchmark_Profil4()
    {
        await Izmjeri("Profil4 - nakon refaktoringa",
            (controller, id) => controller.Profil4(id));
    }
}