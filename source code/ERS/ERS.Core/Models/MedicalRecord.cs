using System.Globalization;
using System.Text.RegularExpressions;

namespace ERS.Core.Models
{
    /// <summary>
    /// Represents a patient's clinical visit record, vitals, diagnosis, treatment, and optional follow-up date.
    /// </summary>
    public partial class MedicalRecord
    {
        public const int MaxBloodPressureLength = 10;
        public const int MaxDiagnosisLength = 100;
        public const int MaxTreatmentLength = 150;
        public const decimal FeverThresholdF = 100.4m;

        [GeneratedRegex(@"^(\d{2,3})/(\d{2,3})$")]
        private static partial Regex BloodPressurePattern();

        public int Id { get; }
        public int PatientId { get; }
        public int DoctorId { get; private set; }
        public DateTime VisitDate { get; private set; }
        public decimal WeightKg { get; private set; }
        public decimal HeightCm { get; private set; }
        public string BloodPressure { get; private set; }
        public decimal TemperatureF { get; private set; }
        public string Diagnosis { get; private set; }
        public string Treatment { get; private set; }
        public DateTime? NextVisit { get; private set; }

        public decimal Bmi
        {
            get
            {
                decimal heightMeters = HeightCm / 100m;
                return Math.Round(WeightKg / (heightMeters * heightMeters), 2);
            }
        }

        public bool HasFever => TemperatureF >= FeverThresholdF;

        public bool IsFollowUpRequired => NextVisit.HasValue;

        public MedicalRecord(
            int id,
            int patientId,
            int doctorId,
            DateTime visitDate,
            decimal weightKg,
            decimal heightCm,
            string bloodPressure,
            decimal temperatureF,
            string diagnosis,
            string treatment,
            DateTime? nextVisit = null)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Record ID must be positive.");
            if (patientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(patientId), "Patient ID must be positive.");

            ValidateDoctorId(doctorId);
            ValidateVitals(weightKg, heightCm, bloodPressure, temperatureF, out string normalizedBp);
            ValidateClinicalDetails(visitDate.Date, diagnosis, treatment, nextVisit?.Date,
                out string normalizedDiagnosis, out string normalizedTreatment);

            Id = id;
            PatientId = patientId;
            DoctorId = doctorId;
            VisitDate = visitDate.Date;
            WeightKg = weightKg;
            HeightCm = heightCm;
            BloodPressure = normalizedBp;
            TemperatureF = temperatureF;
            Diagnosis = normalizedDiagnosis;
            Treatment = normalizedTreatment;
            NextVisit = nextVisit?.Date;
        }

        /// <summary>
        /// Replaces all mutable fields of the medical record after full validation.
        /// </summary>
        public void Update(
            int doctorId,
            DateTime visitDate,
            decimal weightKg,
            decimal heightCm,
            string bloodPressure,
            decimal temperatureF,
            string diagnosis,
            string treatment,
            DateTime? nextVisit = null)
        {
            DateTime normalizedVisitDate = visitDate.Date;
            DateTime? normalizedNextVisit = nextVisit?.Date;

            ValidateDoctorId(doctorId);
            ValidateVitals(weightKg, heightCm, bloodPressure, temperatureF, out string normalizedBp);
            ValidateClinicalDetails(normalizedVisitDate, diagnosis, treatment, normalizedNextVisit,
                out string normalizedDiagnosis, out string normalizedTreatment);

            DoctorId = doctorId;
            VisitDate = normalizedVisitDate;
            WeightKg = weightKg;
            HeightCm = heightCm;
            BloodPressure = normalizedBp;
            TemperatureF = temperatureF;
            Diagnosis = normalizedDiagnosis;
            Treatment = normalizedTreatment;
            NextVisit = normalizedNextVisit;
        }

        /// <summary>
        /// Updates only the patient's recorded vital signs.
        /// </summary>
        public void UpdateVitals(decimal weightKg, decimal heightCm, string bloodPressure, decimal temperatureF)
        {
            ValidateVitals(weightKg, heightCm, bloodPressure, temperatureF, out string normalizedBp);

            WeightKg = weightKg;
            HeightCm = heightCm;
            BloodPressure = normalizedBp;
            TemperatureF = temperatureF;
        }

        /// <summary>
        /// Sets or updates the follow-up visit date (must not precede the visit date).
        /// </summary>
        public void ScheduleFollowUp(DateTime? nextVisitDate)
        {
            DateTime? normalizedNextVisit = nextVisitDate?.Date;
            ValidateNextVisit(VisitDate, normalizedNextVisit);
            NextVisit = normalizedNextVisit;
        }

        private static void ValidateDoctorId(int doctorId)
        {
            if (doctorId <= 0)
                throw new ArgumentOutOfRangeException(nameof(doctorId), "Doctor ID must be positive.");
        }

        private static void ValidateVitals(
            decimal weightKg,
            decimal heightCm,
            string bloodPressure,
            decimal temperatureF,
            out string normalizedBp)
        {
            if (weightKg <= 0 || weightKg > 500m)
                throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight (kg) must be greater than 0 and at most 500.");
            if (heightCm <= 0 || heightCm > 300m)
                throw new ArgumentOutOfRangeException(nameof(heightCm), "Height (cm) must be greater than 0 and at most 300.");
            if (temperatureF < 85m || temperatureF > 115m)
                throw new ArgumentOutOfRangeException(nameof(temperatureF), "Temperature (°F) must be between 85 and 115.");

            if (string.IsNullOrWhiteSpace(bloodPressure))
                throw new ArgumentException("Blood pressure is required.", nameof(bloodPressure));

            string trimmedBp = bloodPressure.Trim();
            if (trimmedBp.Length > MaxBloodPressureLength)
                throw new ArgumentException($"Blood pressure must be at most {MaxBloodPressureLength} characters.", nameof(bloodPressure));

            Match match = BloodPressurePattern().Match(trimmedBp);
            if (!match.Success)
                throw new ArgumentException("Blood pressure must be formatted as systolic/diastolic (e.g., 120/80).", nameof(bloodPressure));

            int systolic = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            int diastolic = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);

            if (systolic is < 40 or > 300 || diastolic is < 20 or > 200 || systolic <= diastolic)
                throw new ArgumentException("Blood pressure values are outside valid clinical bounds (systolic must exceed diastolic).", nameof(bloodPressure));

            normalizedBp = $"{systolic}/{diastolic}";
        }

        private static void ValidateClinicalDetails(
            DateTime normalizedVisitDate,
            string diagnosis,
            string treatment,
            DateTime? normalizedNextVisit,
            out string normalizedDiagnosis,
            out string normalizedTreatment)
        {
            normalizedDiagnosis = ValidateRequiredText(diagnosis, MaxDiagnosisLength, nameof(diagnosis), "Diagnosis");
            normalizedTreatment = ValidateRequiredText(treatment, MaxTreatmentLength, nameof(treatment), "Treatment");
            ValidateNextVisit(normalizedVisitDate, normalizedNextVisit);
        }

        private static string ValidateRequiredText(string value, int maxLength, string paramName, string label)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{label} is required.", paramName);

            string trimmed = value.Trim();
            if (trimmed.Length > maxLength)
                throw new ArgumentException($"{label} must be at most {maxLength} characters.", paramName);

            return trimmed;
        }

        private static void ValidateNextVisit(DateTime normalizedVisitDate, DateTime? normalizedNextVisit)
        {
            if (normalizedNextVisit.HasValue && normalizedNextVisit.Value < normalizedVisitDate)
                throw new ArgumentException("Next visit date cannot be earlier than the visit date.", nameof(normalizedNextVisit));
        }
    }
}
