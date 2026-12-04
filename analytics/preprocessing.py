
import pandas as pd
import numpy as np
from pathlib import Path

INPUT_FILE = "D:/University/HMS-ERS/Hospital-Management-and-Emergency-Response-System/dataset/HMERS_data.xlsx"
OUTPUT_FILE = "D:/University/HMS-ERS/Hospital-Management-and-Emergency-Response-System/dataset/HMERS_Preprocessed.xlsx"


print("Loading HMERS dataset...")

sheets = pd.read_excel(INPUT_FILE, sheet_name=None)

print("Total sheets:", len(sheets))

data = {name: df.copy() for name, df in sheets.items()}

primary_keys = {
    "Appointment": ["appointment_Id"],
    "Bed": ["bed_No"],
    "BedRecords": ["admission_Id"],
    "Department": ["dept_Id"],
    "Doctor": ["doct_Id"],
    "Helpers": ["helper_Id"],
    "MedicalRecord": ["record_Id"],
    "Nurse": ["nurse_Id"],
    "Patients": ["patient_Id"],
    "Room": ["room_No"],
    "RoomRecords": ["admission_Id"],
    "StaffShift": ["shift_Id"],
    "SurgeryRecord": ["surgery_Id"],
    "Ward": ["ward_No"],
    "Location": ["location_Id"],
    "Road": ["road_Id"],
    "Ambulance": ["unit_Id"],
    "Emergency": ["emergency_Id"],
    "Dispatch": ["dispatch_Id"],
    "StatusHistory": ["history_Id"],
    "Alert": ["alert_Id"],
    "Role": ["role_Id"],
    "Permission": ["permission_Id"],
    "RolePermission": ["role_Id", "permission_Id"],
    "AppUser": ["user_Id"],
    "UserRole": ["user_Id", "role_Id"],
    "IdsAlert": ["idsAlert_Id"],
    "EmergencyRequest": ["request_Id"]
}

foreign_keys = {
    "Appointment": {
        "patient_Id": ("Patients", "patient_Id"),
        "doct_Id": ("Doctor", "doct_Id")
    },

    "Bed": {
        "ward_No": ("Ward", "ward_No")
    },

    "BedRecords": {
        "bed_No": ("Bed", "bed_No"),
        "patient_Id": ("Patients", "patient_Id"),
        "nurse_Id": ("Nurse", "nurse_Id"),
        "helper_Id": ("Helpers", "helper_Id")
    },

    "Doctor": {
        "dept_Id": ("Department", "dept_Id")
    },

    "Helpers": {
        "dept_Id": ("Department", "dept_Id")
    },

    "MedicalRecord": {
        "doct_Id": ("Doctor", "doct_Id"),
        "patient_Id": ("Patients", "patient_Id")
    },

    "Nurse": {
        "dept_Id": ("Department", "dept_Id")
    },

    "Room": {
        "dept_Id": ("Department", "dept_Id")
    },

    "RoomRecords": {
        "room_no": ("Room", "room_No"),
        "patient_Id": ("Patients", "patient_Id"),
        "nurse_Id": ("Nurse", "nurse_Id"),
        "helper_Id": ("Helpers", "helper_Id")
    },

    "StaffShift": {
        "doct_Id": ("Doctor", "doct_Id"),
        "nurse_Id": ("Nurse", "nurse_Id"),
        "helper_Id": ("Helpers", "helper_Id")
    },

    "SurgeryRecord": {
        "patient_Id": ("Patients", "patient_Id"),
        "surgeon_Id": ("Doctor", "doct_Id"),
        "room_no": ("Room", "room_No"),
        "nurse_Id": ("Nurse", "nurse_Id"),
        "helper_Id": ("Helpers", "helper_Id")
    },

    "Ward": {
        "dept_Id": ("Department", "dept_Id")
    },

    "Road": {
        "from_Location_Id": ("Location", "location_Id"),
        "to_Location_Id": ("Location", "location_Id")
    },

    "Ambulance": {
        "dept_Id": ("Department", "dept_Id"),
        "base_Location_Id": ("Location", "location_Id")
    },

    "Emergency": {
        "patient_Id": ("Patients", "patient_Id"),
        "location_Id": ("Location", "location_Id"),
        "doct_Id": ("Doctor", "doct_Id"),
        "admission_Id": ("BedRecords", "admission_Id")
    },

    "Dispatch": {
        "emergency_Id": ("Emergency", "emergency_Id"),
        "unit_Id": ("Ambulance", "unit_Id"),
        "nurse_Id": ("Nurse", "nurse_Id"),
        "helper_Id": ("Helpers", "helper_Id"),
        "origin_Location_Id": ("Location", "location_Id")
    },

    "Alert": {
        "emergency_Id": ("Emergency", "emergency_Id"),
        "unit_Id": ("Ambulance", "unit_Id")
    },

    "RolePermission": {
        "role_Id": ("Role", "role_Id"),
        "permission_Id": ("Permission", "permission_Id")
    },

    "UserRole": {
        "user_Id": ("AppUser", "user_Id"),
        "role_Id": ("Role", "role_Id")
    },

    "EmergencyRequest": {
        "patient_Id": ("Patients", "patient_Id"),
        "location_Id": ("Location", "location_Id"),
        "emergency_Id": ("Emergency", "emergency_Id")
    }
}

