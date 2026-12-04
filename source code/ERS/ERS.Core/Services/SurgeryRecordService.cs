using ERS.Core.Models;

namespace ERS.Core.Services
{
    /// <summary>
    /// Thread-safe in-memory implementation of <see cref="ISurgeryRecordService"/> with room and staff conflict detection.
    /// </summary>
    public class SurgeryRecordService : ISurgeryRecordService
    {
        private readonly object _sync = new();
        private readonly Dictionary<int, SurgeryRecord> _records = new();
        private int _nextId;

        public SurgeryRecordService(int startingId = 1)
        {
            if (startingId <= 0)
                throw new ArgumentOutOfRangeException(nameof(startingId), "Starting ID must be positive.");

            _nextId = startingId;
        }

        public SurgeryRecord Create(CreateSurgeryRecordRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            lock (_sync)
            {
                int id = _nextId;
                var record = new SurgeryRecord(
                    id,
                    request.PatientId,
                    request.SurgeonId,
                    request.SurgeryType,
                    request.SurgeryDate,
                    request.StartTime,
                    request.EndTime,
                    request.RoomNo,
                    request.NurseId,
                    request.HelperId,
                    request.Notes);

                EnsureNoScheduleConflict(
                    record.PatientId,
                    record.SurgeonId,
                    record.NurseId,
                    record.HelperId,
                    record.RoomNo,
                    record.StartsAt,
                    record.EndsAt,
                    excludeSurgeryId: null);

                _nextId++;
                _records[id] = record;
                return record;
            }
        }

        public SurgeryRecord? GetById(int id)
        {
            lock (_sync)
            {
                return _records.GetValueOrDefault(id);
            }
        }

        public IReadOnlyList<SurgeryRecord> GetAll(SurgeryRecordFilter? filter = null)
        {
            lock (_sync)
            {
                IEnumerable<SurgeryRecord> query = _records.Values;

                if (filter is not null)
                {
                    if (filter.PatientId.HasValue)
                        query = query.Where(r => r.PatientId == filter.PatientId.Value);
                    if (filter.SurgeonId.HasValue)
                        query = query.Where(r => r.SurgeonId == filter.SurgeonId.Value);
                    if (filter.NurseId.HasValue)
                        query = query.Where(r => r.NurseId == filter.NurseId.Value);
                    if (filter.HelperId.HasValue)
                        query = query.Where(r => r.HelperId == filter.HelperId.Value);
                    if (filter.RoomNo.HasValue)
                        query = query.Where(r => r.RoomNo == filter.RoomNo.Value);
                    if (!string.IsNullOrWhiteSpace(filter.SurgeryType))
                    {
                        string term = filter.SurgeryType.Trim();
                        query = query.Where(r => r.SurgeryType.Contains(term, StringComparison.OrdinalIgnoreCase));
                    }
                    if (filter.FromDate.HasValue)
                    {
                        DateTime from = filter.FromDate.Value.Date;
                        query = query.Where(r => r.SurgeryDate >= from);
                    }
                    if (filter.ToDate.HasValue)
                    {
                        DateTime to = filter.ToDate.Value.Date;
                        query = query.Where(r => r.SurgeryDate <= to);
                    }
                }

                return query
                    .OrderByDescending(r => r.StartsAt)
                    .ThenByDescending(r => r.Id)
                    .ToList();
            }
        }

        public IReadOnlyList<SurgeryRecord> GetPatientHistory(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId), "Patient ID must be positive.");

