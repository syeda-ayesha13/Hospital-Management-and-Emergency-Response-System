using ERS.Core.Models;
using ERS.Core.Services;
using Xunit;

namespace ERS.Tests;

public class SurgeryRecordServiceTests
{
    private static CreateSurgeryRecordRequest MakeRequest(
        int patientId = 1438,
        int surgeonId = 1164,
        string surgeryType = "Thoracic Surgery",
        DateTime? surgeryDate = null,
        TimeOnly? startTime = null,
        TimeOnly? endTime = null,
        int roomNo = 276,
        int nurseId = 3157,
        int helperId = 8333,
        string? notes = "Stable")
        => new(
            patientId,
            surgeonId,
            surgeryType,
            surgeryDate ?? new DateTime(2026, 12, 5, 11, 0, 0),
            startTime ?? new TimeOnly(14, 0, 0),
            endTime ?? new TimeOnly(15, 30, 0),
            roomNo,
            nurseId,
            helperId,
            notes);

    [Fact]
    public void Create_ValidRequest_StoresRecordNormalizesFieldsAndComputesWindow()
    {
        var service = new SurgeryRecordService(startingId: 10000);

        SurgeryRecord created = service.Create(MakeRequest(
            surgeryType: " Emergency Surgery ",
            notes: "   "));

        Assert.Equal(10000, created.Id);
        Assert.Equal("Emergency Surgery", created.SurgeryType);
        Assert.Null(created.Notes);
        Assert.Equal(new DateTime(2026, 12, 5), created.SurgeryDate);
        Assert.False(created.EndsNextDay);
        Assert.Equal(90.0, created.DurationMinutes);
        Assert.Same(created, service.GetById(10000));
    }

    [Fact]
    public void Create_OvernightSurgery_SetsEndsNextDayAndComputesPositiveDuration()
    {
        var service = new SurgeryRecordService();

        SurgeryRecord overnight = service.Create(MakeRequest(
            surgeryDate: new DateTime(2026, 12, 11),
            startTime: new TimeOnly(23, 35, 0),
            endTime: new TimeOnly(0, 5, 0)));

        Assert.True(overnight.EndsNextDay);
        Assert.Equal(new DateTime(2026, 12, 11, 23, 35, 0), overnight.StartsAt);
        Assert.Equal(new DateTime(2026, 12, 12, 0, 5, 0), overnight.EndsAt);
        Assert.Equal(30.0, overnight.DurationMinutes);
    }

