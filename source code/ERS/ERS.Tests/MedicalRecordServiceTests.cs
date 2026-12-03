using ERS.Core.Models;
using ERS.Core.Services;
using Xunit;

namespace ERS.Tests;

public class MedicalRecordServiceTests
{
    private static CreateMedicalRecordRequest MakeRequest(
        int patientId = 1057,
        int doctorId = 1027,
        DateTime? visitDate = null,
        decimal weightKg = 70m,
        decimal heightCm = 175m,
        string bloodPressure = "120/80",
        decimal temperatureF = 98.6m,
        string diagnosis = "General Checkup",
        string treatment = "Advice",
        DateTime? nextVisit = null)
        => new(
            patientId,
            doctorId,
            visitDate ?? new DateTime(2026, 12, 3, 14, 30, 0),
            weightKg,
            heightCm,
            bloodPressure,
            temperatureF,
            diagnosis,
            treatment,
            nextVisit);

    [Fact]
    public void Create_ValidRequest_StoresRecordNormalizesDatesAndComputesMetrics()
    {
        var service = new MedicalRecordService(startingId: 3001);

        MedicalRecord created = service.Create(MakeRequest(
            weightKg: 75m,
            heightCm: 175m,
            bloodPressure: " 120/80 ",
            temperatureF: 101.2m,
            diagnosis: " Viral Fever ",
            treatment: " Rest and Hydration ",
            nextVisit: new DateTime(2026, 12, 10, 9, 15, 0)));

        Assert.Equal(3001, created.Id);
        Assert.Equal(new DateTime(2026, 12, 3), created.VisitDate);
        Assert.Equal(new DateTime(2026, 12, 10), created.NextVisit);
        Assert.Equal("120/80", created.BloodPressure);
        Assert.Equal("Viral Fever", created.Diagnosis);
        Assert.Equal("Rest and Hydration", created.Treatment);
        Assert.Equal(24.49m, created.Bmi);
        Assert.True(created.HasFever);
        Assert.True(created.IsFollowUpRequired);
        Assert.Same(created, service.GetById(3001));
    }