date_columns = {
    "Appointment": ["appointment_Date"],
    "BedRecords": ["admission_Date", "discharge_Date"],
    "MedicalRecord": ["visit_Date", "next_Visit"],
    "Patients": ["Date_Of_Birth"],
    "RoomRecords": ["admission_Date", "discharge_Date"],
    "StaffShift": ["shift_Date"],
    "SurgeryRecord": ["surgery_Date"],
    "Emergency": ["reported_At", "closed_At"],
    "Dispatch": [
        "assigned_At", "departed_At", "arrived_Scene_At",
        "left_Scene_At", "arrived_Hospital_At",
        "left_Hospital_At", "completed_At"
    ],
    "StatusHistory": ["changed_At"],
    "Alert": ["created_At", "resolved_At"],
    "AppUser": ["created_At"],
    "IdsAlert": ["detected_At", "resolved_At"],
    "EmergencyRequest": ["reported_At"]
}

overview = []

for name, df in data.items():

    overview.append({
        "Table": name,
        "Rows": len(df),
        "Columns": len(df.columns),
        "Missing_Cells": int(df.isna().sum().sum()),
        "Duplicate_Rows": int(df.duplicated().sum())
    })

overview_df = pd.DataFrame(overview)

print(overview_df.to_string(index=False))

 
# 6. STANDARDIZE COLUMN NAMES AND TEXT VALUES
for name, df in data.items():

    # Remove accidental spaces around column names
    df.columns = df.columns.astype(str).str.strip()

    # Standardize text values
    for col in df.select_dtypes(include=["object"]).columns:

        df[col] = (
            df[col]
            .astype("string")
            .str.strip()
            .str.replace(r"\s+", " ", regex=True)
        )

        # Convert empty strings into missing values
        df[col] = df[col].replace("", pd.NA)

    data[name] = df

print("\nText standardization completed.")

duplicate_report = []

for name, df in data.items():

    before = len(df)

    duplicate_count = int(df.duplicated().sum())

    # Remove only completely identical rows
    df = df.drop_duplicates().copy()

    after = len(df)

    duplicate_report.append({
        "Table": name,
        "Duplicates_Found": duplicate_count,
        "Rows_Removed": before - after,
        "Rows_Remaining": after
    })

    data[name] = df

duplicate_report_df = pd.DataFrame(duplicate_report)

print("\n========== DUPLICATE REPORT ==========")
print(duplicate_report_df.to_string(index=False))


pk_report = []

for table, columns in primary_keys.items():

    if table not in data:
        continue

    df = data[table]

    if not all(col in df.columns for col in columns):
        pk_report.append({
            "Table": table,
            "Primary_Key": ", ".join(columns),
            "Duplicate_Keys": "COLUMN MISSING",
            "Missing_Key_Values": "COLUMN MISSING"
        })
        continue

    duplicate_count = int(
        df.duplicated(subset=columns, keep=False).sum()
    )

    missing_count = int(df[columns].isna().any(axis=1).sum())

    pk_report.append({
        "Table": table,
        "Primary_Key": ", ".join(columns),
        "Duplicate_Keys": duplicate_count,
        "Missing_Key_Values": missing_count
    })

