# import pandas as pd

# # Load preprocessed Excel file
# file_path = "dataset/HMERS_Preprocessed.xlsx"

# df = pd.read_excel(file_path, sheet_name="BedRecords")

# # Basic information
# print("\n===== BED RECORDS SUMMARY =====")
# print("Total admissions:", len(df))

# # Check discharge dates
# print("\n===== DISCHARGE DATE ANALYSIS =====")
# print("Blank discharge dates:", df["discharge_Date"].isna().sum())
# print("Non-blank discharge dates:", df["discharge_Date"].notna().sum())

# # Check admission dates
# print("\n===== ADMISSION DATE ANALYSIS =====")
# print("Blank admission dates:", df["admission_Date"].isna().sum())

# # Display date ranges
# print("Earliest admission:", df["admission_Date"].min())
# print("Latest admission:", df["admission_Date"].max())

# # Show records with blank discharge dates
# active = df[df["discharge_Date"].isna()]

# print("\n===== POTENTIAL ACTIVE ADMISSIONS =====")
# print(active[[
#     "admission_Id",
#     "bed_No",
#     "patient_Id",
#     "admission_Date",
#     "discharge_Date"
# ]].to_string(index=False))

# # Check duplicate active beds
# print("\nDuplicate active bed assignments:",
#       active["bed_No"].duplicated().sum())

# # Check duplicate active patients
# print("Duplicate active patient assignments:",
#       active["patient_Id"].duplicated().sum())
#====================================================================================================================

# import pandas as pd

# file_path = "dataset/HMERS_Preprocessed.xlsx"

# beds = pd.read_excel(file_path, sheet_name="Bed")
# patients = pd.read_excel(file_path, sheet_name="Patients")
# records = pd.read_excel(file_path, sheet_name="BedRecords")

# print("===== BED DATA =====")
# print("Total beds:", len(beds))
# print("Bed columns:", beds.columns.tolist())
# print("Bed number range:", beds["bed_No"].min(), "-", beds["bed_No"].max())

# print("\n===== PATIENT DATA =====")
# print("Total patients:", len(patients))
# print("Patient columns:", patients.columns.tolist())
# print("Patient ID range:", patients["patient_Id"].min(), "-", patients["patient_Id"].max())

# print("\n===== BED RECORDS =====")
# print("Admission ID range:", records["admission_Id"].min(), "-", records["admission_Id"].max())

# print("\nBeds already used in records:",
#       records["bed_No"].nunique())

# print("Patients already used in records:",
#       records["patient_Id"].nunique())
#====================================================================================================================
# import pandas as pd

# file_path = "dataset/HMERS_Preprocessed.xlsx"

# nurses = pd.read_excel(file_path, sheet_name="Nurse")
# helpers = pd.read_excel(file_path, sheet_name="Helpers")

# print("===== NURSES =====")
# print("Total nurses:", len(nurses))
# print("Columns:", nurses.columns.tolist())
# print(nurses.head(10).to_string(index=False))

# print("\n===== HELPERS =====")
# print("Total helpers:", len(helpers))
# print("Columns:", helpers.columns.tolist())
# print(helpers.head(10).to_string(index=False))

#============================================================================================================================
# import pandas as pd

# file_path = "dataset/HMERS_Preprocessed.xlsx"

# wards = pd.read_excel(file_path, sheet_name="Ward")
# beds = pd.read_excel(file_path, sheet_name="Bed")
# nurses = pd.read_excel(file_path, sheet_name="Nurse")
# helpers = pd.read_excel(file_path, sheet_name="Helpers")

# print("===== WARD STRUCTURE =====")
# print(wards.columns.tolist())
# print(wards.head(10).to_string(index=False))

# print("\n===== DEPARTMENT DISTRIBUTION =====")
# print("Nurse departments:")
# print(nurses["dept_Id"].value_counts().sort_index().to_string())

# print("\nHelper departments:")
# print(helpers["dept_Id"].value_counts().sort_index().to_string())

# print("\nWard departments:")
# print(wards["dept_Id"].value_counts().sort_index().to_string())

#=================================================================================================================================
import pandas as pd

file_path = "dataset/HMERS_Preprocessed.xlsx"

records = pd.read_excel(file_path, sheet_name="BedRecords")

print("===== PAYMENT METHODS =====")
print(records["mode_of_payment"].value_counts(dropna=False))

print("\n===== ADMISSION AMOUNTS =====")
print(records["amount"].describe())

print("\n===== AMOUNT RANGE =====")
print("Minimum:", records["amount"].min())
print("Maximum:", records["amount"].max())

print("\n===== NURSES PER DEPARTMENT =====")
nurses = pd.read_excel(file_path, sheet_name="Nurse")
print(nurses.groupby("dept_Id")["nurse_Id"].count().to_string())