    [Theory]
    [InlineData(0, 1164, 276, 3157, 8333)]
    [InlineData(1438, 0, 276, 3157, 8333)]
    [InlineData(1438, 1164, 0, 3157, 8333)]
    [InlineData(1438, 1164, 276, 0, 8333)]
    [InlineData(1438, 1164, 276, 3157, 0)]
    public void Create_NonPositiveIdentifiers_ThrowsArgumentOutOfRangeException(
        int patientId, int surgeonId, int roomNo, int nurseId, int helperId)
    {
        var service = new SurgeryRecordService();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.Create(MakeRequest(
                patientId: patientId,
                surgeonId: surgeonId,
                roomNo: roomNo,
                nurseId: nurseId,
                helperId: helperId)));
    }

    [Fact]
    public void Create_InvalidTextOrEqualStartAndEndTime_ThrowsArgumentException()
    {
        var service = new SurgeryRecordService();

        Assert.Throws<ArgumentException>(() =>
            service.Create(MakeRequest(surgeryType: "   ")));
        Assert.Throws<ArgumentException>(() =>
            service.Create(MakeRequest(surgeryType: new string('S', 101))));
        Assert.Throws<ArgumentException>(() =>
            service.Create(MakeRequest(notes: new string('N', 101))));
        Assert.Throws<ArgumentException>(() =>
            service.Create(MakeRequest(
                startTime: new TimeOnly(10, 0, 0),
                endTime: new TimeOnly(10, 0, 0))));
    }

    [Fact]
    public void Create_ConflictingRoomPatientOrStaff_ThrowsInvalidOperationException()
    {
        var service = new SurgeryRecordService();
        service.Create(MakeRequest(
            patientId: 100,
            surgeonId: 200,
            roomNo: 300,
            nurseId: 400,
            helperId: 500,
            startTime: new TimeOnly(10, 0, 0),
            endTime: new TimeOnly(11, 30, 0)));

        // Room conflict
        Assert.Throws<InvalidOperationException>(() =>
            service.Create(MakeRequest(
                patientId: 101,
                surgeonId: 201,
                roomNo: 300,
                nurseId: 401,
                helperId: 501,
                startTime: new TimeOnly(11, 0, 0),
                endTime: new TimeOnly(12, 0, 0))));

        // Patient conflict
        Assert.Throws<InvalidOperationException>(() =>
            service.Create(MakeRequest(
                patientId: 100,
                surgeonId: 201,
                roomNo: 301,
                nurseId: 401,
                helperId: 501,
                startTime: new TimeOnly(10, 30, 0),
                endTime: new TimeOnly(11, 0, 0))));

        // Surgeon conflict
        Assert.Throws<InvalidOperationException>(() =>
            service.Create(MakeRequest(
                patientId: 101,
                surgeonId: 200,
                roomNo: 301,
                nurseId: 401,
                helperId: 501,
                startTime: new TimeOnly(9, 30, 0),
                endTime: new TimeOnly(10, 30, 0))));

        // Nurse conflict
        Assert.Throws<InvalidOperationException>(() =>
            service.Create(MakeRequest(
                patientId: 101,
                surgeonId: 201,
                roomNo: 301,
                nurseId: 400,
                helperId: 501,
                startTime: new TimeOnly(10, 0, 0),
                endTime: new TimeOnly(10, 45, 0))));

        // Helper conflict
        Assert.Throws<InvalidOperationException>(() =>
            service.Create(MakeRequest(
                patientId: 101,
                surgeonId: 201,
                roomNo: 301,
                nurseId: 401,
                helperId: 500,
                startTime: new TimeOnly(11, 0, 0),
                endTime: new TimeOnly(12, 0, 0))));
    }

    [Fact]
    public void Create_OvernightOverlapAndBackToBackBoundary_EnforcedCorrectly()
    {
        var service = new SurgeryRecordService();

        // Day 1 overnight: 23:30 to Day 2 00:30 in Room 276
        service.Create(MakeRequest(
            patientId: 1,
            surgeonId: 10,
            roomNo: 276,
            nurseId: 20,
            helperId: 30,
            surgeryDate: new DateTime(2026, 12, 10),
            startTime: new TimeOnly(23, 30, 0),
            endTime: new TimeOnly(0, 30, 0)));

        // Overlaps on Day 2 at 00:15 - 01:00 in same room -> conflict
        Assert.Throws<InvalidOperationException>(() =>
            service.Create(MakeRequest(
                patientId: 2,
                surgeonId: 11,
                roomNo: 276,
                nurseId: 21,
                helperId: 31,
                surgeryDate: new DateTime(2026, 12, 11),
                startTime: new TimeOnly(0, 15, 0),
                endTime: new TimeOnly(1, 0, 0))));

        // Exact boundary 00:30 - 01:30 in same room -> allowed
        SurgeryRecord backToBack = service.Create(MakeRequest(
            patientId: 2,
            surgeonId: 11,
            roomNo: 276,
            nurseId: 21,
            helperId: 31,
            surgeryDate: new DateTime(2026, 12, 11),
            startTime: new TimeOnly(0, 30, 0),
            endTime: new TimeOnly(1, 30, 0)));

        Assert.Equal(2, backToBack.Id);
    }

    [Fact]
    public void Queries_FilterAndOrderSurgeonRoomAndPatientSchedules()
    {
        var service = new SurgeryRecordService();
        var day1 = new DateTime(2026, 12, 5);
        var day2 = new DateTime(2026, 12, 6);

        service.Create(MakeRequest(
            patientId: 101,
            surgeonId: 501,
            surgeryType: "Oncologic Surgery",
            surgeryDate: day1,
            startTime: new TimeOnly(14, 0),
            endTime: new TimeOnly(15, 0),
            roomNo: 271,
            nurseId: 1,
            helperId: 1));
        service.Create(MakeRequest(
            patientId: 102,
            surgeonId: 501,
            surgeryType: "Hand Surgery",
            surgeryDate: day1,
            startTime: new TimeOnly(9, 0),
            endTime: new TimeOnly(10, 0),
            roomNo: 271,
            nurseId: 2,
            helperId: 2));
        service.Create(MakeRequest(
            patientId: 101,
            surgeonId: 502,
            surgeryType: "Oncologic Follow-up Surgery",
            surgeryDate: day2,
            startTime: new TimeOnly(11, 0),
            endTime: new TimeOnly(12, 0),
            roomNo: 272,
            nurseId: 3,
            helperId: 3));

        var surgeonSchedule = service.GetSurgeonSchedule(501, day1);
        Assert.Equal(2, surgeonSchedule.Count);
        Assert.Equal(new TimeOnly(9, 0), surgeonSchedule[0].StartTime);
        Assert.Equal(new TimeOnly(14, 0), surgeonSchedule[1].StartTime);

        var roomSchedule = service.GetRoomSchedule(271, day1);
        Assert.Equal(2, roomSchedule.Count);
        Assert.Equal(102, roomSchedule[0].PatientId);

        var patientHistory = service.GetPatientHistory(101);
        Assert.Equal(2, patientHistory.Count);
        Assert.Equal(day2, patientHistory[0].SurgeryDate);
        Assert.Equal(day1, patientHistory[1].SurgeryDate);

        var oncologic = service.GetAll(new SurgeryRecordFilter(SurgeryType: "oncologic"));
        Assert.Equal(2, oncologic.Count);
    }

    [Fact]
    public void Update_Reschedule_UpdateNotes_AndDelete_WorkAsExpected()
    {
        var service = new SurgeryRecordService();
        SurgeryRecord record = service.Create(MakeRequest(
            patientId: 10,
            surgeonId: 20,
            roomNo: 280,
            nurseId: 30,
            helperId: 40,
            surgeryDate: new DateTime(2026, 12, 5),
            startTime: new TimeOnly(10, 0),
            endTime: new TimeOnly(11, 0),
            notes: "Initial"));

        // Rescheduling same surgery into overlapping portion of its own old slot succeeds.
        SurgeryRecord rescheduled = service.Reschedule(record.Id, new RescheduleSurgeryRequest(
            new DateTime(2026, 12, 5),
            new TimeOnly(10, 30),
            new TimeOnly(12, 0),
            RoomNo: 285));
        Assert.Equal(285, rescheduled.RoomNo);
        Assert.Equal(90.0, rescheduled.DurationMinutes);

        SurgeryRecord noted = service.UpdateNotes(record.Id, " Transfer to ICU ");
        Assert.Equal("Transfer to ICU", noted.Notes);

        SurgeryRecord updated = service.Update(record.Id, new UpdateSurgeryRecordRequest(
            SurgeonId: 25,
            SurgeryType: "Neonatal Surgery",
            SurgeryDate: new DateTime(2026, 12, 6),
            StartTime: new TimeOnly(8, 0),
            EndTime: new TimeOnly(9, 15),
            RoomNo: 290,
            NurseId: 35,
            HelperId: 45,
            Notes: "Recovered"));
        Assert.Equal(25, updated.SurgeonId);
        Assert.Equal("Neonatal Surgery", updated.SurgeryType);
        Assert.Equal(75.0, updated.DurationMinutes);

        service.Delete(record.Id);
        Assert.Null(service.GetById(record.Id));
    }

    [Fact]
    public void MissingIdOperations_ThrowKeyNotFoundException()
    {
        var service = new SurgeryRecordService();

        Assert.Throws<KeyNotFoundException>(() =>
            service.Update(999, new UpdateSurgeryRecordRequest(
                1, "Thoracic Surgery", DateTime.Today, new TimeOnly(10, 0), new TimeOnly(11, 0), 271, 1, 1)));
        Assert.Throws<KeyNotFoundException>(() =>
            service.Reschedule(999, new RescheduleSurgeryRequest(
                DateTime.Today, new TimeOnly(10, 0), new TimeOnly(11, 0))));
        Assert.Throws<KeyNotFoundException>(() =>
            service.UpdateNotes(999, "Note"));
        Assert.Throws<KeyNotFoundException>(() =>
            service.Delete(999));
    }

    [Fact]
    public void GetSummary_ComputesEmptyAndPopulatedMetrics()
    {
        var service = new SurgeryRecordService();

        SurgeryRecordSummary empty = service.GetSummary();
        Assert.Equal(0, empty.TotalSurgeries);
        Assert.Empty(empty.TopSurgeryTypes);

        service.Create(MakeRequest(
            patientId: 1,
            surgeonId: 10,
            roomNo: 271,
            nurseId: 1,
            helperId: 1,
            surgeryType: "Thoracic Surgery",
            startTime: new TimeOnly(10, 0),
            endTime: new TimeOnly(11, 0)));
        service.Create(MakeRequest(
            patientId: 1,
            surgeonId: 10,
            roomNo: 271,
            nurseId: 2,
            helperId: 2,
            surgeryType: "Thoracic Surgery",
            startTime: new TimeOnly(12, 0),
            endTime: new TimeOnly(13, 30)));
        service.Create(MakeRequest(
            patientId: 2,
            surgeonId: 11,
            roomNo: 272,
            nurseId: 3,
            helperId: 3,
            surgeryType: "Emergency Surgery",
            startTime: new TimeOnly(23, 30),
            endTime: new TimeOnly(0, 30)));

        SurgeryRecordSummary summary = service.GetSummary();

        Assert.Equal(3, summary.TotalSurgeries);
        Assert.Equal(2, summary.UniquePatients);
        Assert.Equal(2, summary.UniqueSurgeons);
        Assert.Equal(2, summary.RoomsUsed);
        Assert.Equal(1, summary.OvernightSurgeries);
        Assert.Equal(70.0, summary.AverageDurationMinutes);
        Assert.Equal(2, summary.TopSurgeryTypes.Count);
        Assert.Equal(new SurgeryTypeCount("Thoracic Surgery", 2), summary.TopSurgeryTypes[0]);
        Assert.Equal(new SurgeryTypeCount("Emergency Surgery", 1), summary.TopSurgeryTypes[1]);
    }
}