pk_report_df = pd.DataFrame(pk_report)

print("\n========== PRIMARY KEY VALIDATION ==========")
print(pk_report_df.to_string(index=False))
 
# 9. STANDARDIZE AND VALIDATE DATE COLUMNS 

date_report = []

for table, columns in date_columns.items():

    if table not in data:
        continue

    df = data[table]

    for col in columns:

        if col not in df.columns:
            continue

        original = df[col].copy()

        converted = pd.to_datetime(
            original,
            errors="coerce"
        )

        invalid = original.notna() & converted.isna()

        # Detect invalid date values
        date_report.append({
            "Table": table,
            "Column": col,
            "Invalid_Dates": int(invalid.sum()),
            "Missing_Dates": int(original.isna().sum())
        })

        df[col] = converted

    data[table] = df

date_report_df = pd.DataFrame(date_report)

print("\n========== DATE VALIDATION ==========")
print(date_report_df.to_string(index=False))
 
# 10. VALIDATE FOREIGN KEY RELATIONSHIPS
 

fk_report = []
fk_details = []

for child_table, relationships in foreign_keys.items():

    if child_table not in data:
        continue

    child_df = data[child_table]

    for child_col, (parent_table, parent_col) in relationships.items():

        if child_col not in child_df.columns:
            continue

        if parent_table not in data:
            continue

        parent_df = data[parent_table]

        if parent_col not in parent_df.columns:
            continue

        parent_values = set(
            parent_df[parent_col].dropna().tolist()
        )

        # Null foreign keys are allowed in this check
        invalid_mask = (
            child_df[child_col].notna()
            & ~child_df[child_col].isin(parent_values)
        )

        invalid_rows = child_df[invalid_mask]

        fk_report.append({
            "Child_Table": child_table,
            "Foreign_Key": child_col,
            "Parent_Table": parent_table,
            "Parent_Key": parent_col,
            "Invalid_References": int(invalid_mask.sum())
        })

        if not invalid_rows.empty:

            for index, row in invalid_rows.iterrows():

                fk_details.append({
                    "Child_Table": child_table,
                    "Child_Row_Index": index,
                    "Foreign_Key": child_col,
                    "Invalid_Value": row[child_col],
                    "Expected_Parent_Table": parent_table
                })

fk_report_df = pd.DataFrame(fk_report)
fk_details_df = pd.DataFrame(fk_details)

print("\n========== FOREIGN KEY VALIDATION ==========")
print(fk_report_df.to_string(index=False))
 
# 11. VALIDATE POLYMORPHIC STATUS HISTORY REFERENCES
 
status_history_report = []

if "StatusHistory" in data:

    history = data["StatusHistory"]

    if {"entity_Type", "entity_Id"}.issubset(history.columns):

        entity_map = {
            "Emergency": ("Emergency", "emergency_Id"),
            "Ambulance": ("Ambulance", "unit_Id")
        }

        for entity, (parent_table, parent_key) in entity_map.items():

            subset = history[
                history["entity_Type"] == entity
            ]

            valid_ids = set(
                data[parent_table][parent_key].dropna()
            )

            invalid = (
                subset["entity_Id"].notna()
                & ~subset["entity_Id"].isin(valid_ids)
            )

            status_history_report.append({
                "Entity_Type": entity,
                "Records_Checked": len(subset),
                "Invalid_References": int(invalid.sum())
            })

status_history_report_df = pd.DataFrame(
    status_history_report
)
 
# 12. CHECK NUMERIC AND LOGICAL VALUES 
numeric_checks = []

def check_range(table, column, minimum=None, maximum=None):

    if table not in data:
        return

    df = data[table]

    if column not in df.columns:
        return

    values = pd.to_numeric(df[column], errors="coerce")

    invalid = pd.Series(False, index=df.index)

    if minimum is not None:
        invalid |= values.notna() & (values < minimum)

    if maximum is not None:
        invalid |= values.notna() & (values > maximum)

    numeric_checks.append({
        "Table": table,
        "Column": column,
        "Invalid_Values": int(invalid.sum()),
        "Expected_Minimum": minimum,
        "Expected_Maximum": maximum
    })


