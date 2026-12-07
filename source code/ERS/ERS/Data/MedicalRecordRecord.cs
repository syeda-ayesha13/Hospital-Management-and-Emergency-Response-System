
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Data;

[Table("MedicalRecord")]
public class MedicalRecordRecord
{
    [Key]
    [Column("record_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int RecordId { get; set; }

    [Column("doct_Id")]
    public int DoctorId { get; set; }

    [Column("patient_Id")]
    public int PatientId { get; set; }

    [Column("visit_Date")]
    public DateOnly VisitDate { get; set; }

    [Column("curr_Weight", TypeName = "decimal(5,1)")]
    public decimal CurrentWeight { get; set; }

    [Column("curr_height", TypeName = "decimal(5,1)")]
    public decimal CurrentHeight { get; set; }

    [StringLength(10)]
    [Column("curr_Blood_Pressure")]
    public string CurrentBloodPressure { get; set; } = string.Empty;

    [Column("curr_Temp_F", TypeName = "decimal(4,1)")]
    public decimal CurrentTemperatureF { get; set; }

    [StringLength(100)]
    [Column("diagnosis")]
    public string Diagnosis { get; set; } = string.Empty;

    [StringLength(200)]
    [Column("treatment")]
    public string Treatment { get; set; } = string.Empty;

    [Column("next_Visit")]
    public DateOnly? NextVisit { get; set; }
}
