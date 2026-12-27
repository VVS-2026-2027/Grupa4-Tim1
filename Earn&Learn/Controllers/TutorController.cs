using Earn_Learn.Data;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Earn_Learn.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Earn_Learn.Controllers
{
    [RoleOnly(Uloga.Tutor)]
    public class TutorController : Controller
    {
        private readonly UserManager<Korisnik> _userManager;
        private readonly ApplicationDbContext _context;

        public TutorController(UserManager<Korisnik> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            if (user.VerifikovanTutor != true)
                return View("VerifikacijaNaCekanju");

            var termini = await _context.Termin
                .Where(t => t.idTutora == user.Id && t.datumIVrijeme >= DateTime.Now)
                .OrderBy(t => t.datumIVrijeme)
                .Take(10)
                .ToListAsync();

            var nadolazaciDetalji = new List<TerminDetaljiViewModel>();
            foreach (var t in termini)
            {
                var predmet = t.idPredmeta.HasValue
                    ? await _context.Predmet.FindAsync(t.idPredmeta.Value)
                    : null;

                var student = !string.IsNullOrEmpty(t.idStudenta)
                    ? await _context.Users.FindAsync(t.idStudenta)
                    : null;

                nadolazaciDetalji.Add(new TerminDetaljiViewModel
                {
                    Termin = t,
                    ImePredmeta = predmet?.naziv,
                    ImeStudenta = student != null ? $"{student.Ime} {student.Prezime}" : null
                });
            }

            var godinaSada = DateTime.Now.Year;
            var transakcijeGodina = await _context.Transakcija
                .Where(t => t.idTutora == user.Id
                         && t.statusPlacanja == StatusPlacanja.Uspjesno
                         && t.iznos > 0
                         && t.datumUplate.Year == godinaSada)
                .ToListAsync();

            var zaradaPoMjesecima = Enumerable.Range(1, 12)
                .Select(m => transakcijeGodina
                    .Where(t => t.datumUplate.Month == m)
                    .Sum(t => t.iznos))
                .ToList();

            var mjesecSada = DateTime.Now.Month;
            var zaradaOvajMjesec = zaradaPoMjesecima[mjesecSada - 1];
            var zaradaOvaGodina = zaradaPoMjesecima.Sum();

            ViewBag.ZaradaPoMjesecima = System.Text.Json.JsonSerializer.Serialize(zaradaPoMjesecima);
            ViewBag.ZaradaOvajMjesec = zaradaOvajMjesec;
            ViewBag.ZaradaOvaGodina = zaradaOvaGodina;
            ViewBag.Godina = godinaSada;

            if (user.Uloga == Uloga.Tutor)
            {
                ViewBag.CijenaPoSatu = user.CijenaPoSatu ?? 0;
                ViewBag.ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0;
            }

            var sviPredmeti = await _context.Predmet
                .OrderBy(p => p.naziv)
                .ToListAsync();

            var model = new TutorDashboardViewModel
            {
                Ime = user.Ime,
                BrojCasova = user.BrojOdrzanihCasova ?? 0,
                ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0,
                Balans = user.StanjeRacuna,
                NadolazaciTermini = nadolazaciDetalji
            };

            return View(model);
        }
        [Authorize]
        public async Task<IActionResult> Dashboard1()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            if (user.VerifikovanTutor != true)
                return View("VerifikacijaNaCekanju");

            var termini = await _context.Termin
                .Where(t => t.idTutora == user.Id && t.datumIVrijeme >= DateTime.Now)
                .OrderBy(t => t.datumIVrijeme)
                .Take(10)
                .ToListAsync();

            var predmetIds = termini.Where(t => t.idPredmeta.HasValue)
                .Select(t => t.idPredmeta!.Value).Distinct().ToList();
            var studentIds = termini.Where(t => !string.IsNullOrEmpty(t.idStudenta))
                .Select(t => t.idStudenta).Distinct().ToList();
            var predmeti = await _context.Predmet
                .Where(p => predmetIds.Contains(p.id)).ToDictionaryAsync(p => p.id);
            var studenti = await _context.Users
                .Where(u => studentIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            var nadolazaciDetalji = new List<TerminDetaljiViewModel>(termini.Count);
            foreach (var t in termini)
            {
                Predmet? predmet = null;
                Korisnik? student = null;
                if (t.idPredmeta.HasValue)
                    predmeti.TryGetValue(t.idPredmeta.Value, out predmet);
                if (!string.IsNullOrEmpty(t.idStudenta))
                    studenti.TryGetValue(t.idStudenta, out student);

                nadolazaciDetalji.Add(new TerminDetaljiViewModel
                {
                    Termin = t,
                    ImePredmeta = predmet?.naziv,
                    ImeStudenta = student != null ? $"{student.Ime} {student.Prezime}" : null
                });
            }

            var godinaSada = DateTime.Now.Year;
            var transakcijeGodina = await _context.Transakcija
                .Where(t => t.idTutora == user.Id
                         && t.statusPlacanja == StatusPlacanja.Uspjesno
                         && t.iznos > 0
                         && t.datumUplate.Year == godinaSada)
                .ToListAsync();

            var zaradaPoMjesecima = Enumerable.Range(1, 12)
                .Select(m => transakcijeGodina
                    .Where(t => t.datumUplate.Month == m)
                    .Sum(t => t.iznos))
                .ToList();

            var mjesecSada = DateTime.Now.Month;
            var zaradaOvajMjesec = zaradaPoMjesecima[mjesecSada - 1];
            var zaradaOvaGodina = zaradaPoMjesecima.Sum();

            ViewBag.ZaradaPoMjesecima = System.Text.Json.JsonSerializer.Serialize(zaradaPoMjesecima);
            ViewBag.ZaradaOvajMjesec = zaradaOvajMjesec;
            ViewBag.ZaradaOvaGodina = zaradaOvaGodina;
            ViewBag.Godina = godinaSada;

            if (user.Uloga == Uloga.Tutor)
            {
                ViewBag.CijenaPoSatu = user.CijenaPoSatu ?? 0;
                ViewBag.ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0;
            }

            var sviPredmeti = await _context.Predmet
                .OrderBy(p => p.naziv)
                .ToListAsync();

            var model = new TutorDashboardViewModel
            {
                Ime = user.Ime,
                BrojCasova = user.BrojOdrzanihCasova ?? 0,
                ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0,
                Balans = user.StanjeRacuna,
                NadolazaciTermini = nadolazaciDetalji
            };

            return View(model);
        }
        [Authorize]
        public async Task<IActionResult> Dashboard2()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            if (user.VerifikovanTutor != true)
                return View("VerifikacijaNaCekanju");

            var termini = await _context.Termin
                .Where(t => t.idTutora == user.Id && t.datumIVrijeme >= DateTime.Now)
                .OrderBy(t => t.datumIVrijeme)
                .Take(10)
                .ToListAsync();

            var predmetIds = termini.Where(t => t.idPredmeta.HasValue)
                .Select(t => t.idPredmeta!.Value).Distinct().ToList();
            var studentIds = termini.Where(t => !string.IsNullOrEmpty(t.idStudenta))
                .Select(t => t.idStudenta).Distinct().ToList();
            var predmeti = await _context.Predmet
                .Where(p => predmetIds.Contains(p.id)).ToDictionaryAsync(p => p.id);
            var studenti = await _context.Users
                .Where(u => studentIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            var nadolazaciDetalji = new List<TerminDetaljiViewModel>(termini.Count);
            foreach (var t in termini)
            {
                Predmet? predmet = null;
                Korisnik? student = null;
                if (t.idPredmeta.HasValue)
                    predmeti.TryGetValue(t.idPredmeta.Value, out predmet);
                if (!string.IsNullOrEmpty(t.idStudenta))
                    studenti.TryGetValue(t.idStudenta, out student);

                nadolazaciDetalji.Add(new TerminDetaljiViewModel
                {
                    Termin = t,
                    ImePredmeta = predmet?.naziv,
                    ImeStudenta = student != null ? $"{student.Ime} {student.Prezime}" : null
                });
            }

            var godinaSada = DateTime.Now.Year;
            var transakcijeGodina = await _context.Transakcija
                .Where(t => t.idTutora == user.Id
                         && t.statusPlacanja == StatusPlacanja.Uspjesno
                         && t.iznos > 0
                         && t.datumUplate.Year == godinaSada)
                .ToListAsync();

            var zaradaPoMjesecima = new double[12];
            foreach (var transakcija in transakcijeGodina)
                zaradaPoMjesecima[transakcija.datumUplate.Month - 1] += transakcija.iznos;

            var mjesecSada = DateTime.Now.Month;
            var zaradaOvajMjesec = zaradaPoMjesecima[mjesecSada - 1];
            var zaradaOvaGodina = zaradaPoMjesecima.Sum();

            ViewBag.ZaradaPoMjesecima = System.Text.Json.JsonSerializer.Serialize(zaradaPoMjesecima);
            ViewBag.ZaradaOvajMjesec = zaradaOvajMjesec;
            ViewBag.ZaradaOvaGodina = zaradaOvaGodina;
            ViewBag.Godina = godinaSada;

            if (user.Uloga == Uloga.Tutor)
            {
                ViewBag.CijenaPoSatu = user.CijenaPoSatu ?? 0;
                ViewBag.ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0;
            }

            var sviPredmeti = await _context.Predmet
                .OrderBy(p => p.naziv)
                .ToListAsync();

            var model = new TutorDashboardViewModel
            {
                Ime = user.Ime,
                BrojCasova = user.BrojOdrzanihCasova ?? 0,
                ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0,
                Balans = user.StanjeRacuna,
                NadolazaciTermini = nadolazaciDetalji
            };

            return View(model);
        }
        [Authorize]
        public async Task<IActionResult> Dashboard3()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            if (user.VerifikovanTutor != true)
                return View("VerifikacijaNaCekanju");

            var nadolazaciDetalji = await UcitajDetaljeNadolazecihTermina(user.Id);

            var godinaSada = DateTime.Now.Year;
            var transakcijeGodina = await UcitajUspjesneTransakcije(user.Id, godinaSada);

            var zaradaPoMjesecima = IzracunajZaraduPoMjesecima(transakcijeGodina);

            var mjesecSada = DateTime.Now.Month;
            var zaradaOvajMjesec = zaradaPoMjesecima[mjesecSada - 1];
            var zaradaOvaGodina = zaradaPoMjesecima.Sum();

            ViewBag.ZaradaPoMjesecima = System.Text.Json.JsonSerializer.Serialize(zaradaPoMjesecima);
            ViewBag.ZaradaOvajMjesec = zaradaOvajMjesec;
            ViewBag.ZaradaOvaGodina = zaradaOvaGodina;
            ViewBag.Godina = godinaSada;

            ViewBag.CijenaPoSatu = user.CijenaPoSatu ?? 0;
            ViewBag.ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0;

            var model = new TutorDashboardViewModel
            {
                Ime = user.Ime,
                BrojCasova = user.BrojOdrzanihCasova ?? 0,
                ProsjecnaOcjena = user.ProsjecnaOcjena ?? 0,
                Balans = user.StanjeRacuna,
                NadolazaciTermini = nadolazaciDetalji
            };

            return View(model);
        }
        private static double[] IzracunajZaraduPoMjesecima(IEnumerable<Transakcija> transakcije)
        {
            const int BrojMjeseciUGodini = 12;
            var zaradaPoMjesecima = new double[BrojMjeseciUGodini];

            foreach (var transakcija in transakcije)
                zaradaPoMjesecima[transakcija.datumUplate.Month - 1] += transakcija.iznos;

            return zaradaPoMjesecima;
        }
        private async Task<List<TerminDetaljiViewModel>>
    UcitajDetaljeNadolazecihTermina(string tutorId)
        {
            var termini = await _context.Termin
                .Where(t => t.idTutora == tutorId
                         && t.datumIVrijeme >= DateTime.Now)
                .OrderBy(t => t.datumIVrijeme)
                .Take(10)
                .ToListAsync();

            var predmetIds = termini.Where(t => t.idPredmeta.HasValue)
                .Select(t => t.idPredmeta!.Value).Distinct().ToList();

            var studentIds = termini.Where(t => !string.IsNullOrEmpty(t.idStudenta))
                .Select(t => t.idStudenta).Distinct().ToList();

            var predmeti = await _context.Predmet
                .Where(p => predmetIds.Contains(p.id))
                .ToDictionaryAsync(p => p.id);

            var studenti = await _context.Users
                .Where(u => studentIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            var detalji = new List<TerminDetaljiViewModel>(termini.Count);

            foreach (var t in termini)
            {
                Predmet? predmet = null;
                Korisnik? student = null;

                if (t.idPredmeta.HasValue)
                    predmeti.TryGetValue(t.idPredmeta.Value, out predmet);

                if (!string.IsNullOrEmpty(t.idStudenta))
                    studenti.TryGetValue(t.idStudenta, out student);

                detalji.Add(new TerminDetaljiViewModel
                {
                    Termin = t,
                    ImePredmeta = predmet?.naziv,
                    ImeStudenta = student != null
                        ? $"{student.Ime} {student.Prezime}"
                        : null
                });
            }

            return detalji;
        }
        private async Task<List<Transakcija>> UcitajUspjesneTransakcije(string tutorId, int godina)
        {
            return await _context.Transakcija
                .Where(t => t.idTutora == tutorId
                         && t.statusPlacanja == StatusPlacanja.Uspjesno
                         && t.iznos > 0
                         && t.datumUplate.Year == godina)
                .ToListAsync();
        }
        [Authorize]
        public async Task<IActionResult> StudentDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            if (user.VerifikovanTutor != true)
                return View("VerifikacijaNaCekanju");

            var termini = await _context.Termin
                .Where(t => t.idStudenta == user.Id && t.datumIVrijeme >= DateTime.Now)
                .OrderBy(t => t.datumIVrijeme)
                .Take(10)
                .ToListAsync();

            var nadolazaciDetalji = new List<TerminSaTutorom>();
            foreach (var t in termini)
            {
                var predmet = t.idPredmeta.HasValue
                    ? await _context.Predmet.FindAsync(t.idPredmeta.Value)
                    : null;

                var tutorKorisnik = await _context.Users.FindAsync(t.idTutora);

                nadolazaciDetalji.Add(new TerminSaTutorom
                {
                    Termin = t,
                    Tutor = tutorKorisnik ?? new Korisnik { Ime = "Nepoznat", Prezime = "tutor" },
                    Predmet = predmet
                });
            }

            var topTutori = await _context.Users
                .Where(u => u.Uloga == Uloga.Tutor && u.Id != user.Id && u.VerifikovanTutor == true)
                .OrderByDescending(u => u.ProsjecnaOcjena)
                .Take(4)
                .ToListAsync();

            var model = new StudentDashboardViewModel
            {
                Ime = user.Ime,
                Prezime = user.Prezime,
                NadolazaciTermini = nadolazaciDetalji,
                TopTutori = topTutori
            };

            return View("~/Views/Student/Dashboard.cshtml", model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OtkaziTermin(int terminId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return Unauthorized();

            var termin = await _context.Termin.FindAsync(terminId);
            if (termin == null || termin.idTutora != user.Id)
                return NotFound();

            if (termin.status == StatusTermina.Rezervisan && !string.IsNullOrEmpty(termin.idStudenta))
            {
                var student = await _context.Users.FindAsync(termin.idStudenta);
                if (student != null)
                {
                    student.StanjeRacuna += termin.cijena;
                    await _userManager.UpdateAsync(student);

                    _context.Obavjestenje.Add(new Obavjestenje
                    {
                        idKorisnika = student.Id,
                        naslov = "Termin otkazan ❌",
                        sadrzaj = $"Tutor {user.Ime} {user.Prezime} je otkazao vaš termin koji je bio zakazan za {termin.datumIVrijeme.ToString("dd.MM.yyyy. u HH:mm")}h. Novac od {termin.cijena:N2} KM je vraćen na vaš račun.",
                        datumSlanja = DateTime.UtcNow,
                        procitano = false
                    });
                }
            }

            _context.Termin.Remove(termin);
            await _context.SaveChangesAsync();

            TempData["Uspjeh"] = "Termin je uspješno otkazan.";
            return RedirectToAction("Dashboard");
        }

        [AllowAnonymous]
        public async Task<IActionResult> Profil(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            var korisnikPredmeti = await _context.KorisnikPredmet
                .Where(kp => kp.idKorisnika == id)
                .ToListAsync();

            var idPredmeta = korisnikPredmeti.Select(kp => kp.idPredmeta).ToList();

            var predmeti = await _context.Predmet
                .Where(p => idPredmeta.Contains(p.id))
                .ToListAsync();

            var recenzijeRaw = await _context.Recenzija
                .Where(r => r.idTutora == id)
                .OrderByDescending(r => r.datumRecenzije)
                .ToListAsync();

            var stvarnaProsjecna = recenzijeRaw.Any()
                ? recenzijeRaw.Average(r => r.ocjena)
                : 0;

            if (tutor.ProsjecnaOcjena != stvarnaProsjecna)
            {
                tutor.ProsjecnaOcjena = stvarnaProsjecna;
                await _userManager.UpdateAsync(tutor);
            }

            var recenzijeViewModel = new List<RecenzijaViewModel>();
            foreach (var rec in recenzijeRaw)
            {
                var student = await _context.Users.FindAsync(rec.idStudenta);
                recenzijeViewModel.Add(new RecenzijaViewModel
                {
                    Recenzija = rec,
                    ImeStudenta = student?.Ime ?? "Student"
                });
            }

            var dostupniTermini = await _context.Termin
                .Where(t => t.idTutora == id
                         && t.datumIVrijeme >= DateTime.Now
                         && t.status == StatusTermina.Slobodan)
                .OrderBy(t => t.datumIVrijeme)
                .ToListAsync();

            var terminPredmeti = new Dictionary<int, string>();
            foreach (var t in dostupniTermini)
            {
                if (t.idPredmeta.HasValue)
                {
                    var p = await _context.Predmet.FindAsync(t.idPredmeta.Value);
                    terminPredmeti[t.id] = p?.naziv ?? "—";
                }
            }
            ViewBag.TerminPredmeti = terminPredmeti;

            var prosjecna = recenzijeRaw.Any() ? recenzijeRaw.Average(r => r.ocjena) : 0;

            var model = new TutorProfilViewModel
            {
                Tutor = tutor,
                Predmeti = predmeti,
                Recenzije = recenzijeViewModel,
                DostupniTermini = dostupniTermini,
                ProsjecnaOcjena = prosjecna,
                UkupnoRecenzija = recenzijeRaw.Count
            };

            return View(model);
        }

        [NonAction]
        public async Task<IActionResult> Profil1(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            var korisnikPredmeti = await _context.KorisnikPredmet
                .Where(kp => kp.idKorisnika == id)
                .ToListAsync();

            var idPredmeta = korisnikPredmeti.Select(kp => kp.idPredmeta).ToList();

            var predmeti = await _context.Predmet
                .Where(p => idPredmeta.Contains(p.id))
                .ToListAsync();

            var recenzijeRaw = await _context.Recenzija
                .Where(r => r.idTutora == id)
                .OrderByDescending(r => r.datumRecenzije)
                .ToListAsync();

            var stvarnaProsjecna = recenzijeRaw.Any()
                ? recenzijeRaw.Average(r => r.ocjena)
                : 0;

            if (tutor.ProsjecnaOcjena != stvarnaProsjecna)
            {
                tutor.ProsjecnaOcjena = stvarnaProsjecna;
                await _userManager.UpdateAsync(tutor);
            }

            var recenzijeViewModel = new List<RecenzijaViewModel>();
            foreach (var rec in recenzijeRaw)
            {
                var student = await _context.Users.FindAsync(rec.idStudenta);
                recenzijeViewModel.Add(new RecenzijaViewModel
                {
                    Recenzija = rec,
                    ImeStudenta = student?.Ime ?? "Student"
                });
            }

            var dostupniTermini = await _context.Termin
                .Where(t => t.idTutora == id
                         && t.datumIVrijeme >= DateTime.Now
                         && t.status == StatusTermina.Slobodan)
                .OrderBy(t => t.datumIVrijeme)
                .ToListAsync();

            var terminPredmeti = new Dictionary<int, string>();
            foreach (var t in dostupniTermini)
            {
                if (t.idPredmeta.HasValue)
                {
                    var p = await _context.Predmet.FindAsync(t.idPredmeta.Value);
                    terminPredmeti[t.id] = p?.naziv ?? "—";
                }
            }
            ViewBag.TerminPredmeti = terminPredmeti;


            var model = new TutorProfilViewModel
            {
                Tutor = tutor,
                Predmeti = predmeti,
                Recenzije = recenzijeViewModel,
                DostupniTermini = dostupniTermini,
                ProsjecnaOcjena = stvarnaProsjecna,
                UkupnoRecenzija = recenzijeRaw.Count
            };

            return View(model);
        }

        [NonAction]
        public async Task<IActionResult> Profil2(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            var idPredmeta = await _context.KorisnikPredmet
    .Where(kp => kp.idKorisnika == id)
    .Select(kp => kp.idPredmeta)
    .ToListAsync();

            var predmeti = await _context.Predmet
                .Where(p => idPredmeta.Contains(p.id))
                .ToListAsync();

            var recenzijeRaw = await _context.Recenzija
                .Where(r => r.idTutora == id)
                .OrderByDescending(r => r.datumRecenzije)
                .ToListAsync();

            var stvarnaProsjecna = recenzijeRaw.Any()
                ? recenzijeRaw.Average(r => r.ocjena)
                : 0;

            if (tutor.ProsjecnaOcjena != stvarnaProsjecna)
            {
                tutor.ProsjecnaOcjena = stvarnaProsjecna;
                await _userManager.UpdateAsync(tutor);
            }

            var recenzijeViewModel = new List<RecenzijaViewModel>();
            foreach (var rec in recenzijeRaw)
            {
                var student = await _context.Users.FindAsync(rec.idStudenta);
                recenzijeViewModel.Add(new RecenzijaViewModel
                {
                    Recenzija = rec,
                    ImeStudenta = student?.Ime ?? "Student"
                });
            }

            var dostupniTermini = await _context.Termin
                .Where(t => t.idTutora == id
                         && t.datumIVrijeme >= DateTime.Now
                         && t.status == StatusTermina.Slobodan)
                .OrderBy(t => t.datumIVrijeme)
                .ToListAsync();

            var terminPredmeti = new Dictionary<int, string>();
            foreach (var t in dostupniTermini)
            {
                if (t.idPredmeta.HasValue)
                {
                    var p = await _context.Predmet.FindAsync(t.idPredmeta.Value);
                    terminPredmeti[t.id] = p?.naziv ?? "—";
                }
            }
            ViewBag.TerminPredmeti = terminPredmeti;


            var model = new TutorProfilViewModel
            {
                Tutor = tutor,
                Predmeti = predmeti,
                Recenzije = recenzijeViewModel,
                DostupniTermini = dostupniTermini,
                ProsjecnaOcjena = stvarnaProsjecna,
                UkupnoRecenzija = recenzijeRaw.Count
            };

            return View(model);
        }

        [NonAction]
        public async Task<IActionResult> Profil3(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            var idPredmeta = await _context.KorisnikPredmet
    .Where(kp => kp.idKorisnika == id)
    .Select(kp => kp.idPredmeta)
    .ToListAsync();

            var predmeti = await _context.Predmet
                .Where(p => idPredmeta.Contains(p.id))
                .ToListAsync();

            var recenzijeRaw = await _context.Recenzija
                .Where(r => r.idTutora == id)
                .OrderByDescending(r => r.datumRecenzije)
                .ToListAsync();

            var stvarnaProsjecna = recenzijeRaw.Any()
                ? recenzijeRaw.Average(r => r.ocjena)
                : 0;

            if (tutor.ProsjecnaOcjena != stvarnaProsjecna)
            {
                tutor.ProsjecnaOcjena = stvarnaProsjecna;
                await _userManager.UpdateAsync(tutor);
            }

            var studentiIds = recenzijeRaw
    .Select(r => r.idStudenta)
    .Where(id => id != null)
    .Distinct()
    .ToList();

            var studenti = await _context.Users
                .Where(s => studentiIds.Contains(s.Id))
                .ToListAsync();

            var studentiDictionary = studenti
                .ToDictionary(s => s.Id, s => s.Ime);

            var recenzijeViewModel = new List<RecenzijaViewModel>();

            foreach (var rec in recenzijeRaw)
            {
                string imeStudenta = "Student";

                if (rec.idStudenta != null &&
                    studentiDictionary.TryGetValue(rec.idStudenta, out var ime))
                {
                    imeStudenta = ime ?? "Student";
                }

                recenzijeViewModel.Add(new RecenzijaViewModel
                {
                    Recenzija = rec,
                    ImeStudenta = imeStudenta
                });
            }

            var dostupniTermini = await _context.Termin
                .Where(t => t.idTutora == id
                         && t.datumIVrijeme >= DateTime.Now
                         && t.status == StatusTermina.Slobodan)
                .OrderBy(t => t.datumIVrijeme)
                .ToListAsync();

            var terminiPredmetiIds = dostupniTermini
    .Where(t => t.idPredmeta.HasValue)
    .Select(t => t.idPredmeta.Value)
    .Distinct()
    .ToList();

            var predmetiTermina = await _context.Predmet
                .Where(p => terminiPredmetiIds.Contains(p.id))
                .ToListAsync();

            var predmetiDictionary = predmetiTermina
                .ToDictionary(p => p.id, p => p.naziv);

            var terminPredmeti = new Dictionary<int, string>();

            foreach (var t in dostupniTermini)
            {
                if (t.idPredmeta.HasValue)
                {
                    terminPredmeti[t.id] =
                        predmetiDictionary.TryGetValue(
                            t.idPredmeta.Value, out var naziv)
                            ? naziv ?? "—"
                            : "—";
                }
            }
            ViewBag.TerminPredmeti = terminPredmeti;


            var model = new TutorProfilViewModel
            {
                Tutor = tutor,
                Predmeti = predmeti,
                Recenzije = recenzijeViewModel,
                DostupniTermini = dostupniTermini,
                ProsjecnaOcjena = stvarnaProsjecna,
                UkupnoRecenzija = recenzijeRaw.Count
            };

            return View(model);
        }

        [NonAction]
        public async Task<IActionResult> Profil4(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);

            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();

            var predmeti = await DohvatiPredmeteProfilaAsync(id);
            var recenzije = await DohvatiRecenzijeProfilaAsync(id);

            var prosjecnaOcjena =
                await AzurirajOcjenuProfilaAsync(tutor, recenzije);

            var recenzijeViewModel =
                await KreirajRecenzijeProfilaAsync(recenzije);

            var dostupniTermini =
                await DohvatiTermineProfilaAsync(id);

            ViewBag.TerminPredmeti =
                await KreirajNaziveTerminaAsync(dostupniTermini);

            var model = new TutorProfilViewModel
            {
                Tutor = tutor,
                Predmeti = predmeti,
                Recenzije = recenzijeViewModel,
                DostupniTermini = dostupniTermini,
                ProsjecnaOcjena = prosjecnaOcjena,
                UkupnoRecenzija = recenzije.Count
            };

            return View(model);
        }

        private async Task<List<Predmet>> DohvatiPredmeteProfilaAsync(
            string tutorId)
        {
            var predmetiIds = await _context.KorisnikPredmet
                .Where(kp => kp.idKorisnika == tutorId)
                .Select(kp => kp.idPredmeta)
                .ToListAsync();

            return await _context.Predmet
                .Where(p => predmetiIds.Contains(p.id))
                .ToListAsync();
        }

        private async Task<List<Recenzija>> DohvatiRecenzijeProfilaAsync(
            string tutorId)
        {
            return await _context.Recenzija
                .Where(r => r.idTutora == tutorId)
                .OrderByDescending(r => r.datumRecenzije)
                .ToListAsync();
        }

        private async Task<double> AzurirajOcjenuProfilaAsync(
            Korisnik tutor, List<Recenzija> recenzije)
        {
            double prosjecnaOcjena = recenzije.Count > 0
                ? recenzije.Average(r => r.ocjena)
                : 0;

            if (tutor.ProsjecnaOcjena != prosjecnaOcjena)
            {
                tutor.ProsjecnaOcjena = prosjecnaOcjena;
                await _userManager.UpdateAsync(tutor);
            }

            return prosjecnaOcjena;
        }

        private async Task<List<RecenzijaViewModel>>
            KreirajRecenzijeProfilaAsync(List<Recenzija> recenzije)
        {
            const string podrazumijevanoIme = "Student";

            var studentiIds = recenzije
                .Select(r => r.idStudenta)
                .Where(id => id != null)
                .Distinct()
                .ToList();

            var studenti = await _context.Users
                .Where(s => studentiIds.Contains(s.Id))
                .ToListAsync();

            var imenaStudenata = studenti
                .ToDictionary(s => s.Id, s => s.Ime);

            return recenzije.Select(rec => new RecenzijaViewModel
            {
                Recenzija = rec,
                ImeStudenta = rec.idStudenta != null
                    ? imenaStudenata.GetValueOrDefault(rec.idStudenta)
                        ?? podrazumijevanoIme
                    : podrazumijevanoIme
            }).ToList();
        }

        private async Task<List<Termin>> DohvatiTermineProfilaAsync(
            string tutorId)
        {
            return await _context.Termin
                .Where(t => t.idTutora == tutorId
                         && t.datumIVrijeme >= DateTime.Now
                         && t.status == StatusTermina.Slobodan)
                .OrderBy(t => t.datumIVrijeme)
                .ToListAsync();
        }

        private async Task<Dictionary<int, string>>
            KreirajNaziveTerminaAsync(List<Termin> termini)
        {
            const string podrazumijevaniNaziv = "—";

            var predmetiIds = termini
                .Where(t => t.idPredmeta.HasValue)
                .Select(t => t.idPredmeta.GetValueOrDefault())
                .Distinct()
                .ToList();

            var predmeti = await _context.Predmet
                .Where(p => predmetiIds.Contains(p.id))
                .ToListAsync();

            var naziviPredmeta = predmeti
                .ToDictionary(p => p.id, p => p.naziv);

            return termini
                .Where(t => t.idPredmeta.HasValue)
                .ToDictionary(
                    t => t.id,
                    t => naziviPredmeta.GetValueOrDefault(
                        t.idPredmeta.GetValueOrDefault())
                        ?? podrazumijevaniNaziv);
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RezervisiTermin(int terminId, int predmetId, TipInstrukcija tipInstrukcija)
        {
            var korisnik = await _userManager.GetUserAsync(User);
            if (korisnik == null || (korisnik.Uloga != Uloga.Student && korisnik.Uloga != Uloga.Tutor))
                return Unauthorized();

            var korisnikSvjez = await _context.Users.FindAsync(korisnik.Id);
            if (korisnikSvjez == null)
                return Unauthorized();

            var termin = await _context.Termin.FindAsync(terminId);
            if (termin == null || termin.status != StatusTermina.Slobodan || termin.datumIVrijeme < DateTime.Now)
            {
                TempData["Greska"] = "Termin nije dostupan.";
                return RedirectToAction("Profil", new { id = termin?.idTutora });
            }

            if (termin.idTutora == korisnikSvjez.Id)
            {
                TempData["Greska"] = "Ne možete rezervisati vlastiti termin.";
                return RedirectToAction("Profil", new { id = korisnikSvjez.Id });
            }

            var tutor = await _userManager.FindByIdAsync(termin.idTutora);
            if (tutor == null) return NotFound();

            double cijena = tutor.CijenaPoSatu ?? 0;

            if (korisnikSvjez.StanjeRacuna < cijena)
            {
                TempData["GreskaNovcenik"] = $"Nemate dovoljno sredstava na novčaniku! Potrebno: {cijena:N2} KM, dostupno: {korisnikSvjez.StanjeRacuna:N2} KM.";
                return RedirectToAction("Profil", new { id = tutor.Id });
            }

            var predmet = await _context.Predmet.FindAsync(predmetId);

            termin.idStudenta = korisnikSvjez.Id;
            termin.idPredmeta = predmetId;
            if (termin.tipInstrukcija == TipInstrukcija.Hibridno)
                termin.tipInstrukcija = tipInstrukcija;
            termin.status = StatusTermina.Rezervisan;
            termin.cijena = cijena;

            _context.Obavjestenje.Add(new Obavjestenje
            {
                idKorisnika = tutor.Id,
                naslov = "Novi termin rezervisan 📅",
                sadrzaj = $"{korisnikSvjez.Ime} {korisnikSvjez.Prezime} je rezervisao vaš termin " +
                          $"{termin.datumIVrijeme:dd.MM.yyyy. u HH:mm}h " +
                          $"({tipInstrukcija}). Unesite mjesto održavanja.",
                datumSlanja = DateTime.UtcNow,
                procitano = false,
                idTermina = termin.id
            });

            await _context.SaveChangesAsync();
            await _userManager.UpdateAsync(korisnikSvjez);

            TempData["Uspjeh"] = "Termin uspješno rezervisan! Novac će biti skinut kada potvrdite prisustvo.";

            if (korisnikSvjez.Uloga == Uloga.Tutor)
                return RedirectToAction("StudentDashboard");
            else
                return RedirectToAction("Dashboard", "Student");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OstaviRecenziju(string tutorId, int ocjena, string komentar)
        {
            var student = await _userManager.GetUserAsync(User);
            if (student == null || (student.Uloga != Uloga.Student && student.Uloga != Uloga.Tutor))
                return Unauthorized();

            var imaOdrzanCas = await _context.Termin
                .AnyAsync(t => t.idStudenta == student.Id
                            && t.idTutora == tutorId
                            && t.status == StatusTermina.Odrzan);

            if (!imaOdrzanCas)
            {
                TempData["Greska"] = "Možete ostaviti recenziju samo nakon održanog časa.";
                return RedirectToAction("Profil", new { id = tutorId });
            }

            var postojiRecenzija = await _context.Recenzija
                .AnyAsync(r => r.idStudenta == student.Id && r.idTutora == tutorId);

            if (postojiRecenzija)
            {
                TempData["Greska"] = "Već ste ostavili recenziju za ovog tutora.";
                return RedirectToAction("Profil", new { id = tutorId });
            }

            var recenzija = new Recenzija
            {
                idStudenta = student.Id,
                idTutora = tutorId,
                ocjena = Math.Clamp(ocjena, 1, 5),
                komentar = komentar,
                datumRecenzije = DateTime.UtcNow
            };

            _context.Recenzija.Add(recenzija);
            await _context.SaveChangesAsync();

            var sve = await _context.Recenzija.Where(r => r.idTutora == tutorId).ToListAsync();
            var tutor = await _userManager.FindByIdAsync(tutorId);
            if (tutor != null)
            {
                tutor.ProsjecnaOcjena = sve.Average(r => r.ocjena);
                await _userManager.UpdateAsync(tutor);
            }

            TempData["Uspjeh"] = "Recenzija uspješno objavljena!";
            return RedirectToAction("Profil", new { id = tutorId });
        }

        public async Task<IActionResult> Index()
        {
            var tutori = await _context.Users
                .Where(k => k.Uloga == Uloga.Tutor && k.VerifikovanTutor == true)
                .ToListAsync();
            return View(tutori);
        }

        public async Task<IActionResult> Detalji(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return NotFound();
            return View(tutor);
        }

        public IActionResult Kreiraj() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kreiraj(string ime, string prezime, string email, string lozinka, double cijenaPoSatu)
        {
            var korisnik = new Korisnik
            {
                Ime = ime,
                Prezime = prezime,
                Email = email,
                UserName = email,
                Uloga = Uloga.Tutor,
                CijenaPoSatu = cijenaPoSatu,
                ProsjecnaOcjena = 0,
                BrojOdrzanihCasova = 0,
                DatumRegistracije = DateTime.UtcNow,
                VerifikovanTutor = true
            };
            var rezultat = await _userManager.CreateAsync(korisnik, lozinka);
            if (rezultat.Succeeded) return RedirectToAction(nameof(Index));
            foreach (var greska in rezultat.Errors)
                ModelState.AddModelError("", greska.Description);
            return View();
        }

        public async Task<IActionResult> Uredi(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor) return NotFound();
            return View(tutor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Uredi(string id, double cijenaPoSatu)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor) return NotFound();
            tutor.CijenaPoSatu = cijenaPoSatu;
            await _userManager.UpdateAsync(tutor);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Obrisi(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor) return NotFound();
            await _userManager.DeleteAsync(tutor);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Pretraga(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return RedirectToAction("Dashboard", "Student");

            var tutoriPoImenu = await _context.Users
                .Where(u => u.Uloga == Uloga.Tutor && u.VerifikovanTutor == true &&
                            (u.Ime + " " + u.Prezime).Contains(q))
                .ToListAsync();

            var predmetiIds = await _context.Predmet
                .Where(p => p.naziv.Contains(q))
                .Select(p => p.id)
                .ToListAsync();

            var tutoriPoPredmetu = await _context.KorisnikPredmet
                .Where(kp => predmetiIds.Contains(kp.idPredmeta))
                .Select(kp => kp.idKorisnika)
                .Distinct()
                .ToListAsync();

            var tutoriPoPredmetuKorisnici = await _context.Users
                .Where(u => tutoriPoPredmetu.Contains(u.Id) && u.Uloga == Uloga.Tutor && u.VerifikovanTutor == true)
                .ToListAsync();

            var sviTutori = tutoriPoImenu
                .Union(tutoriPoPredmetuKorisnici)
                .DistinctBy(t => t.Id)
                .ToList();

            return View(sviTutori);
        }

        public async Task<IActionResult> RezervacijaTermina(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor) return NotFound();

            var korisnikPredmeti = await _context.KorisnikPredmet
                .Where(kp => kp.idKorisnika == id).ToListAsync();

            var idPredmeta = korisnikPredmeti.Select(kp => kp.idPredmeta).ToList();
            var predmeti = await _context.Predmet
                .Where(p => idPredmeta.Contains(p.id)).ToListAsync();
            var dostupniTermini = await _context.Termin
                .Where(t => t.idTutora == id && t.datumIVrijeme >= DateTime.Now
                         && t.status == StatusTermina.Slobodan)
                .OrderBy(t => t.datumIVrijeme).ToListAsync();

            var terminPredmeti = new Dictionary<int, string>();
            foreach (var t in dostupniTermini)
            {
                if (t.idPredmeta.HasValue)
                {
                    var p = await _context.Predmet.FindAsync(t.idPredmeta.Value);
                    terminPredmeti[t.id] = p?.naziv ?? "";
                }
            }
            ViewBag.TerminPredmeti = terminPredmeti;

            var model = new TutorProfilViewModel
            {
                Tutor = tutor,
                Predmeti = predmeti,
                DostupniTermini = dostupniTermini
            };
            return View(model);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Recenzije(string id)
        {
            var tutor = await _userManager.FindByIdAsync(id);
            if (tutor == null || tutor.Uloga != Uloga.Tutor) return NotFound();

            var recenzijeRaw = await _context.Recenzija
                .Where(r => r.idTutora == id)
                .OrderByDescending(r => r.datumRecenzije).ToListAsync();

            var recenzijeViewModel = new List<RecenzijaViewModel>();
            foreach (var rec in recenzijeRaw)
            {
                var student = await _context.Users.FindAsync(rec.idStudenta);
                recenzijeViewModel.Add(new RecenzijaViewModel
                {
                    Recenzija = rec,
                    ImeStudenta = student?.Ime ?? "Student"
                });
            }

            var prosjecna = recenzijeRaw.Any() ? recenzijeRaw.Average(r => r.ocjena) : 0;

            var model = new TutorProfilViewModel
            {
                Tutor = tutor,
                Recenzije = recenzijeViewModel,
                ProsjecnaOcjena = prosjecna,
                UkupnoRecenzija = recenzijeRaw.Count
            };
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> MojiCasovi()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            if (user.VerifikovanTutor != true)
                return View("VerifikacijaNaCekanju");

            var termini = await _context.Termin
                .Where(t => t.idTutora == user.Id)
                .OrderByDescending(t => t.datumIVrijeme)
                .ToListAsync();

            var model = new List<TerminSaTutorom>();
            foreach (var termin in termini)
            {
                var studentKorisnik = await _context.Users.FindAsync(termin.idStudenta);
                var predmet = termin.idPredmeta.HasValue
                    ? await _context.Predmet.FindAsync(termin.idPredmeta.Value)
                    : null;

                model.Add(new TerminSaTutorom
                {
                    Termin = termin,
                    Tutor = studentKorisnik ?? new Korisnik { Ime = "Nije", Prezime = "rezervisano" },
                    Predmet = predmet
                });
            }

            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> KreirajTermin()
        {
            var tutor = await _userManager.GetUserAsync(User);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return Forbid();

            if (tutor.VerifikovanTutor != true)
                return View("VerifikacijaNaCekanju");

            var predmeti = await _context.KorisnikPredmet
                .Where(kp => kp.idKorisnika == tutor.Id)
                .Join(_context.Predmet, kp => kp.idPredmeta, p => p.id, (kp, p) => p)
                .ToListAsync();

            ViewBag.Predmeti = predmeti;
            ViewBag.CijenaPoSatu = tutor.CijenaPoSatu ?? 0;
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KreirajTermin(DateTime datumIVrijeme, int idPredmeta, TipInstrukcija tipInstrukcija)
        {
            var tutor = await _userManager.GetUserAsync(User);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return Forbid();

            var termin = new Termin
            {
                idTutora = tutor.Id,
                idStudenta = string.Empty,
                idPredmeta = idPredmeta,
                datumIVrijeme = datumIVrijeme,
                tipInstrukcija = tipInstrukcija,
                status = StatusTermina.Slobodan,
                cijena = tutor.CijenaPoSatu ?? 0
            };

            _context.Add(termin);
            await _context.SaveChangesAsync();

            return RedirectToAction("MojiCasovi");
        }

        [Authorize]
        public async Task<IActionResult> UnesMjestoCasa(int terminId)
        {
            var tutor = await _userManager.GetUserAsync(User);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return Forbid();

            var termin = await _context.Termin.FindAsync(terminId);
            if (termin == null || termin.idTutora != tutor.Id)
                return NotFound();

            var predmet = termin.idPredmeta.HasValue
                ? await _context.Predmet.FindAsync(termin.idPredmeta.Value)
                : null;

            ViewBag.Predmet = predmet?.naziv ?? "—";
            return View(termin);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnesMjestoCasa(int terminId, string mjestoCasa)
        {
            var tutor = await _userManager.GetUserAsync(User);
            if (tutor == null || tutor.Uloga != Uloga.Tutor)
                return Forbid();

            var termin = await _context.Termin.FindAsync(terminId);
            if (termin == null || termin.idTutora != tutor.Id)
                return NotFound();

            termin.mjestoCasa = mjestoCasa;
            _context.Update(termin);

            if (!string.IsNullOrEmpty(termin.idStudenta))
            {
                var jeOnline = termin.tipInstrukcija == TipInstrukcija.Online;
                _context.Obavjestenje.Add(new Obavjestenje
                {
                    idKorisnika = termin.idStudenta,
                    naslov = jeOnline ? "Link za online čas 🔗" : "Lokacija časa 📍",
                    sadrzaj = jeOnline
                        ? $"Tutor {tutor.Ime} {tutor.Prezime} je podijelio link za vaš online čas: {mjestoCasa} (termin: {termin.datumIVrijeme:dd.MM.yyyy. u HH:mm}h)."
                        : $"Tutor {tutor.Ime} {tutor.Prezime} je unio lokaciju vašeg časa: {mjestoCasa} (termin: {termin.datumIVrijeme:dd.MM.yyyy. u HH:mm}h).",
                    datumSlanja = DateTime.UtcNow,
                    procitano = false,
                    idTermina = termin.id
                });
            }

            await _context.SaveChangesAsync();

            TempData["Uspjeh"] = "Mjesto časa sačuvano, student je obaviješten.";
            return RedirectToAction("MojiCasovi");
        }

        [Authorize]
        public async Task<IActionResult> QrKod(int terminId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            var termin = await _context.Termin.FindAsync(terminId);
            if (termin == null || termin.idTutora != user.Id)
                return NotFound();

            var predmet = termin.idPredmeta.HasValue
                ? await _context.Predmet.FindAsync(termin.idPredmeta.Value)
                : null;

            if (string.IsNullOrEmpty(termin.qrKod))
            {
                termin.qrKod = $"EARNLEARN-{termin.id}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
                _context.Update(termin);
                await _context.SaveChangesAsync();
            }

            var qrUrl = Url.Action("PotvrdPrisustvo", "Termins",
                new { kod = termin.qrKod },
                Request.Scheme);

            ViewBag.Termin = termin;
            ViewBag.Predmet = predmet?.naziv ?? "Nepoznat predmet";
            ViewBag.QrKodString = termin.qrKod;
            ViewBag.QrUrlZaSkeniranje = qrUrl;

            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZavrsiCas(int terminId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return Unauthorized();

            var termin = await _context.Termin.FindAsync(terminId);
            if (termin == null || termin.idTutora != user.Id)
                return NotFound();

            termin.status = StatusTermina.Odrzan;
            _context.Update(termin);
            user.BrojOdrzanihCasova = (user.BrojOdrzanihCasova ?? 0) + 1;
            await _userManager.UpdateAsync(user);
            await _context.SaveChangesAsync();

            TempData["Uspjeh"] = "Čas je uspješno završen.";
            return RedirectToAction("Dashboard");
        }

        [Authorize]
        public async Task<IActionResult> Novcanik()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            var transakcije = await _context.Transakcija
                .Where(t => t.idTutora == user.Id && t.iznos > 0)
                .OrderByDescending(t => t.datumUplate)
                .Take(20)
                .ToListAsync();

            ViewBag.StanjeRacuna = user.StanjeRacuna;
            ViewBag.UkupnoZaradeno = transakcije
                .Where(t => t.statusPlacanja == StatusPlacanja.Uspjesno)
                .Sum(t => t.iznos);

            return View(transakcije);
        }

        [Authorize]
        public async Task<IActionResult> Obavjestenja()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.Uloga != Uloga.Tutor)
                return RedirectToAction("Index", "Home");

            var obavjestenja = await _context.Obavjestenje
                .Where(o => o.idKorisnika == user.Id)
                .OrderByDescending(o => o.datumSlanja)
                .ToListAsync();

            foreach (var o in obavjestenja.Where(o => !o.procitano))
                o.procitano = true;
            await _context.SaveChangesAsync();

            var model = new List<ObavjestenjeViewModel>();
            foreach (var o in obavjestenja)
            {
                bool mjestoCasaUneseno = false;
                if (o.idTermina.HasValue)
                {
                    var termin = await _context.Termin.FindAsync(o.idTermina.Value);
                    mjestoCasaUneseno = !string.IsNullOrEmpty(termin?.mjestoCasa);
                }
                model.Add(new ObavjestenjeViewModel
                {
                    Obavjestenje = o,
                    MjestoCasaUneseno = mjestoCasaUneseno
                });
            }

            return View(model);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> DohvatiNotifikacije()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var obavjestenja = await _context.Obavjestenje
                .Where(o => o.idKorisnika == user.Id)
                .OrderByDescending(o => o.datumSlanja)
                .Take(10)
                .ToListAsync();

            var result = new List<object>();
            foreach (var o in obavjestenja)
            {
                bool mjestoCasaUneseno = false;
                if (o.idTermina.HasValue)
                {
                    var termin = await _context.Termin.FindAsync(o.idTermina.Value);
                    mjestoCasaUneseno = !string.IsNullOrEmpty(termin?.mjestoCasa);
                }
                result.Add(new
                {
                    o.id,
                    o.naslov,
                    o.sadrzaj,
                    o.datumSlanja,
                    o.procitano,
                    o.idTermina,
                    mjestoCasaUneseno
                });
            }

            return Json(result);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> BrojNotifikacija()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var broj = await _context.Obavjestenje
                .CountAsync(o => o.idKorisnika == user.Id && !o.procitano);

            return Json(new { broj });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OznaciProcitanim(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var obavjestenje = await _context.Obavjestenje
                .FirstOrDefaultAsync(o => o.id == id && o.idKorisnika == user.Id);

            if (obavjestenje != null)
            {
                obavjestenje.procitano = true;
                await _context.SaveChangesAsync();
            }

            return Ok();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OznaciSveProcitanim()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var neprocitana = await _context.Obavjestenje
                .Where(o => o.idKorisnika == user.Id && !o.procitano)
                .ToListAsync();

            foreach (var o in neprocitana)
                o.procitano = true;

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}