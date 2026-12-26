using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Earn_Learn.Controllers;
using Earn_Learn.Enums;
using Earn_Learn.Models;
using Microsoft.AspNetCore.Mvc;
using Task21Tests.Infrastructure;

var config = ManualConfig.CreateEmpty()
    .AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance)
        .WithWarmupCount(50).WithIterationCount(1000)
        .WithInvocationCount(1).WithUnrollFactor(1))
    .AddDiagnoser(MemoryDiagnoser.Default)
    .AddLogger(ConsoleLogger.Default)
    .AddColumnProvider(DefaultColumnProviders.Instance)
    .WithOptions(ConfigOptions.DisableLogFile)
    .WithArtifactsPath(Path.Combine(Path.GetTempPath(), "DashboardBenchmarkDotNet"));

BenchmarkRunner.Run<DashboardBaselineBenchmark>(config);

public class DashboardBaselineBenchmark
{
    private TestFixtureTask21 _fixture = null!;
    private TutorController _controller = null!;

    [BenchmarkDotNet.Attributes.GlobalSetup]
    public void Pripremi()
    {
        _fixture = new TestFixtureTask21();
        var tutor = _fixture.AddUser("tutor", Uloga.Tutor, balance: 120, hourPrice: 25);
        tutor.ProsjecnaOcjena = 4.8;
        tutor.BrojOdrzanihCasova = 42;
        _fixture.LoginAs(tutor);

        for (int i = 1; i <= 10; i++)
        {
            var student = _fixture.AddUser($"student-{i}");
            var termin = _fixture.AddTermin(tutor.Id, StatusTermina.Rezervisan, student.Id);
            termin.idPredmeta = i;
        }

        int godina = DateTime.Now.Year;
        for (int mjesec = 1; mjesec <= 12; mjesec++)
            for (int i = 0; i < 10; i++)
                _fixture.Db.Transakcija.Add(new Transakcija
                {
                    idTutora = tutor.Id, statusPlacanja = StatusPlacanja.Uspjesno,
                    iznos = 10 + i, datumUplate = new DateTime(godina, mjesec, 1)
                });
        _fixture.Db.SaveChanges();
        _controller = _fixture.Tutor();
    }

    [BenchmarkDotNet.Attributes.IterationSetup]
    public void OcistiStanje()
    {
        _fixture.Db.ChangeTracker.Clear();
        _fixture.Users.Invocations.Clear();
    }

    [BenchmarkDotNet.Attributes.Benchmark]
    public Task<IActionResult> Dashboard1() => _controller.Dashboard1();

    [BenchmarkDotNet.Attributes.GlobalCleanup]
    public void Zavrsi() => _fixture.Dispose();
}