# Positive or non-negative values
check_range("Appointment", "payment_amount", 0)
check_range("BedRecords", "amount", 0)
check_range("RoomRecords", "amount", 0)
check_range("Road", "distance_Km", 0)
check_range("Road", "travel_Time_Min", 0)
check_range("Dispatch", "distance_To_Scene_Km", 0)
check_range("Dispatch", "distance_To_Hospital_Km", 0)

# Clinical and emergency values
check_range("Emergency", "severity_Level", 1, 5)
check_range("Emergency", "priority_Score", 0, 100)
check_range("Patients", "contact_No", 0)
check_range("Location", "latitude", -90, 90)
check_range("Location", "longitude", -180, 180)
check_range("EmergencyRequest", "latitude", -90, 90)
check_range("EmergencyRequest", "longitude", -180, 180)

numeric_report_df = pd.DataFrame(numeric_checks)

print("\n========== NUMERIC VALIDATION ==========")
print(numeric_report_df.to_string(index=False))
 
# 13. CHECK DATE LOGIC
 

logical_date_checks = []

def compare_dates(table, first_col, second_col):

    if table not in data:
        return

    df = data[table]

    if not {first_col, second_col}.issubset(df.columns):
        return

    invalid = (
        df[first_col].notna()
        & df[second_col].notna()
        & (df[second_col] < df[first_col])
    )

    logical_date_checks.append({
        "Table": table,
        "Comparison": f"{second_col} >= {first_col}",
        "Invalid_Records": int(invalid.sum())
    })


compare_dates(
    "BedRecords", "admission_Date", "discharge_Date"
)

compare_dates(
    "RoomRecords", "admission_Date", "discharge_Date"
)

compare_dates(
    "MedicalRecord", "visit_Date", "next_Visit"
)

compare_dates(
    "Emergency", "reported_At", "closed_At"
)

compare_dates(
    "Alert", "created_At", "resolved_At"
)

compare_dates(
    "EmergencyRequest", "reported_At", "reported_At"
)

logical_date_report_df = pd.DataFrame(logical_date_checks)
 
# 14. CHECK CATEGORY CONSISTENCY
 

category_columns = {
    "Patients": ["Gender"],
    "Doctor": ["Gender"],
    "Nurse": ["Gender"],
    "Helpers": ["Gender"],
    "EmergencyRequest": ["request_Status"],
    "Emergency": ["status", "arrival_Mode"],
    "Appointment": [
        "appointment_status",
        "mode_of_payment",
        "mode_of_appointment"
    ],
    "Road": ["road_Type"],
    "Ambulance": ["status", "unit_Type"]
}

category_report = []

for table, columns in category_columns.items():

    if table not in data:
        continue

    df = data[table]

    for col in columns:

        if col not in df.columns:
            continue

        unique_values = df[col].dropna().unique()

        category_report.append({
            "Table": table,
            "Column": col,
            "Unique_Values": ", ".join(
                map(str, unique_values)
            )
        })

category_report_df = pd.DataFrame(category_report)
 
# 15. NORMALIZATION - MIN MAX SCALING
 

# This is numerical normalization for analysis/ML.
# It does NOT replace database normalization (1NF, 2NF, 3NF).

scaling_columns = {
    "Appointment": ["payment_amount"],
    "BedRecords": ["amount"],
    "RoomRecords": ["amount"],
    "MedicalRecord": [
        "curr_Weight",
        "curr_height",
        "curr_Temp_F"
    ],
    "Road": [
        "distance_Km",
        "travel_Time_Min"
    ],
    "Emergency": [
        "severity_Level",
        "priority_Score"
    ],
    "Dispatch": [
        "distance_To_Scene_Km",
        "distance_To_Hospital_Km"
    ]
}

normalized_data = []

for table, columns in scaling_columns.items():

    if table not in data:
        continue

    df = data[table]

    for col in columns:

        if col not in df.columns:
            continue

        values = pd.to_numeric(df[col], errors="coerce")

        minimum = values.min()
        maximum = values.max()

        if pd.isna(minimum) or pd.isna(maximum):
            continue

        if maximum == minimum:
            scaled = values.where(values.isna(), 0)
        else:
            scaled = (values - minimum) / (maximum - minimum)

        for index, value in scaled.items():

            normalized_data.append({
                "Table": table,
                "Row_Index": index,
                "Column": col,
                "Original_Value": values.loc[index],
                "Normalized_Value": value
            })

