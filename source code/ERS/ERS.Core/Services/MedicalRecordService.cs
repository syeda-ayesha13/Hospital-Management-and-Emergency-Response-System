using ERS.Core.Models;

namespace ERS.Core.Services
{
    /// <summary>
    /// Thread-safe in-memory implementation of <see cref="IMedicalRecordService"/>.
    /// </summary>
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly object _sync = new();
        private readonly Dictionary<int, MedicalRecord> _records = new();
        private int _nextId;

        public MedicalRecordService(int startingId = 1)
        {
            if (startingId <= 0)
                throw new ArgumentOutOfRangeException(nameof(startingId), "Starting ID must be positive.");

            _nextId = startingId;
        }

        public MedicalRecord Create(CreateMedicalRecordRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            lock (_sync)
            {
                int id = _nextId;
                var record = new MedicalRecord(
                    id,
                    request.PatientId,
                    request.DoctorId,
                    request.VisitDate,
                    request.WeightKg,
                    request.HeightCm,
                    request.BloodPressure,
                    request.TemperatureF,
                    request.Diagnosis,
                    request.Treatment,
                    request.NextVisit);

                // Advance ID only after constructor validation succeeds.
                _nextId++;
                _records[id] = record;
                return record;
            }
        }

        public MedicalRecord? GetById(int id)
        {
            lock (_sync)
            {
                return _records.GetValueOrDefault(id);
            }
        }

        public IReadOnlyList<MedicalRecord> GetAll(MedicalRecordFilter? filter = null)
        {
            lock (_sync)
            {
                IEnumerable<MedicalRecord> query = _records.Values;

                if (filter is not null)
                {
                    if (filter.PatientId.HasValue)
                        query = query.Where(r => r.PatientId == filter.PatientId.Value);
                    if (filter.DoctorId.HasValue)
                        query = query.Where(r => r.DoctorId == filter.DoctorId.Value);
                    if (!string.IsNullOrWhiteSpace(filter.Diagnosis))
                    {
                        string term = filter.Diagnosis.Trim();
                        query = query.Where(r => r.Diagnosis.Contains(term, StringComparison.OrdinalIgnoreCase));
                    }
                    if (filter.FromDate.HasValue)
                    {
                        DateTime from = filter.FromDate.Value.Date;
                        query = query.Where(r => r.VisitDate >= from);
                    }
                    if (filter.ToDate.HasValue)
                    {
                        DateTime to = filter.ToDate.Value.Date;
                        query = query.Where(r => r.VisitDate <= to);
                    }
                    if (filter.FollowUpRequired.HasValue)
                        query = query.Where(r => r.IsFollowUpRequired == filter.FollowUpRequired.Value);
                }

                return query
                    .OrderByDescending(r => r.VisitDate)
                    .ThenByDescending(r => r.Id)
                    .ToList();
            }
        }

        public IReadOnlyList<MedicalRecord> GetPatientHistory(int patientId)
        {
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId), "Patient ID must be positive.");

            return GetAll(new MedicalRecordFilter(PatientId: patientId));
        }

        public IReadOnlyList<MedicalRecord> GetDoctorRecords(int doctorId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            if (doctorId <= 0)
                throw new ArgumentOutOfRangeException(nameof(doctorId), "Doctor ID must be positive.");

            return GetAll(new MedicalRecordFilter(DoctorId: doctorId, FromDate: fromDate, ToDate: toDate));
        }

        public IReadOnlyList<MedicalRecord> GetUpcomingFollowUps(DateTime? asOfDate = null)
        {
            DateTime cutoff = (asOfDate ?? DateTime.Today).Date;

            lock (_sync)
            {
                return _records.Values
                    .Where(r => r.NextVisit.HasValue && r.NextVisit.Value >= cutoff)
                    .OrderBy(r => r.NextVisit!.Value)
                    .ThenBy(r => r.Id)
                    .ToList();
            }
        }

        public MedicalRecord Update(int id, UpdateMedicalRecordRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            lock (_sync)
            {
                MedicalRecord record = GetRequired(id);
                record.Update(
                    request.DoctorId,
                    request.VisitDate,
                    request.WeightKg,
                    request.HeightCm,
                    request.BloodPressure,
                    request.TemperatureF,
                    request.Diagnosis,
                    request.Treatment,
                    request.NextVisit);
                return record;
            }
        }

        public MedicalRecord UpdateVitals(int id, UpdateVitalsRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            lock (_sync)
            {
                MedicalRecord record = GetRequired(id);
                record.UpdateVitals(
                    request.WeightKg,
                    request.HeightCm,
                    request.BloodPressure,
                    request.TemperatureF);
                return record;
            }
        }

        public MedicalRecord ScheduleFollowUp(int id, DateTime? nextVisitDate)
        {
            lock (_sync)
            {
                MedicalRecord record = GetRequired(id);
                record.ScheduleFollowUp(nextVisitDate);
                return record;
            }
        }

        public void Delete(int id)
        {
            lock (_sync)
            {
                if (!_records.Remove(id))
                    throw new KeyNotFoundException($"Medical record {id} was not found.");
            }
        }

        public MedicalRecordSummary GetSummary()
        {
            lock (_sync)
            {
                int total = _records.Count;
                if (total == 0)
                {
                    return new MedicalRecordSummary(
                        TotalRecords: 0,
                        UniquePatients: 0,
                        FollowUpsScheduled: 0,
                        FeverCases: 0,
                        AverageWeightKg: 0m,
                        AverageTemperatureF: 0m,
                        TopDiagnoses: Array.Empty<DiagnosisCount>());
                }

                var patientIds = new HashSet<int>();
                var diagnosisCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                int followUps = 0;
                int feverCases = 0;
                decimal totalWeight = 0m;
                decimal totalTemp = 0m;

                foreach (MedicalRecord record in _records.Values)
                {
                    patientIds.Add(record.PatientId);
                    if (record.IsFollowUpRequired)
                        followUps++;
                    if (record.HasFever)
                        feverCases++;

                    totalWeight += record.WeightKg;
                    totalTemp += record.TemperatureF;

                    diagnosisCounts[record.Diagnosis] = diagnosisCounts.GetValueOrDefault(record.Diagnosis) + 1;
                }

                IReadOnlyList<DiagnosisCount> topDiagnoses = diagnosisCounts
                    .OrderByDescending(kv => kv.Value)
                    .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
                    .Take(5)
                    .Select(kv => new DiagnosisCount(kv.Key, kv.Value))
                    .ToList();

                return new MedicalRecordSummary(
                    TotalRecords: total,
                    UniquePatients: patientIds.Count,
                    FollowUpsScheduled: followUps,
                    FeverCases: feverCases,
                    AverageWeightKg: Math.Round(totalWeight / total, 2),
                    AverageTemperatureF: Math.Round(totalTemp / total, 2),
                    TopDiagnoses: topDiagnoses);
            }
        }

        private MedicalRecord GetRequired(int id)
        {
            if (!_records.TryGetValue(id, out MedicalRecord? record))
                throw new KeyNotFoundException($"Medical record {id} was not found.");

            return record;
        }
    }
}