    [Theory]
    [InlineData(0, 1027, 70, 175, 98.6)]
    [InlineData(1057, 0, 70, 175, 98.6)]
    [InlineData(1057, 1027, 0, 175, 98.6)]
    [InlineData(1057, 1027, 501, 175, 98.6)]
    [InlineData(1057, 1027, 70, 0, 98.6)]
    [InlineData(1057, 1027, 70, 301, 98.6)]
    [InlineData(1057, 1027, 70, 175, 84.9)]
    [InlineData(1057, 1027, 70, 175, 115.1)]
    public void Create_OutOfRangeNumericValues_ThrowsArgumentOutOfRangeException(
        int patientId, int doctorId, decimal weightKg, decimal heightCm, decimal temperatureF)
    {
        var service = new MedicalRecordService();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.Create(MakeRequest(
                patientId: patientId,
                doctorId: doctorId,
                weightKg: weightKg,
                heightCm: heightCm,
                temperatureF: temperatureF)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("120")]
    [InlineData("120-80")]
    [InlineData("80/120")]
    [InlineData("120/120")]
    [InlineData("350/100")]
    [InlineData("120/10")]
    public void Create_InvalidBloodPressure_ThrowsArgumentException(string bloodPressure)
    {
        var service = new MedicalRecordService();

        Assert.Throws<ArgumentException>(() =>
            service.Create(MakeRequest(bloodPressure: bloodPressure)));
    }

    [Fact]
    public void Create_BlankOrOverlongTextOrInvalidNextVisit_ThrowsArgumentException()
    {
        var service = new MedicalRecordService();
        var visitDate = new DateTime(2026, 12, 10);

        Assert.Throws<ArgumentException>(() => service.Create(MakeRequest(diagnosis: "   ")));
        Assert.Throws<ArgumentException>(() => service.Create(MakeRequest(treatment: "")));
        Assert.Throws<ArgumentException>(() => service.Create(MakeRequest(diagnosis: new string('A', 101))));
        Assert.Throws<ArgumentException>(() => service.Create(MakeRequest(treatment: new string('B', 151))));
        Assert.Throws<ArgumentException>(() => service.Create(MakeRequest(
            visitDate: visitDate,
            nextVisit: visitDate.AddDays(-1))));
    }

    [Fact]
    public void GetAll_GetPatientHistory_AndGetDoctorRecords_FilterAndOrderCorrectly()
    {
        var service = new MedicalRecordService();
        service.Create(MakeRequest(
            patientId: 1001,
            doctorId: 2001,
            visitDate: new DateTime(2026, 12, 1),
            diagnosis: "Type 2 Diabetes",
            nextVisit: new DateTime(2026, 12, 15)));
        service.Create(MakeRequest(
            patientId: 1001,
            doctorId: 2002,
            visitDate: new DateTime(2026, 12, 5),
            diagnosis: "Migraine Headache",
            nextVisit: null));
        service.Create(MakeRequest(
            patientId: 1002,
            doctorId: 2001,
            visitDate: new DateTime(2026, 12, 3),
            diagnosis: "Essential Hypertension",
            nextVisit: new DateTime(2026, 12, 20)));

        var patientHistory = service.GetPatientHistory(1001);
        Assert.Equal(2, patientHistory.Count);
        Assert.Equal(new DateTime(2026, 12, 5), patientHistory[0].VisitDate);
        Assert.Equal(new DateTime(2026, 12, 1), patientHistory[1].VisitDate);

        var doctorRecords = service.GetDoctorRecords(
            2001,
            fromDate: new DateTime(2026, 12, 2),
            toDate: new DateTime(2026, 12, 10));
        Assert.Single(doctorRecords);
        Assert.Equal(1002, doctorRecords[0].PatientId);

        var diabetesFollowUps = service.GetAll(new MedicalRecordFilter(
            Diagnosis: "diabetes",
            FollowUpRequired: true));
        Assert.Single(diabetesFollowUps);
        Assert.Equal(1001, diabetesFollowUps[0].PatientId);
    }

    [Fact]
    public void GetUpcomingFollowUps_FiltersByAsOfDateAndOrdersAscending()
    {
        var service = new MedicalRecordService();
        service.Create(MakeRequest(
            patientId: 1,
            visitDate: new DateTime(2026, 11, 1),
            nextVisit: new DateTime(2026, 11, 20)));
        service.Create(MakeRequest(
            patientId: 2,
            visitDate: new DateTime(2026, 12, 1),
            nextVisit: new DateTime(2026, 12, 18)));
        service.Create(MakeRequest(
            patientId: 3,
            visitDate: new DateTime(2026, 12, 2),
            nextVisit: new DateTime(2026, 12, 10)));
        service.Create(MakeRequest(
            patientId: 4,
            visitDate: new DateTime(2026, 12, 2),
            nextVisit: null));

        var upcoming = service.GetUpcomingFollowUps(new DateTime(2026, 12, 10));

        Assert.Equal(2, upcoming.Count);
        Assert.Equal(3, upcoming[0].PatientId);
        Assert.Equal(2, upcoming[1].PatientId);
    }

    [Fact]
    public void Update_UpdateVitals_AndScheduleFollowUp_ModifyRecordAtomically()
    {
        var service = new MedicalRecordService();
        MedicalRecord record = service.Create(MakeRequest(
            visitDate: new DateTime(2026, 12, 1),
            weightKg: 70m,
            heightCm: 170m,
            bloodPressure: "120/80",
            temperatureF: 98.4m));

        MedicalRecord updatedVitals = service.UpdateVitals(record.Id, new UpdateVitalsRequest(
            WeightKg: 72m,
            HeightCm: 170m,
            BloodPressure: "130/85",
            TemperatureF: 100.8m));

        Assert.Equal(72m, updatedVitals.WeightKg);
        Assert.Equal("130/85", updatedVitals.BloodPressure);
        Assert.True(updatedVitals.HasFever);

        MedicalRecord scheduled = service.ScheduleFollowUp(record.Id, new DateTime(2026, 12, 14));
        Assert.Equal(new DateTime(2026, 12, 14), scheduled.NextVisit);

        MedicalRecord updated = service.Update(record.Id, new UpdateMedicalRecordRequest(
            DoctorId: 2050,
            VisitDate: new DateTime(2026, 12, 2),
            WeightKg: 71m,
            HeightCm: 170m,
            BloodPressure: "118/76",
            TemperatureF: 98.6m,
            Diagnosis: "Lumbar Strain",
            Treatment: "Physical Therapy, NSAIDs",
            NextVisit: null));

        Assert.Equal(2050, updated.DoctorId);
        Assert.Equal("Lumbar Strain", updated.Diagnosis);
        Assert.False(updated.IsFollowUpRequired);
        Assert.False(updated.HasFever);
    }

    [Fact]
    public void MissingIdOperations_ThrowKeyNotFoundException()
    {
        var service = new MedicalRecordService();

        Assert.Throws<KeyNotFoundException>(() =>
            service.Update(999, new UpdateMedicalRecordRequest(
                1001, DateTime.Today, 70m, 170m, "120/80", 98.6m, "Diagnosis", "Treatment")));
        Assert.Throws<KeyNotFoundException>(() =>
            service.UpdateVitals(999, new UpdateVitalsRequest(70m, 170m, "120/80", 98.6m)));
        Assert.Throws<KeyNotFoundException>(() =>
            service.ScheduleFollowUp(999, DateTime.Today));
        Assert.Throws<KeyNotFoundException>(() =>
            service.Delete(999));
    }

    [Fact]
    public void Delete_ExistingRecord_RemovesFromStore()
    {
        var service = new MedicalRecordService();
        MedicalRecord created = service.Create(MakeRequest());

        service.Delete(created.Id);

        Assert.Null(service.GetById(created.Id));
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void GetSummary_ComputesEmptyAndPopulatedMetricsAccurately()
    {
        var service = new MedicalRecordService();

        MedicalRecordSummary empty = service.GetSummary();
        Assert.Equal(0, empty.TotalRecords);
        Assert.Empty(empty.TopDiagnoses);

        service.Create(MakeRequest(
            patientId: 1,
            weightKg: 60m,
            temperatureF: 98.6m,
            diagnosis: "General Checkup",
            nextVisit: null));
        service.Create(MakeRequest(
            patientId: 1,
            weightKg: 62m,
            temperatureF: 101.4m,
            diagnosis: "Viral Fever",
            nextVisit: new DateTime(2026, 12, 12)));
        service.Create(MakeRequest(
            patientId: 2,
            weightKg: 80m,
            temperatureF: 100.4m,
            diagnosis: "Viral Fever",
            nextVisit: new DateTime(2026, 12, 15)));

        MedicalRecordSummary summary = service.GetSummary();

        Assert.Equal(3, summary.TotalRecords);
        Assert.Equal(2, summary.UniquePatients);
        Assert.Equal(2, summary.FollowUpsScheduled);
        Assert.Equal(2, summary.FeverCases);
        Assert.Equal(67.33m, summary.AverageWeightKg);
        Assert.Equal(100.13m, summary.AverageTemperatureF);
        Assert.Equal(2, summary.TopDiagnoses.Count);
        Assert.Equal(new DiagnosisCount("Viral Fever", 2), summary.TopDiagnoses[0]);
        Assert.Equal(new DiagnosisCount("General Checkup", 1), summary.TopDiagnoses[1]);
    }
}
