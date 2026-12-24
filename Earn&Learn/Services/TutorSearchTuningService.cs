using System.Collections.Generic;
using System.Linq;
using Earn_Learn.Controllers;

namespace Earn_Learn.Services
{
    public class TutorSearchTuningService
    {
        // Konstante za izračunavanje ranga
        private const double TEZINA_OCJENE = 0.7;
        private const double TEZINA_CASOVA = 0.3;
        private const int MINIMALNO_CASOVA_ZA_BONUS = 10;
        private const double BONUS_ZA_ISKUSTVO = 1.0;


        private static double IzracunajRang(TutorSearchDto tutor)
        {
            double rang =
                (tutor.ProsjecnaOcjena * TEZINA_OCJENE) +
                (tutor.BrojOdrzanihCasova * TEZINA_CASOVA);

            if (tutor.BrojOdrzanihCasova >= MINIMALNO_CASOVA_ZA_BONUS)
            {
                rang += BONUS_ZA_ISKUSTVO;
            }

            return rang;
        }
        private static void UmetniUTopPet(
   List<TutorSearchDto> topTutori,
   TutorSearchDto noviTutor)
        {
            int pozicija = topTutori.FindIndex(
                t => t.Rang < noviTutor.Rang);

            if (pozicija == -1)
            {
                if (topTutori.Count < MAKSIMALNO_TUTORA)
                {
                    topTutori.Add(noviTutor);
                }

                return;
            }

            topTutori.Insert(pozicija, noviTutor);

            if (topTutori.Count > MAKSIMALNO_TUTORA)
            {
                topTutori.RemoveAt(MAKSIMALNO_TUTORA);
            }
        }


        // Maksimalan broj rezultata
        private const int MAKSIMALNO_TUTORA = 5;
        // POČETNA VERZIJA – bez optimizacije
        public List<TutorSearchDto> RangirajTutore1(
            List<TutorSearchDto> tutori)
        {
            // 1. Izračunavanje ranga svakog tutora
            foreach (var t in tutori)
            {
                t.Rang = (t.ProsjecnaOcjena * 0.7) +
                         (t.BrojOdrzanihCasova * 0.3);

                // Bonus za najmanje 10 održanih časova
                if (t.BrojOdrzanihCasova >= 10)
                {
                    t.Rang += 1;
                }
            }

            // 2. Sortiranje pomoću Bubble Sort algoritma
            int n = tutori.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (tutori[j].Rang < tutori[j + 1].Rang)
                    {
                        var temp = tutori[j];
                        tutori[j] = tutori[j + 1];
                        tutori[j + 1] = temp;
                    }
                }
            }

            // 3. Vraćanje pet najbolje rangiranih tutora
            return tutori.Take(5).ToList();
        }

        // OPTIMIZACIJA 1 – EARLY EXIT
        public List<TutorSearchDto> RangirajTutore2(
            List<TutorSearchDto> tutori)
        {
            foreach (var t in tutori)
            {
                t.Rang = (t.ProsjecnaOcjena * 0.7) +
                         (t.BrojOdrzanihCasova * 0.3);

                if (t.BrojOdrzanihCasova >= 10)
                {
                    t.Rang += 1;
                }
            }

            int n = tutori.Count;

            for (int i = 0; i < n - 1; i++)
            {
                bool zamjena = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (tutori[j].Rang < tutori[j + 1].Rang)
                    {
                        var temp = tutori[j];
                        tutori[j] = tutori[j + 1];
                        tutori[j + 1] = temp;

                        zamjena = true;
                    }
                }

                // Ako nije bilo zamjena, lista je već sortirana.
                if (!zamjena)
                    break;
            }

            return tutori.Take(5).ToList();
        }
        // OPTIMIZACIJA 2 – UGRAĐENO SORTIRANJE
        public List<TutorSearchDto> RangirajTutore3(
            List<TutorSearchDto> tutori)
        {
            // 1. Izračunavanje ranga svakog tutora
            foreach (var t in tutori)
            {
                t.Rang = (t.ProsjecnaOcjena * 0.7) +
                         (t.BrojOdrzanihCasova * 0.3);

                if (t.BrojOdrzanihCasova >= 10)
                {
                    t.Rang += 1;
                }
            }

            // 2. Sortiranje pomoću ugrađenog LINQ algoritma
            var rangiraniTutori = tutori
                .OrderByDescending(t => t.Rang)
                .Take(5)
                .ToList();

            return rangiraniTutori;
        }
        // OPTIMIZACIJA 3 – TOP 5 SELECTION
        public List<TutorSearchDto> RangirajTutore4(
            List<TutorSearchDto> tutori)
        {
            // Čuvamo samo pet najboljih tutora.
            var topTutori = new List<TutorSearchDto>(5);

            foreach (var t in tutori)
            {
                // Izračunavanje ranga
                t.Rang = (t.ProsjecnaOcjena * 0.7) +
                         (t.BrojOdrzanihCasova * 0.3);

                if (t.BrojOdrzanihCasova >= 10)
                {
                    t.Rang += 1;
                }

                // Pronalazak pozicije za novog tutora.
                // Jednaki rangovi zadržavaju originalni redoslijed.
                int pozicija = 0;

                while (pozicija < topTutori.Count &&
                       topTutori[pozicija].Rang >= t.Rang)
                {
                    pozicija++;
                }

                // Ubacivanje samo ako tutor pripada među pet najboljih.
                if (pozicija < 5)
                {
                    topTutori.Insert(pozicija, t);

                    // Uklanjanje šestog tutora ako lista postane prevelika.
                    if (topTutori.Count > 5)
                    {
                        topTutori.RemoveAt(5);
                    }
                }
            }

            return topTutori;
        }
        // REFAKTORISANA VERZIJA – RANGIRAJ TUTORE 5
        public List<TutorSearchDto> RangirajTutore5(
            List<TutorSearchDto> tutori)
        {
            var topTutori = new List<TutorSearchDto>(
                MAKSIMALNO_TUTORA);

            foreach (var tutor in tutori)
            {
                tutor.Rang = IzracunajRang(tutor);

                UmetniUTopPet(topTutori, tutor);
            }

            return topTutori;
        }
    }
}