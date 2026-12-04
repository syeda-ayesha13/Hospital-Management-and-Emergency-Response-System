using ERS.Models.Operations;
using Microsoft.EntityFrameworkCore;

namespace ERS.Data
{
    public class HmersDbContext : DbContext
    {
        public HmersDbContext(DbContextOptions<HmersDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ward> Wards => Set<Ward>();
        public DbSet<Bed> Beds => Set<Bed>();
        public DbSet<BedRecord> BedRecords => Set<BedRecord>();
        public DbSet<Ambulance> Ambulances => Set<Ambulance>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Road> Roads => Set<Road>();
        public DbSet<IdsAlert> IdsAlerts => Set<IdsAlert>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<RoomRecord> RoomRecords => Set<RoomRecord>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ward>(entity =>
            {
                entity.ToTable("Ward", "dbo");
                entity.HasKey(w => w.Ward_No);
                entity.Property(w => w.Ward_No).HasColumnName("ward_No");
                entity.Property(w => w.Ward_Name).HasColumnName("ward_Name").HasMaxLength(50).IsRequired();
                entity.Property(w => w.Dept_Id).HasColumnName("dept_Id");
            });

            modelBuilder.Entity<Bed>(entity =>
            {
                entity.ToTable("Bed", "dbo");
                entity.HasKey(b => b.Bed_No);
                entity.Property(b => b.Bed_No).HasColumnName("bed_No");
                entity.Property(b => b.Ward_No).HasColumnName("ward_No");
            });

            modelBuilder.Entity<BedRecord>(entity =>
            {
                entity.ToTable("BedRecords", "dbo");
                entity.HasKey(r => r.Admission_Id);
                entity.Property(r => r.Admission_Id).HasColumnName("admission_Id");
                entity.Property(r => r.Bed_No).HasColumnName("bed_No");
                entity.Property(r => r.Patient_Id).HasColumnName("patient_Id");
                entity.Property(r => r.Nurse_Id).HasColumnName("nurse_Id");
                entity.Property(r => r.Helper_Id).HasColumnName("helper_Id");
                entity.Property(r => r.Admission_Date).HasColumnName("admission_Date");
                entity.Property(r => r.Discharge_Date).HasColumnName("discharge_Date");
                entity.Property(r => r.Amount).HasColumnName("amount");
                entity.Property(r => r.Mode_Of_Payment).HasColumnName("mode_of_payment").HasMaxLength(30);
            });

            modelBuilder.Entity<Ambulance>(entity =>
            {
                entity.ToTable("Ambulance", "dbo");
                entity.HasKey(a => a.Unit_Id);
                entity.Property(a => a.Unit_Id).HasColumnName("unit_Id");
                entity.Property(a => a.Unit_Code).HasColumnName("unit_Code").HasMaxLength(20).IsRequired();
                entity.Property(a => a.Unit_Type).HasColumnName("unit_Type").HasMaxLength(30).IsRequired();
                entity.Property(a => a.Dept_Id).HasColumnName("dept_Id");
                entity.Property(a => a.Base_Location_Id).HasColumnName("base_Location_Id");
                entity.Property(a => a.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            });

            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Location", "dbo");
                entity.HasKey(l => l.Location_Id);
                entity.Property(l => l.Location_Id).HasColumnName("location_Id");
                entity.Property(l => l.Location_Name).HasColumnName("location_Name").HasMaxLength(50).IsRequired();
                entity.Property(l => l.Location_Type).HasColumnName("location_Type").HasMaxLength(20).IsRequired();
                entity.Property(l => l.Latitude).HasColumnName("latitude").HasPrecision(9, 6);
                entity.Property(l => l.Longitude).HasColumnName("longitude").HasPrecision(9, 6);
            });

            modelBuilder.Entity<Road>(entity =>
            {
                entity.ToTable("Road", "dbo");
                entity.HasKey(r => r.Road_Id);
                entity.Property(r => r.Road_Id).HasColumnName("road_Id");
                entity.Property(r => r.From_Location_Id).HasColumnName("from_Location_Id");
                entity.Property(r => r.To_Location_Id).HasColumnName("to_Location_Id");
                entity.Property(r => r.Distance_Km).HasColumnName("distance_Km").HasPrecision(8, 2);
                entity.Property(r => r.Travel_Time_Min).HasColumnName("travel_Time_Min");
                entity.Property(r => r.Road_Type).HasColumnName("road_Type").HasMaxLength(20).IsRequired();
            });

            modelBuilder.Entity<IdsAlert>(entity =>
            {
                entity.ToTable("IdsAlert", "dbo");
                entity.HasKey(i => i.IdsAlert_Id);
                entity.Property(i => i.IdsAlert_Id).HasColumnName("idsAlert_Id");
                entity.Property(i => i.Source_Ip).HasColumnName("source_Ip").HasMaxLength(45).IsRequired();
                entity.Property(i => i.Event_Type).HasColumnName("event_Type").HasMaxLength(50).IsRequired();
                entity.Property(i => i.Severity).HasColumnName("severity").HasMaxLength(20).IsRequired();
                entity.Property(i => i.Description).HasColumnName("description").HasMaxLength(200).IsRequired();
                entity.Property(i => i.Detected_At).HasColumnName("detected_At");
                entity.Property(i => i.Resolved_At).HasColumnName("resolved_At");
            });
            modelBuilder.Entity<Room>(entity =>
            {
        entity.ToTable("Room", "dbo");
        entity.HasKey(r => r.Room_No);
        entity.Property(r => r.Room_No).HasColumnName("room_No");
        entity.Property(r => r.Dept_Id).HasColumnName("dept_Id");
        entity.Property(r => r.Room_Type).HasColumnName("room_Type").HasMaxLength(30).IsRequired();
            });

            modelBuilder.Entity<RoomRecord>(entity =>
            {
    entity.ToTable("RoomRecords", "dbo");
    entity.HasKey(r => r.Admission_Id);
    entity.Property(r => r.Admission_Id).HasColumnName("admission_Id");
    entity.Property(r => r.Room_No).HasColumnName("room_no");
    entity.Property(r => r.Patient_Id).HasColumnName("patient_Id");
    entity.Property(r => r.Nurse_Id).HasColumnName("nurse_Id");
    entity.Property(r => r.Helper_Id).HasColumnName("helper_Id");
    entity.Property(r => r.Admission_Date).HasColumnName("admission_Date");
    entity.Property(r => r.Discharge_Date).HasColumnName("discharge_Date");
    entity.Property(r => r.Amount).HasColumnName("amount");
    entity.Property(r => r.Mode_Of_Payment).HasColumnName("mode_of_payment").HasMaxLength(30);
});
        }
    }
}