            return GetAll(new SurgeryRecordFilter(PatientId: patientId));
        }

        public IReadOnlyList<SurgeryRecord> GetSurgeonSchedule(int surgeonId, DateTime date)
        {
            if (surgeonId <= 0)
                throw new ArgumentOutOfRangeException(nameof(surgeonId), "Surgeon ID must be positive.");

            DateTime targetDate = date.Date;
            return GetAll(new SurgeryRecordFilter(SurgeonId: surgeonId, FromDate: targetDate, ToDate: targetDate))
                .OrderBy(r => r.StartsAt)
                .ThenBy(r => r.Id)
                .ToList();
        }

        public IReadOnlyList<SurgeryRecord> GetRoomSchedule(int roomNo, DateTime date)
        {
            if (roomNo <= 0)
                throw new ArgumentOutOfRangeException(nameof(roomNo), "Room number must be positive.");

            DateTime targetDate = date.Date;
            return GetAll(new SurgeryRecordFilter(RoomNo: roomNo, FromDate: targetDate, ToDate: targetDate))
                .OrderBy(r => r.StartsAt)
                .ThenBy(r => r.Id)
                .ToList();
        }

        public SurgeryRecord Update(int id, UpdateSurgeryRecordRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            lock (_sync)
            {
                SurgeryRecord record = GetRequired(id);
                (DateTime startsAt, DateTime endsAt) = SurgeryRecord.ComputeWindow(
                    request.SurgeryDate,
                    request.StartTime,
                    request.EndTime);

                // Validate candidate values via a temporary instance before checking conflicts or mutating.
                _ = new SurgeryRecord(
                    record.Id,
                    record.PatientId,
                    request.SurgeonId,
                    request.SurgeryType,
                    request.SurgeryDate,
                    request.StartTime,
                    request.EndTime,
                    request.RoomNo,
                    request.NurseId,
                    request.HelperId,
                    request.Notes);

                EnsureNoScheduleConflict(
                    record.PatientId,
                    request.SurgeonId,
                    request.NurseId,
                    request.HelperId,
                    request.RoomNo,
                    startsAt,
                    endsAt,
                    excludeSurgeryId: id);

                record.Update(
                    request.SurgeonId,
                    request.SurgeryType,
                    request.SurgeryDate,
                    request.StartTime,
                    request.EndTime,
                    request.RoomNo,
                    request.NurseId,
                    request.HelperId,
                    request.Notes);

                return record;
            }
        }

        public SurgeryRecord Reschedule(int id, RescheduleSurgeryRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            lock (_sync)
            {
                SurgeryRecord record = GetRequired(id);
                if (request.RoomNo.HasValue && request.RoomNo.Value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(request.RoomNo), "Room number must be positive.");

                int targetRoom = request.RoomNo ?? record.RoomNo;
                (DateTime startsAt, DateTime endsAt) = SurgeryRecord.ComputeWindow(
                    request.SurgeryDate,
                    request.StartTime,
                    request.EndTime);

                EnsureNoScheduleConflict(
                    record.PatientId,
                    record.SurgeonId,
                    record.NurseId,
                    record.HelperId,
                    targetRoom,
                    startsAt,
                    endsAt,
                    excludeSurgeryId: id);

                record.Reschedule(request.SurgeryDate, request.StartTime, request.EndTime, request.RoomNo);
                return record;
            }
        }

        public SurgeryRecord UpdateNotes(int id, string? notes)
        {
            lock (_sync)
            {
                SurgeryRecord record = GetRequired(id);
                record.UpdateNotes(notes);
                return record;
            }
        }

        public void Delete(int id)
        {
            lock (_sync)
            {
                if (!_records.Remove(id))
                    throw new KeyNotFoundException($"Surgery record {id} was not found.");
            }
        }

        public SurgeryRecordSummary GetSummary()
        {
            lock (_sync)
            {
                int total = _records.Count;
                if (total == 0)
                {
                    return new SurgeryRecordSummary(
                        TotalSurgeries: 0,
                        UniquePatients: 0,
                        UniqueSurgeons: 0,
                        RoomsUsed: 0,
                        OvernightSurgeries: 0,
                        AverageDurationMinutes: 0.0,
                        TopSurgeryTypes: Array.Empty<SurgeryTypeCount>());
                }

                var patients = new HashSet<int>();
                var surgeons = new HashSet<int>();
                var rooms = new HashSet<int>();
                var typeCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                int overnightCount = 0;
                double totalDurationMinutes = 0.0;

                foreach (SurgeryRecord record in _records.Values)
                {
                    patients.Add(record.PatientId);
                    surgeons.Add(record.SurgeonId);
                    rooms.Add(record.RoomNo);
                    if (record.EndsNextDay)
                        overnightCount++;

                    totalDurationMinutes += record.DurationMinutes;
                    typeCounts[record.SurgeryType] = typeCounts.GetValueOrDefault(record.SurgeryType) + 1;
                }

                IReadOnlyList<SurgeryTypeCount> topTypes = typeCounts
                    .OrderByDescending(kv => kv.Value)
                    .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
                    .Take(5)
                    .Select(kv => new SurgeryTypeCount(kv.Key, kv.Value))
                    .ToList();

                return new SurgeryRecordSummary(
                    TotalSurgeries: total,
                    UniquePatients: patients.Count,
                    UniqueSurgeons: surgeons.Count,
                    RoomsUsed: rooms.Count,
                    OvernightSurgeries: overnightCount,
                    AverageDurationMinutes: Math.Round(totalDurationMinutes / total, 2),
                    TopSurgeryTypes: topTypes);
            }
        }

        private SurgeryRecord GetRequired(int id)
        {
            if (!_records.TryGetValue(id, out SurgeryRecord? record))
                throw new KeyNotFoundException($"Surgery record {id} was not found.");

            return record;
        }

        private void EnsureNoScheduleConflict(
            int patientId,
            int surgeonId,
            int nurseId,
            int helperId,
            int roomNo,
            DateTime startsAt,
            DateTime endsAt,
            int? excludeSurgeryId)
        {
            foreach (SurgeryRecord existing in _records.Values)
            {
                if (excludeSurgeryId.HasValue && existing.Id == excludeSurgeryId.Value)
                    continue;
                if (!existing.OverlapsWith(startsAt, endsAt))
                    continue;

                if (existing.RoomNo == roomNo)
                    throw new InvalidOperationException(
                        $"Operating room {roomNo} is already booked between {existing.StartsAt:yyyy-MM-dd HH:mm} and {existing.EndsAt:yyyy-MM-dd HH:mm}.");
                if (existing.PatientId == patientId)
                    throw new InvalidOperationException(
                        $"Patient {patientId} already has a surgery scheduled between {existing.StartsAt:yyyy-MM-dd HH:mm} and {existing.EndsAt:yyyy-MM-dd HH:mm}.");
                if (existing.SurgeonId == surgeonId)
                    throw new InvalidOperationException(
                        $"Surgeon {surgeonId} already has a surgery scheduled between {existing.StartsAt:yyyy-MM-dd HH:mm} and {existing.EndsAt:yyyy-MM-dd HH:mm}.");
                if (existing.NurseId == nurseId)
                    throw new InvalidOperationException(
                        $"Nurse {nurseId} is already assigned to a surgery between {existing.StartsAt:yyyy-MM-dd HH:mm} and {existing.EndsAt:yyyy-MM-dd HH:mm}.");
                if (existing.HelperId == helperId)
                    throw new InvalidOperationException(
                        $"Helper {helperId} is already assigned to a surgery between {existing.StartsAt:yyyy-MM-dd HH:mm} and {existing.EndsAt:yyyy-MM-dd HH:mm}.");
            }
        }
    }
}