normalized_df = pd.DataFrame(normalized_data)

# Original columns are preserved.
# Normalized values are stored separately.
 
# 16. MISSING VALUE REPORT
 
missing_report = []

for table, df in data.items():

    for col in df.columns:

        missing_report.append({
            "Table": table,
            "Column": col,
            "Missing_Values": int(df[col].isna().sum()),
            "Missing_Percentage": round(
                df[col].isna().mean() * 100, 2
            )
        })

missing_report_df = pd.DataFrame(missing_report)
 
# 17. EXPORT PREPROCESSED DATA AND REPORTS
 

print("\nExporting results...")

with pd.ExcelWriter(OUTPUT_FILE, engine="openpyxl") as writer:

    # Cleaned original tables
    for table, df in data.items():
        df.to_excel(
            writer,
            sheet_name=table[:31],
            index=False
        )

    # Quality reports
    overview_df.to_excel(
        writer, sheet_name="Dataset_Overview", index=False
    )

    duplicate_report_df.to_excel(
        writer, sheet_name="Duplicate_Report", index=False
    )

    pk_report_df.to_excel(
        writer, sheet_name="PrimaryKey_Report", index=False
    )

    fk_report_df.to_excel(
        writer, sheet_name="ForeignKey_Report", index=False
    )

    fk_details_df.to_excel(
        writer, sheet_name="FK_Invalid_Details", index=False
    )

    status_history_report_df.to_excel(
        writer, sheet_name="StatusHistory_Check", index=False
    )

    date_report_df.to_excel(
        writer, sheet_name="Date_Report", index=False
    )

    numeric_report_df.to_excel(
        writer, sheet_name="Numeric_Report", index=False
    )

    logical_date_report_df.to_excel(
        writer, sheet_name="Date_Logic_Report", index=False
    )

    category_report_df.to_excel(
        writer, sheet_name="Category_Report", index=False
    )

    missing_report_df.to_excel(
        writer, sheet_name="Missing_Report", index=False
    )

    normalized_df.to_excel(
        writer, sheet_name="Normalized_Numeric_Data", index=False
    )

 
print("HMERS PREPROCESSING COMPLETED!")
print("Output file:", OUTPUT_FILE)
 
#==========================----------------------------------=================================-==-=-=-=-======----------------

# import pandas as pd
# import random
# from pathlib import Path
# from datetime import date, datetime, timedelta
# from openpyxl import load_workbook

# # =====================================================
# # 1. CONFIGURATION
# # =====================================================

# FILE_PATH = Path(
#     r"D:\University\HMS-ERS\Hospital-Management-and-Emergency-Response-System\dataset\HMERS_data.xlsx"
# )

# SQL_PATH = Path(
#     r"D:\University\HMS-ERS\Hospital-Management-and-Emergency-Response-System\database\Insert_Synthetic_ActiveAdmissions.sql"
# )

# NUMBER_OF_ADMISSIONS = 60
# RANDOM_SEED = 20261126

# rng = random.Random(RANDOM_SEED)

# # =====================================================
# # 2. LOAD ORIGINAL EXCEL DATA
# # =====================================================

# if not FILE_PATH.exists():
#     raise FileNotFoundError(f"File not found: {FILE_PATH}")

# beds = pd.read_excel(FILE_PATH, sheet_name="Bed")
# patients = pd.read_excel(FILE_PATH, sheet_name="Patients")
# wards = pd.read_excel(FILE_PATH, sheet_name="Ward")
# nurses = pd.read_excel(FILE_PATH, sheet_name="Nurse")
# helpers = pd.read_excel(FILE_PATH, sheet_name="Helpers")
# records = pd.read_excel(FILE_PATH, sheet_name="BedRecords")

# print("Original HMERS_data.xlsx loaded successfully.")

# # =====================================================
# # 3. VALIDATE EXISTING RECORDS
# # =====================================================

# required_columns = [
#     "admission_Id",
#     "bed_No",
#     "patient_Id",
#     "nurse_Id",
#     "helper_Id",
#     "admission_Date",
#     "discharge_Date",
#     "amount",
#     "mode_of_payment"
# ]

# if not set(required_columns).issubset(records.columns):
#     raise ValueError("BedRecords columns do not match expected structure.")

