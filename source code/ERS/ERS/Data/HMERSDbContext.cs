
using Microsoft.EntityFrameworkCore;

namespace ERS.Data
{
    public class HMERSDbContext : DbContext
    {
        public HMERSDbContext(
            DbContextOptions<HMERSDbContext> options)
            : base(options)
        {
        }

        public DbSet<EmergencyRecord> Emergencies { get; set; }
        public DbSet<DispatchRecord> Dispatches { get; set; }
        public DbSet<EmergencyRequest> EmergencyRequests { get; set; }
        public DbSet<EmergencyStatusHistory> EmergencyStatusHistories
        { get; set; }

        public DbSet<AppointmentRecord> Appointments { get; set; }
        public DbSet<MedicalRecordRecord> MedicalRecords { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EmergencyRecord>(entity =>
            {
                entity.ToTable("Emergency");

                entity.HasKey(e => e.EmergencyId);

                entity.Property(e => e.EmergencyId)
                    .HasColumnName("emergency_Id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.PatientId).HasColumnName("patient_Id");
                entity.Property(e => e.LocationId).HasColumnName("location_Id");
                entity.Property(e => e.DoctorId).HasColumnName("doct_Id");

                entity.Property(e => e.EmergencyType)
                    .HasColumnName("emergency_Type")
                    .HasMaxLength(40)
                    .IsRequired();

                entity.Property(e => e.SeverityLevel).HasColumnName("severity_Level");
                entity.Property(e => e.PriorityScore).HasColumnName("priority_Score");

                entity.Property(e => e.RequiredUnitType)
                    .HasColumnName("required_Unit_Type")
                    .HasMaxLength(30);

                entity.Property(e => e.ArrivalMode)
                    .HasColumnName("arrival_Mode")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(e => e.ReportedAt)
                    .HasColumnName("reported_At")
                    .HasColumnType("datetime2");

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.Disposition)
                    .HasColumnName("disposition")
                    .HasMaxLength(50);

                entity.Property(e => e.ClosedAt)
                    .HasColumnName("closed_At")
                    .HasColumnType("datetime2");

                entity.Property(e => e.AdmissionId)
                    .HasColumnName("admission_Id");

            });

            modelBuilder.Entity<EmergencyRequest>(entity =>
            {
                entity.ToTable("EmergencyRequest");

                entity.HasKey(e => e.RequestId);

                entity.Property(e => e.RequestId)
                    .HasColumnName("request_Id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.PatientId)
                    .HasColumnName("patient_Id");

                entity.Property(e => e.ReporterName)
                    .HasColumnName("reporter_Name")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.ContactNo)
                    .HasColumnName("contact_No");

                entity.Property(e => e.LocationId)
                    .HasColumnName("location_Id");

                entity.Property(e => e.Latitude)
                    .HasColumnName("latitude")
                    .HasPrecision(9, 6);

                entity.Property(e => e.Longitude)
                    .HasColumnName("longitude")
                    .HasPrecision(9, 6);

                entity.Property(e => e.ReportedAt)
                    .HasColumnName("reported_At")
                    .HasColumnType("datetime2");
            });

            modelBuilder.Entity<DispatchRecord>(entity =>
                {
                    entity.ToTable("Dispatch");

                    entity.HasKey(d => d.DispatchId);

                    entity.Property(d => d.DispatchId)
                        .HasColumnName("dispatch_Id")
                        .ValueGeneratedOnAdd();

                    entity.Property(d => d.EmergencyId).HasColumnName("emergency_Id");
                    entity.Property(d => d.UnitId).HasColumnName("unit_Id");
                    entity.Property(d => d.NurseId).HasColumnName("nurse_Id");
                    entity.Property(d => d.HelperId).HasColumnName("helper_Id");
                    entity.Property(d => d.OriginLocationId).HasColumnName("origin_Location_Id");

                    entity.Property(d => d.RouteToScene)
                        .HasColumnName("route_To_Scene")
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(d => d.DistanceToSceneKm)
                        .HasColumnName("distance_To_Scene_Km")
                        .HasPrecision(8, 2);

                    entity.Property(d => d.RouteToHospital)
                        .HasColumnName("route_To_Hospital")
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(d => d.DistanceToHospitalKm)
                        .HasColumnName("distance_To_Hospital_Km")
                        .HasPrecision(8, 2);

                    entity.Property(d => d.AssignedAt)
                        .HasColumnName("assigned_At")
                        .HasColumnType("datetime2");

                    entity.Property(d => d.DepartedAt)
                        .HasColumnName("departed_At")
                        .HasColumnType("datetime2");

                    entity.Property(d => d.ArrivedSceneAt)
                        .HasColumnName("arrived_Scene_At")
                        .HasColumnType("datetime2");

                    entity.Property(d => d.LeftSceneAt)
                        .HasColumnName("left_Scene_At")
                        .HasColumnType("datetime2");

                    entity.Property(d => d.ArrivedHospitalAt)
                        .HasColumnName("arrived_Hospital_At")
                        .HasColumnType("datetime2");

                    entity.Property(d => d.LeftHospitalAt)
                        .HasColumnName("left_Hospital_At")
                        .HasColumnType("datetime2");

                    entity.Property(d => d.CompletedAt)
                        .HasColumnName("completed_At")
                        .HasColumnType("datetime2");
                });
            modelBuilder.Entity<EmergencyRequest>()
                .Property(e => e.RequestStatus)
                .HasColumnName("request_Status");
            modelBuilder.Entity<EmergencyRequest>()
            .Property(e => e.EmergencyId)
            .HasColumnName("emergency_Id");
            modelBuilder.Entity<EmergencyStatusHistory>(entity =>
            {
                entity.ToTable("EmergencyStatusHistory");

                entity.HasKey(e => e.HistoryId);

                entity.Property(e => e.HistoryId)
                    .HasColumnName("HistoryId");

                entity.Property(e => e.EmergencyId)
                    .HasColumnName("EmergencyId");

                entity.Property(e => e.Status)
                    .HasColumnName("Status")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.RecordedAt)
                    .HasColumnName("RecordedAt");

                entity.HasOne<EmergencyRecord>()
                    .WithMany()
                    .HasForeignKey(e => e.EmergencyId);
            });

            modelBuilder.Entity<AppointmentRecord>(entity =>
            {
                entity.ToTable("Appointment");

                entity.HasKey(a => a.AppointmentId);

                entity.Property(a => a.AppointmentId)
                    .HasColumnName("appointment_Id")
                    .ValueGeneratedOnAdd();

                entity.Property(a => a.PatientId)
                    .HasColumnName("patient_Id");

                entity.Property(a => a.DoctorId)
                    .HasColumnName("doct_Id");

                entity.Property(a => a.Reason)
                    .HasColumnName("reason")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(a => a.AppointmentDate)
                    .HasColumnName("appointment_Date")
                    .HasColumnType("date");

                entity.Property(a => a.PaymentAmount)
                    .HasColumnName("payment_amount");

                entity.Property(a => a.ModeOfPayment)
                    .HasColumnName("mode_of_payment")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(a => a.ModeOfAppointment)
                    .HasColumnName("mode_of_appointment")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(a => a.AppointmentStatus)
                    .HasColumnName("appointment_status")
                    .HasMaxLength(20)
                    .IsRequired();
            });


        }
    }
}
