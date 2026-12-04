-- Synthetic active admissions for HMERS
-- Generated from HMERS_data.xlsx
-- Execute this script ONCE.

USE [HMERS];
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.BedRecords ON;

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101329,
        274,
        383,
        3237,
        8743,
        '2026-11-25',
        NULL,
        20310,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101330,
        105,
        1044,
        3070,
        8408,
        '2026-11-06',
        NULL,
        34306,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101331,
        290,
        393,
        3262,
        8428,
        '2026-11-09',
        NULL,
        23413,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101332,
        144,
        1384,
        3136,
        8624,
        '2026-11-14',
        NULL,
        39142,
        N'Insurance'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101333,
        374,
        980,
        3333,
        8719,
        '2026-11-24',
        NULL,
        30493,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101334,
        209,
        1292,
        3187,
        8122,
        '2026-11-15',
        NULL,
        41094,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101335,
        235,
        234,
        3192,
        8610,
        '2026-11-25',
        NULL,
        42293,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101336,
        25,
        1306,
        3006,
        8896,
        '2026-11-16',
        NULL,
        26879,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101337,
        199,
        1194,
        3163,
        8559,
        '2026-11-16',
        NULL,
        45434,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101338,
        249,
        933,
        3210,
        8722,
        '2026-11-07',
        NULL,
        44668,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101339,
        357,
        1155,
        3313,
        8921,
        '2026-11-10',
        NULL,
        15037,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101340,
        506,
        1020,
        3489,
        9079,
        '2026-11-07',
        NULL,
        17627,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101341,
        382,
        1378,
        3354,
        8730,
        '2026-11-24',
        NULL,
        42527,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101342,
        84,
        447,
        3054,
        8990,
        '2026-11-08',
        NULL,
        47732,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101343,
        476,
        1116,
        3457,
        8525,
        '2026-11-08',
        NULL,
        36134,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101344,
        388,
        1571,
        3356,
        9043,
        '2026-11-23',
        NULL,
        32422,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101345,
        132,
        1566,
        3085,
        8564,
        '2026-11-18',
        NULL,
        48417,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101346,
        14,
        242,
        3023,
        8341,
        '2026-11-20',
        NULL,
        37639,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101347,
        396,
        1294,
        3364,
        8889,
        '2026-11-20',
        NULL,
        40233,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101348,
        381,
        544,
        3348,
        8219,
        '2026-11-12',
        NULL,
        38534,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101349,
        92,
        501,
        3062,
        8758,
        '2026-11-06',
        NULL,
        43227,
        N'Insurance'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101350,
        338,
        219,
        3311,
        8139,
        '2026-11-26',
        NULL,
        41044,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101351,
        79,
        117,
        3049,
        8155,
        '2026-11-06',
        NULL,
        49044,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101352,
        183,
        211,
        3152,
        8187,
        '2026-11-12',
        NULL,
        29476,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101353,
        341,
        894,
        3301,
        8161,
        '2026-11-18',
        NULL,
        17464,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101354,
        59,
        1234,
        3031,
        8963,
        '2026-11-26',
        NULL,
        18971,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101355,
        359,
        837,
        3304,
        8241,
        '2026-11-06',
        NULL,
        48742,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101356,
        340,
        398,
        3302,
        8086,
        '2026-11-11',
        NULL,
        43896,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101357,
        483,
        1322,
        3478,
        8141,
        '2026-11-26',
        NULL,
        38107,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101358,
        156,
        928,
        3134,
        8495,
        '2026-11-26',
        NULL,
        43735,
        N'Insurance'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101359,
        120,
        249,
        3089,
        8179,
        '2026-11-18',
        NULL,
        21335,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101360,
        489,
        1597,
        3482,
        8904,
        '2026-11-21',
        NULL,
        21745,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101361,
        473,
        1559,
        3467,
        8167,
        '2026-11-11',
        NULL,
        48129,
        N'Insurance'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101362,
        455,
        1103,
        3461,
        8734,
        '2026-11-26',
        NULL,
        15000,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101363,
        160,
        1006,
        3101,
        8679,
        '2026-11-06',
        NULL,
        25571,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101364,
        38,
        594,
        3021,
        8816,
        '2026-11-24',
        NULL,
        31175,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101365,
        431,
        1539,
        3393,
        8550,
        '2026-11-09',
        NULL,
        31049,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101366,
        397,
        1520,
        3361,
        8500,
        '2026-11-14',
        NULL,
        45404,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101367,
        497,
        296,
        3499,
        8948,
        '2026-11-15',
        NULL,
        25805,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101368,
        229,
        1254,
        3192,
        8684,
        '2026-11-21',
        NULL,
        29046,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101369,
        307,
        643,
        3258,
        8856,
        '2026-11-13',
        NULL,
        25075,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101370,
        241,
        1281,
        3200,
        8863,
        '2026-11-19',
        NULL,
        41924,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101371,
        376,
        846,
        3334,
        8079,
        '2026-11-16',
        NULL,
        36751,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101372,
        130,
        1337,
        3085,
        8721,
        '2026-11-21',
        NULL,
        18523,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101373,
        216,
        411,
        3181,
        8883,
        '2026-11-25',
        NULL,
        15097,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101374,
        228,
        167,
        3186,
        9059,
        '2026-11-21',
        NULL,
        22558,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101375,
        440,
        1412,
        3397,
        8893,
        '2026-11-13',
        NULL,
        43589,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101376,
        65,
        1478,
        3035,
        8250,
        '2026-11-24',
        NULL,
        25021,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101377,
        286,
        1082,
        3269,
        8289,
        '2026-11-26',
        NULL,
        47519,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101378,
        419,
        1196,
        3385,
        9044,
        '2026-11-15',
        NULL,
        47088,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101379,
        389,
        370,
        3358,
        8229,
        '2026-11-06',
        NULL,
        40728,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101380,
        435,
        119,
        3399,
        9058,
        '2026-11-13',
        NULL,
        43731,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101381,
        315,
        970,
        3279,
        8757,
        '2026-11-11',
        NULL,
        17688,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101382,
        314,
        1333,
        3289,
        8289,
        '2026-11-20',
        NULL,
        34897,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101383,
        157,
        1519,
        3128,
        8099,
        '2026-11-08',
        NULL,
        21569,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101384,
        223,
        1453,
        3187,
        8409,
        '2026-11-26',
        NULL,
        45264,
        N'Digital Wallet'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101385,
        244,
        652,
        3207,
        8399,
        '2026-11-09',
        NULL,
        32303,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101386,
        67,
        653,
        3043,
        8322,
        '2026-11-17',
        NULL,
        17122,
        N'Cash'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101387,
        180,
        658,
        3159,
        8085,
        '2026-11-15',
        NULL,
        17868,
        N'Card'
    );

    INSERT INTO dbo.BedRecords (
        admission_Id, bed_No, patient_Id, nurse_Id,
        helper_Id, admission_Date, discharge_Date,
        amount, mode_of_payment
    ) VALUES (
        101388,
        412,
        115,
        3382,
        9015,
        '2026-11-10',
        NULL,
        47042,
        N'Cash'
    );

    SET IDENTITY_INSERT dbo.BedRecords OFF;

    COMMIT TRANSACTION;
    PRINT 'Active admissions inserted successfully.';

END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    BEGIN TRY
        SET IDENTITY_INSERT dbo.BedRecords OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    THROW;
END CATCH;