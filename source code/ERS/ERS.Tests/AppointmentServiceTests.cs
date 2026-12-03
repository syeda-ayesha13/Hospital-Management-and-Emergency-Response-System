using System;
using ERS.Core.Models;
using ERS.Core.Services;
using Xunit;

namespace ERS.Tests;

public class AppointmentServiceTests
{
    private static BookAppointmentRequest MakeRequest(
        int patientId = 1001,
        int doctorId = 2001,
        string reason = "General Checkup",
        DateTime? date = null,
        decimal amount = 1500m,
        PaymentMode paymentMode = PaymentMode.Card,
        AppointmentMode mode = AppointmentMode.Online)
        => new(
            patientId,
            doctorId,
            reason,
            date ?? new DateTime(2026, 12, 10, 10, 0, 0),
            amount,
            paymentMode,
            mode);

    [Fact]
    public void Book_ValidRequest_StoresAndReturnsScheduledAppointment()
    {
        var service = new AppointmentService(startingId: 5000);

        Appointment created = service.Book(MakeRequest());

        Assert.Equal(5000, created.Id);
        Assert.Equal(AppointmentStatus.Scheduled, created.Status);
        Assert.Equal("General Checkup", created.Reason);
        Assert.Same(created, service.GetById(5000));
    }

    [Theory]
    [InlineData(0, 2001, "Checkup", 100)]
    [InlineData(1001, 0, "Checkup", 100)]
    [InlineData(1001, 2001, "Checkup", -1)]
    public void Book_InvalidNumericArguments_ThrowsArgumentOutOfRangeException(
        int patientId, int doctorId, string reason, decimal amount)
    {
        var service = new AppointmentService();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.Book(MakeRequest(patientId: patientId, doctorId: doctorId, reason: reason, amount: amount)));
    }

    [Fact]
    public void Book_BlankReason_ThrowsArgumentException()
    {
        var service = new AppointmentService();

        Assert.Throws<ArgumentException>(() =>
            service.Book(MakeRequest(reason: "   ")));
    }

    [Fact]
    public void Book_DoctorAlreadyBookedAtSameTime_ThrowsInvalidOperationException()
    {
        var service = new AppointmentService();
        var slot = new DateTime(2026, 12, 10, 10, 0, 0);
        service.Book(MakeRequest(patientId: 1001, doctorId: 2001, date: slot));

        Assert.Throws<InvalidOperationException>(() =>
            service.Book(MakeRequest(patientId: 1002, doctorId: 2001, date: slot)));
    }

    [Fact]
    public void Book_PatientAlreadyBookedAtSameTime_ThrowsInvalidOperationException()
    {
        var service = new AppointmentService();
        var slot = new DateTime(2026, 12, 10, 10, 0, 0);
        service.Book(MakeRequest(patientId: 1001, doctorId: 2001, date: slot));

        Assert.Throws<InvalidOperationException>(() =>
            service.Book(MakeRequest(patientId: 1001, doctorId: 2002, date: slot)));
    }

    [Fact]
    public void Book_SameSlotAfterCancellation_Succeeds()
    {
        var service = new AppointmentService();
        var slot = new DateTime(2026, 12, 10, 10, 0, 0);
        Appointment first = service.Book(MakeRequest(patientId: 1001, doctorId: 2001, date: slot));
        service.UpdateStatus(first.Id, AppointmentStatus.Cancelled);

        Appointment replacement = service.Book(MakeRequest(patientId: 1002, doctorId: 2001, date: slot));

        Assert.Equal(AppointmentStatus.Scheduled, replacement.Status);
        Assert.Equal(2, replacement.Id);
    }

    [Fact]
    public void GetDoctorScheduleAndPatientHistory_FilterAndOrderCorrectly()
    {
        var service = new AppointmentService();
        var day1Morning = new DateTime(2026, 12, 10, 9, 0, 0);
        var day1Afternoon = new DateTime(2026, 12, 10, 14, 0, 0);
        var day2Morning = new DateTime(2026, 12, 11, 9, 0, 0);

        service.Book(MakeRequest(patientId: 1001, doctorId: 2001, date: day1Afternoon));
        service.Book(MakeRequest(patientId: 1002, doctorId: 2001, date: day1Morning));
        service.Book(MakeRequest(patientId: 1001, doctorId: 2002, date: day2Morning));

        var schedule = service.GetDoctorSchedule(2001, day1Morning);
        Assert.Equal(2, schedule.Count);
        Assert.Equal(1002, schedule[0].PatientId);
        Assert.Equal(1001, schedule[1].PatientId);

        var history = service.GetPatientHistory(1001);
        Assert.Equal(2, history.Count);
        Assert.Equal(day1Afternoon, history[0].AppointmentDate);
        Assert.Equal(day2Morning, history[1].AppointmentDate);
    }

    [Fact]
    public void Reschedule_ValidNewSlot_UpdatesDateAndDoctor()
    {
        var service = new AppointmentService();
        Appointment appt = service.Book(MakeRequest(
            patientId: 1001,
            doctorId: 2001,
            date: new DateTime(2026, 12, 10, 10, 0, 0)));

        var newDate = new DateTime(2026, 12, 12, 11, 30, 0);
        Appointment updated = service.Reschedule(appt.Id, newDate, newDoctorId: 2005);

        Assert.Equal(newDate, updated.AppointmentDate);
        Assert.Equal(2005, updated.DoctorId);
    }

    [Fact]
    public void Reschedule_CompletedAppointment_ThrowsInvalidOperationException()
    {
        var service = new AppointmentService();
        Appointment appt = service.Book(MakeRequest());
        service.UpdateStatus(appt.Id, AppointmentStatus.Completed);

        Assert.Throws<InvalidOperationException>(() =>
            service.Reschedule(appt.Id, new DateTime(2026, 12, 15, 9, 0, 0)));
    }

    [Fact]
    public void UpdateStatus_InvalidTransitionsAndMissingId_ThrowsExpectedExceptions()
    {
        var service = new AppointmentService();
        Appointment appt = service.Book(MakeRequest());
        service.UpdateStatus(appt.Id, AppointmentStatus.Completed);

        Assert.Throws<InvalidOperationException>(() =>
            service.UpdateStatus(appt.Id, AppointmentStatus.Cancelled));
        Assert.Throws<InvalidOperationException>(() =>
            service.UpdateStatus(appt.Id, AppointmentStatus.Scheduled));
        Assert.Throws<KeyNotFoundException>(() =>
            service.UpdateStatus(9999, AppointmentStatus.Cancelled));
    }

    [Fact]
    public void GetSummary_ComputesCountsRevenueAndNoShowRate()
    {
        var service = new AppointmentService();
        var a1 = service.Book(MakeRequest(patientId: 1, doctorId: 10, amount: 1000m, date: new DateTime(2026, 12, 1, 9, 0, 0)));
        var a2 = service.Book(MakeRequest(patientId: 2, doctorId: 10, amount: 2000m, date: new DateTime(2026, 12, 1, 10, 0, 0)));
        var a3 = service.Book(MakeRequest(patientId: 3, doctorId: 10, amount: 1500m, date: new DateTime(2026, 12, 1, 11, 0, 0)));
        service.Book(MakeRequest(patientId: 4, doctorId: 10, amount: 1200m, date: new DateTime(2026, 12, 1, 12, 0, 0)));

        service.UpdateStatus(a1.Id, AppointmentStatus.Completed);
        service.UpdateStatus(a2.Id, AppointmentStatus.NoShow);
        service.UpdateStatus(a3.Id, AppointmentStatus.Cancelled);

        AppointmentSummary summary = service.GetSummary();

        Assert.Equal(4, summary.TotalAppointments);
        Assert.Equal(1, summary.ScheduledCount);
        Assert.Equal(1, summary.CompletedCount);
        Assert.Equal(1, summary.CancelledCount);
        Assert.Equal(1, summary.NoShowCount);
        Assert.Equal(1000m, summary.TotalRevenue);
        Assert.Equal(25.0, summary.NoShowRatePercent);
    }
}
