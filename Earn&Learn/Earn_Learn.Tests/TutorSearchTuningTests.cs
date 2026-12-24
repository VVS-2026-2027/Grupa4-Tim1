using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Earn_Learn.Controllers;
using Earn_Learn.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Earn_Learn.Tests
{
    [TestClass]
    public class TutorSearchTuningTests
    {
        private readonly TutorSearchTuningService _service = new();

        public TestContext TestContext { get; set; } = null!;

        // Generisanje testnih podataka
        private static List<TutorSearchDto> KreirajTestPodatke(int brojTutora)
        {
            var random = new Random(12345);

            return Enumerable.Range(1, brojTutora)
                .Select(i => new TutorSearchDto
                {
                    Id = $"tutor-{i}",
                    Ime = $"Ime{i}",
                    Prezime = $"Prezime{i}",
                    ProsjecnaOcjena = Math.Round(3 + random.NextDouble() * 2, 2),
                    CijenaPoSatu = Math.Round(10 + random.NextDouble() * 90, 2),
                    BrojOdrzanihCasova = random.Next(0, 100),
                    Predmeti = new List<string>()
                })
                .ToList();
        }

        // Pravljenje kopije liste kako bi svaki algoritam
        // dobio iste, nesortirane ulazne podatke.
        private static List<TutorSearchDto> KopirajPodatke(
            List<TutorSearchDto> original)
        {
            return original.Select(t => new TutorSearchDto
            {
                Id = t.Id,
                Ime = t.Ime,
                Prezime = t.Prezime,
                ProsjecnaOcjena = t.ProsjecnaOcjena,
                CijenaPoSatu = t.CijenaPoSatu,
                BrojOdrzanihCasova = t.BrojOdrzanihCasova,
                Rang = t.Rang,
                Predmeti = t.Predmeti.ToList()
            }).ToList();
        }

        // Mjerenje vremena i alocirane memorije
        private static (double VrijemeMs, double MemorijaB) Izmjeri(
            Func<List<TutorSearchDto>, List<TutorSearchDto>> algoritam,
            List<TutorSearchDto> original,
            int brojPonavljanja)
        {
            // Zagrijavanje algoritma prije mjerenja
            for (int i = 0; i < 5; i++)
            {
                algoritam(KopirajPodatke(original));
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long ukupnoVrijemeTicks = 0;
            long ukupnoBajtova = 0;

            for (int i = 0; i < brojPonavljanja; i++)
            {
                var ulaz = KopirajPodatke(original);

                // Kopiranje nije uključeno u mjerenje.
                long memorijaPrije = GC.GetAllocatedBytesForCurrentThread();

                var stopwatch = Stopwatch.StartNew();

                var rezultat = algoritam(ulaz);

                stopwatch.Stop();

                long memorijaPoslije = GC.GetAllocatedBytesForCurrentThread();

                ukupnoVrijemeTicks += stopwatch.ElapsedTicks;
                ukupnoBajtova += memorijaPoslije - memorijaPrije;

                if (rezultat.Count != Math.Min(5, ulaz.Count))
                    throw new InvalidOperationException(
                        "Algoritam nije vratio očekivan broj rezultata.");
            }

            double prosjecnoVrijeme =
                ukupnoVrijemeTicks * 1000.0 /
                Stopwatch.Frequency / brojPonavljanja;

            double prosjecnaMemorija =
                ukupnoBajtova / (double)brojPonavljanja;

            return (prosjecnoVrijeme, prosjecnaMemorija);
        }

        [TestMethod]
        public void Benchmark_RangirajTutore1_PocetnaVerzija()
        {
            const int brojTutora = 1000;
            const int brojPonavljanja = 100;

            var podaci = KreirajTestPodatke(brojTutora);

            var rezultat = Izmjeri(
                _service.RangirajTutore1,
                podaci,
                brojPonavljanja);

            TestContext.WriteLine("POČETNA VERZIJA – RANGIRAJ TUTORE 1");
            TestContext.WriteLine($"Broj tutora: {brojTutora}");
            TestContext.WriteLine($"Broj pokretanja: {brojPonavljanja}");
            TestContext.WriteLine(
                $"Prosječno vrijeme: {rezultat.VrijemeMs:F6} ms");

            TestContext.WriteLine(
                $"Prosječno alocirana memorija: {rezultat.MemorijaB:F2} B");
        }

        [TestMethod]
        public void Benchmark_RangirajTutore2_EarlyExit()
        {
            const int brojTutora = 1000;
            const int brojPonavljanja = 100;

            var podaci = KreirajTestPodatke(brojTutora);

            var rezultat = Izmjeri(
                _service.RangirajTutore2,
                podaci,
                brojPonavljanja);

            TestContext.WriteLine("OPTIMIZACIJA 1 – EARLY EXIT");
            TestContext.WriteLine($"Broj tutora: {brojTutora}");
            TestContext.WriteLine($"Broj pokretanja: {brojPonavljanja}");

            TestContext.WriteLine(
                $"Prosječno vrijeme: {rezultat.VrijemeMs:F6} ms");

            TestContext.WriteLine(
                $"Prosječno alocirana memorija: {rezultat.MemorijaB:F2} B");
        }
        [TestMethod]
        public void Benchmark_RangirajTutore3_OrderByDescending()
        {
            const int brojTutora = 1000;
            const int brojPonavljanja = 100;

            var podaci = KreirajTestPodatke(brojTutora);

            var rezultat = Izmjeri(
                _service.RangirajTutore3,
                podaci,
                brojPonavljanja);

            TestContext.WriteLine("OPTIMIZACIJA 2 – ORDER BY DESCENDING");
            TestContext.WriteLine($"Broj tutora: {brojTutora}");
            TestContext.WriteLine($"Broj pokretanja: {brojPonavljanja}");

            TestContext.WriteLine(
                $"Prosječno vrijeme: {rezultat.VrijemeMs:F6} ms");

            TestContext.WriteLine(
                $"Prosječno alocirana memorija: {rezultat.MemorijaB:F2} B");
        }
        [TestMethod]
        public void Benchmark_RangirajTutore4_Top5Selection()
        {
            const int brojTutora = 1000;
            const int brojPonavljanja = 100;

            var podaci = KreirajTestPodatke(brojTutora);

            var rezultat = Izmjeri(
                _service.RangirajTutore4,
                podaci,
                brojPonavljanja);

            TestContext.WriteLine("OPTIMIZACIJA 3 – TOP 5 SELECTION");
            TestContext.WriteLine($"Broj tutora: {brojTutora}");
            TestContext.WriteLine($"Broj pokretanja: {brojPonavljanja}");

            TestContext.WriteLine(
                $"Prosječno vrijeme: {rezultat.VrijemeMs:F6} ms");

            TestContext.WriteLine(
                $"Prosječno alocirana memorija: {rezultat.MemorijaB:F2} B");
        }
        [TestMethod]
        public void RangirajTutore_SveVerzije_DajuIsteRezultate()
        {
            // Provjera funkcionalne ekvivalentnosti
            // sve četiri verzije algoritma.

            var podaci = KreirajTestPodatke(1000);

            var v1 = _service.RangirajTutore1(KopirajPodatke(podaci));
            var v2 = _service.RangirajTutore2(KopirajPodatke(podaci));
            var v3 = _service.RangirajTutore3(KopirajPodatke(podaci));
            var v4 = _service.RangirajTutore4(KopirajPodatke(podaci));
            var v5 = _service.RangirajTutore5(KopirajPodatke(podaci));

            var ocekivaniId = v1.Select(t => t.Id).ToList();

            CollectionAssert.AreEqual(
                ocekivaniId,
                v2.Select(t => t.Id).ToList());

            CollectionAssert.AreEqual(
                ocekivaniId,
                v3.Select(t => t.Id).ToList());

            CollectionAssert.AreEqual(
                ocekivaniId,
                v4.Select(t => t.Id).ToList());
            CollectionAssert.AreEqual(
    ocekivaniId,
    v5.Select(t => t.Id).ToList());

            for (int i = 0; i < v1.Count; i++)
            {
                Assert.AreEqual(v1[i].Rang, v2[i].Rang, 0.000001);
                Assert.AreEqual(v1[i].Rang, v3[i].Rang, 0.000001);
                Assert.AreEqual(v1[i].Rang, v4[i].Rang, 0.000001);
                Assert.AreEqual(v1[i].Rang, v5[i].Rang, 0.000001);
            }
        }
    }
}