# if records["discharge_Date"].isna().any():
#     raise ValueError(
#         "Active admissions already exist. "
#         "Stopping to prevent duplicate generation."
#     )

# if records["admission_Id"].duplicated().any():
#     raise ValueError("Duplicate admission IDs found.")

# # =====================================================
# # 4. IDENTIFY ELIGIBLE BEDS AND DEPARTMENTS
# # =====================================================

# bed_data = beds.merge(
#     wards[["ward_No", "dept_Id"]],
#     on="ward_No",
#     how="inner"
# )

# nurse_departments = set(nurses["dept_Id"].dropna())
# helper_departments = set(helpers["dept_Id"].dropna())

# eligible_departments = (
#     nurse_departments.intersection(helper_departments)
# )

# eligible_beds = bed_data[
#     bed_data["dept_Id"].isin(eligible_departments)
# ].copy()

# if len(eligible_beds) < NUMBER_OF_ADMISSIONS:
#     raise ValueError("Not enough eligible beds.")

# # Randomly select 60 different beds.
# selected_beds = eligible_beds.sample(
#     n=NUMBER_OF_ADMISSIONS,
#     random_state=RANDOM_SEED
# ).reset_index(drop=True)

# # =====================================================
# # 5. SELECT PATIENTS WITHOUT PREVIOUS ADMISSIONS
# # =====================================================

# previously_admitted = set(
#     records["patient_Id"].dropna()
# )

# unused_patients = patients[
#     ~patients["patient_Id"].isin(previously_admitted)
# ].copy()

# if len(unused_patients) < NUMBER_OF_ADMISSIONS:
#     raise ValueError("Not enough unused patients.")

# selected_patients = unused_patients.sample(
#     n=NUMBER_OF_ADMISSIONS,
#     random_state=RANDOM_SEED
# ).reset_index(drop=True)

# # =====================================================
# # 6. PREPARE STAFF BY DEPARTMENT
# # =====================================================

# nurses_by_department = {
#     dept: group["nurse_Id"].tolist()
#     for dept, group in nurses.groupby("dept_Id")
# }

# helpers_by_department = {
#     dept: group["helper_Id"].tolist()
#     for dept, group in helpers.groupby("dept_Id")
# }

# # =====================================================
# # 7. GENERATE 60 ACTIVE ADMISSIONS
# # =====================================================

# next_admission_id = int(
#     records["admission_Id"].max()
# ) + 1

# payment_counts = records["mode_of_payment"].value_counts()

# payment_methods = payment_counts.index.tolist()
# payment_weights = payment_counts.values.tolist()

# today = date.today()

# new_records = []

# for i in range(NUMBER_OF_ADMISSIONS):

#     bed = selected_beds.iloc[i]
#     patient = selected_patients.iloc[i]

#     department_id = int(bed["dept_Id"])

#     available_nurses = nurses_by_department.get(
#         department_id, []
#     )

#     available_helpers = helpers_by_department.get(
#         department_id, []
#     )

#     if not available_nurses or not available_helpers:
#         raise ValueError(
#             f"No matching staff for department {department_id}"
#         )

#     nurse_id = rng.choice(available_nurses)
#     helper_id = rng.choice(available_helpers)

#     admission_date = today - timedelta(
#         days=rng.randint(0, 20)
#     )

#     amount = rng.randint(15000, 50000)

#     payment_method = rng.choices(
#         payment_methods,
#         weights=payment_weights,
#         k=1
#     )[0]

#     new_records.append({
#         "admission_Id": next_admission_id + i,
#         "bed_No": int(bed["bed_No"]),
#         "patient_Id": int(patient["patient_Id"]),
#         "nurse_Id": int(nurse_id),
#         "helper_Id": int(helper_id),
#         "admission_Date": admission_date,
#         "discharge_Date": None,
#         "amount": amount,
#         "mode_of_payment": payment_method
#     })

# new_df = pd.DataFrame(new_records)

# # =====================================================
# # 8. VALIDATE GENERATED RECORDS
# # =====================================================

# assert len(new_df) == NUMBER_OF_ADMISSIONS
# assert new_df["admission_Id"].is_unique
# assert new_df["bed_No"].is_unique
# assert new_df["patient_Id"].is_unique
# assert new_df["discharge_Date"].isna().all()

