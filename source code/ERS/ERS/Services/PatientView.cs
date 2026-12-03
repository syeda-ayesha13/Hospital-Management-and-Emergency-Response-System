using ERS.Core.Models;
using ERS.Data;
using ERS.DTOs;

namespace ERS.Services;

/// <summary>The four role-based views of patient data (contract section 3.1).</summary>
public enum PatientViewKind
{
    /// <summary>No authenticated user: only PatientId and IsTemporary.</summary>
    Basic,
    /// <summary>Nurse: no contact number, no address.</summary>
    Clinical,
    /// <summary>EmergencyCoordinator: no address, no date of birth (age is shown).</summary>
    Coordination,
    /// <summary>Admin, Receptionist, Doctor: everything.</summary>
    Full
}

/// <summary>Pure mapping from a patient row to the role-filtered response (no database, easy to test).</summary>
public static class PatientView
{
    /// <summary>The view for a role. No user, or an unknown role, gets the least-privilege Basic view.</summary>
    public static PatientViewKind For(bool isAuthenticated, string? role)
    {
        if (!isAuthenticated)
        {
            return PatientViewKind.Basic;
        }

        return role switch
        {
            Roles.Admin or Roles.Receptionist or Roles.Doctor => PatientViewKind.Full,
            Roles.Nurse => PatientViewKind.Clinical,
            Roles.EmergencyCoordinator => PatientViewKind.Coordination,
            _ => PatientViewKind.Basic
        };
    }

    /// <summary>Search may match contact numbers only for views that show them.</summary>
    public static bool CanSeeContact(PatientViewKind view) =>
        view is PatientViewKind.Full or PatientViewKind.Coordination;

    public static PatientResponseDto Apply(PatientRecord p, PatientViewKind view, DateOnly today)
    {
        int? age = p.DateOfBirth is DateOnly dob ? PatientRules.AgeOn(dob, today) : null;

        return view switch
        {
            PatientViewKind.Full => new PatientResponseDto(
                p.PatientId, p.IsTemporary, p.FirstName, p.LastName, p.Gender,
                p.DateOfBirth, age, p.ContactNo, p.Address),

            PatientViewKind.Clinical => new PatientResponseDto(
                p.PatientId, p.IsTemporary, p.FirstName, p.LastName, p.Gender,
                p.DateOfBirth, age, ContactNo: null, Address: null),

            PatientViewKind.Coordination => new PatientResponseDto(
                p.PatientId, p.IsTemporary, p.FirstName, p.LastName, p.Gender,
                DateOfBirth: null, age, p.ContactNo, Address: null),

            _ => new PatientResponseDto(
                p.PatientId, p.IsTemporary, null, null, null, null, null, null, null)
        };
    }
}
