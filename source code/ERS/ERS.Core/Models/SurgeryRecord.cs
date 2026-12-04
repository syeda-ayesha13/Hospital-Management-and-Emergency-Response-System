namespace ERS.Core.Models
{
    /// <summary>
    /// Represents a scheduled or completed surgical procedure, its operating room, clinical team, and post-op notes.
    /// </summary>
    public class SurgeryRecord
    {
        public const int MaxSurgeryTypeLength = 100;
        public const int MaxNotesLength = 100;

        public int Id { get; }
        public int PatientId { get; }
        public int SurgeonId { get; private set; }
        public string SurgeryType { get; private set; }
        public DateTime SurgeryDate { get; private set; }
        public TimeOnly StartTime { get; private set; }
        public TimeOnly EndTime { get; private set; }
        public int RoomNo { get; private set; }
        public string? Notes { get; private set; }
        public int NurseId { get; private set; }
        public int HelperId { get; private set; }

        public bool EndsNextDay => EndTime < StartTime;

        public DateTime StartsAt => SurgeryDate.Add(StartTime.ToTimeSpan());

        public DateTime EndsAt => (EndsNextDay ? SurgeryDate.AddDays(1) : SurgeryDate).Add(EndTime.ToTimeSpan());

        public double DurationMinutes => Math.Round((EndsAt - StartsAt).TotalMinutes, 2);

        public SurgeryRecord(
            int id,
            int patientId,
            int surgeonId,
            string surgeryType,
            DateTime surgeryDate,
            TimeOnly startTime,
            TimeOnly endTime,
            int roomNo,
            int nurseId,
            int helperId,
            string? notes = null)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Surgery ID must be positive.");
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId), "Patient ID must be positive.");

            ValidateTeamAndRoom(surgeonId, roomNo, nurseId, helperId);
            ValidateSchedule(startTime, endTime);
            string normalizedType = ValidateSurgeryType(surgeryType);
            string? normalizedNotes = NormalizeNotes(notes);

            Id = id;
            PatientId = patientId;
            SurgeonId = surgeonId;
            SurgeryType = normalizedType;
            SurgeryDate = surgeryDate.Date;
            StartTime = startTime;
            EndTime = endTime;
            RoomNo = roomNo;
            NurseId = nurseId;
            HelperId = helperId;
            Notes = normalizedNotes;
        }

        /// <summary>
        /// Replaces all mutable fields of the surgery record after full validation.
        /// </summary>
        public void Update(
            int surgeonId,
            string surgeryType,
            DateTime surgeryDate,
            TimeOnly startTime,
            TimeOnly endTime,
            int roomNo,
            int nurseId,
            int helperId,
            string? notes = null)
        {
            ValidateTeamAndRoom(surgeonId, roomNo, nurseId, helperId);
            ValidateSchedule(startTime, endTime);
            string normalizedType = ValidateSurgeryType(surgeryType);
            string? normalizedNotes = NormalizeNotes(notes);

            SurgeonId = surgeonId;
            SurgeryType = normalizedType;
            SurgeryDate = surgeryDate.Date;
            StartTime = startTime;
            EndTime = endTime;
            RoomNo = roomNo;
            NurseId = nurseId;
            HelperId = helperId;
            Notes = normalizedNotes;
        }

        /// <summary>
        /// Reschedules the surgery date, time window, and optionally the operating room.
        /// </summary>
        public void Reschedule(DateTime surgeryDate, TimeOnly startTime, TimeOnly endTime, int? roomNo = null)
        {
            ValidateSchedule(startTime, endTime);

            if (roomNo.HasValue && roomNo.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(roomNo), "Room number must be positive.");

            SurgeryDate = surgeryDate.Date;
            StartTime = startTime;
            EndTime = endTime;
            if (roomNo.HasValue)
                RoomNo = roomNo.Value;
        }

        /// <summary>
        /// Updates post-operative or clinical notes on the surgery record.
        /// </summary>
        public void UpdateNotes(string? notes)
        {
            Notes = NormalizeNotes(notes);
        }

        /// <summary>
        /// Checks whether this surgery's time interval overlaps the specified [startsAt, endsAt) window.
        /// </summary>
        public bool OverlapsWith(DateTime startsAt, DateTime endsAt) =>
            StartsAt < endsAt && startsAt < EndsAt;

        /// <summary>
        /// Computes the full start and end timestamps for a surgery date and start/end times.
        /// </summary>
        public static (DateTime StartsAt, DateTime EndsAt) ComputeWindow(DateTime surgeryDate, TimeOnly startTime, TimeOnly endTime)
        {
            ValidateSchedule(startTime, endTime);
            DateTime date = surgeryDate.Date;
            DateTime startsAt = date.Add(startTime.ToTimeSpan());
            DateTime endsAt = (endTime < startTime ? date.AddDays(1) : date).Add(endTime.ToTimeSpan());
            return (startsAt, endsAt);
        }

        private static void ValidateTeamAndRoom(int surgeonId, int roomNo, int nurseId, int helperId)
        {
            if (surgeonId <= 0)
                throw new ArgumentOutOfRangeException(nameof(surgeonId), "Surgeon ID must be positive.");
            if (roomNo <= 0)
                throw new ArgumentOutOfRangeException(nameof(roomNo), "Room number must be positive.");
            if (nurseId <= 0)
                throw new ArgumentOutOfRangeException(nameof(nurseId), "Nurse ID must be positive.");
            if (helperId <= 0)
                throw new ArgumentOutOfRangeException(nameof(helperId), "Helper ID must be positive.");
        }

        private static void ValidateSchedule(TimeOnly startTime, TimeOnly endTime)
        {
            if (endTime == startTime)
                throw new ArgumentException("End time cannot be the same as start time.", nameof(endTime));
        }

        private static string ValidateSurgeryType(string surgeryType)
        {
            if (string.IsNullOrWhiteSpace(surgeryType))
                throw new ArgumentException("Surgery type is required.", nameof(surgeryType));

            string trimmed = surgeryType.Trim();
            if (trimmed.Length > MaxSurgeryTypeLength)
                throw new ArgumentException($"Surgery type must be at most {MaxSurgeryTypeLength} characters.", nameof(surgeryType));

            return trimmed;
        }

        private static string? NormalizeNotes(string? notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                return null;

            string trimmed = notes.Trim();
            if (trimmed.Length > MaxNotesLength)
                throw new ArgumentException($"Notes must be at most {MaxNotesLength} characters.", nameof(notes));

            return trimmed;
        }
    }
}