# assert set(new_df["bed_No"]).issubset(set(beds["bed_No"]))
# assert set(new_df["patient_Id"]).issubset(set(patients["patient_Id"]))
# assert set(new_df["nurse_Id"]).issubset(set(nurses["nurse_Id"]))
# assert set(new_df["helper_Id"]).issubset(set(helpers["helper_Id"]))

# # =====================================================
# # 9. GENERATE SQL INSERT SCRIPT
# # =====================================================

# SQL_PATH.parent.mkdir(parents=True, exist_ok=True)

# sql_lines = [
#     "-- Synthetic active admissions for HMERS",
#     "-- Generated from HMERS_data.xlsx",
#     "-- Execute this script ONCE.",
#     "",
#     "USE [HMERS];",
#     "SET XACT_ABORT ON;",
#     "",
#     "BEGIN TRY",
#     "    BEGIN TRANSACTION;",
#     "",
#     "    SET IDENTITY_INSERT dbo.BedRecords ON;",
#     ""
# ]

# for record in new_records:

#     admission_date = record["admission_Date"].strftime("%Y-%m-%d")

#     payment = str(
#         record["mode_of_payment"]
#     ).replace("'", "''")

#     sql_lines.extend([
#         "    INSERT INTO dbo.BedRecords (",
#         "        admission_Id, bed_No, patient_Id, nurse_Id,",
#         "        helper_Id, admission_Date, discharge_Date,",
#         "        amount, mode_of_payment",
#         "    ) VALUES (",
#         f"        {record['admission_Id']},",
#         f"        {record['bed_No']},",
#         f"        {record['patient_Id']},",
#         f"        {record['nurse_Id']},",
#         f"        {record['helper_Id']},",
#         f"        '{admission_date}',",
#         "        NULL,",
#         f"        {record['amount']},",
#         f"        N'{payment}'",
#         "    );",
#         ""
#     ])

# sql_lines.extend([
#     "    SET IDENTITY_INSERT dbo.BedRecords OFF;",
#     "",
#     "    COMMIT TRANSACTION;",
#     "    PRINT 'Active admissions inserted successfully.';",
#     "",
#     "END TRY",
#     "BEGIN CATCH",
#     "    IF XACT_STATE() <> 0",
#     "        ROLLBACK TRANSACTION;",
#     "",
#     "    BEGIN TRY",
#     "        SET IDENTITY_INSERT dbo.BedRecords OFF;",
#     "    END TRY",
#     "    BEGIN CATCH",
#     "    END CATCH;",
#     "",
#     "    THROW;",
#     "END CATCH;"
# ])

# SQL_PATH.write_text(
#     "\n".join(sql_lines),
#     encoding="utf-8"
# )

# # =====================================================
# # 10. UPDATE ORIGINAL EXCEL WORKBOOK
# # =====================================================

# workbook = load_workbook(FILE_PATH)

# worksheet = workbook["BedRecords"]

# headers = [
#     cell.value
#     for cell in worksheet[1]
# ]

# if not set(required_columns).issubset(headers):
#     raise ValueError("Excel BedRecords headers do not match.")

# for record in new_records:

#     row = []

#     for header in headers:

#         value = record.get(header)

#         if isinstance(value, date) and not isinstance(value, datetime):
#             value = datetime.combine(
#                 value,
#                 datetime.min.time()
#             )

#         row.append(value)

#     worksheet.append(row)

# workbook.save(FILE_PATH)
# workbook.close()

# # =====================================================
# # 11. FINAL SUMMARY
# # =====================================================

# print("\n========== SUCCESS ==========")

# print("Original admissions:", len(records))
# print("New active admissions:", len(new_df))
# print("Updated total admissions:", len(records) + len(new_df))

# print("Active admissions:", new_df["discharge_Date"].isna().sum())
# print("Unique occupied beds:", new_df["bed_No"].nunique())
# print("Unique patients:", new_df["patient_Id"].nunique())

# print("\nUpdated original Excel file:")
# print(FILE_PATH)

# print("\nGenerated SQL insertion script:")
# print(SQL_PATH)

# print("\nGenerated records preview:")
# print(new_df.head(10).to_string(index=False))

# print("\nExcel and SQL records generated successfully.")

