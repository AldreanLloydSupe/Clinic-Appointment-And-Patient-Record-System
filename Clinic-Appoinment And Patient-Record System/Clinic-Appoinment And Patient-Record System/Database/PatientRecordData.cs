using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>One completed visit with its diagnoses and prescriptions.</summary>
public sealed record VisitHistoryEntry(
    int VisitId,
    int AppointmentId,
    DateTime Date,
    string ProviderName,
    string TypeName,
    string ChiefComplaint,
    string Observations,
    string TreatmentPlan,
    IReadOnlyList<ProviderDiagnosis> Diagnoses,
    IReadOnlyList<ProviderPrescription> Prescriptions)
{
    public string DiagnosisSummary => Diagnoses.Count == 0 ? "-" : string.Join("; ", Diagnoses.Select(d => d.Description));
}

/// <summary>One appointment of a patient, with its billing state (no clinical details).</summary>
public sealed record PatientAppointmentRow(
    int AppointmentId,
    DateTime Start,
    string ProviderName,
    string TypeName,
    string Status,
    string Reason,
    string Billing);

/// <summary>
/// Read-only patient record queries shared by the provider, receptionist and patient screens.
/// What each role sees depends on the method used: providers get full visit notes, patients get
/// visit notes without the provider's observations, receptionists only get the appointment list.
/// </summary>
public static class PatientRecordData
{
    // Completed visits of one patient (the visit note is complete or the appointment is Completed).
    private const string VisitScope = """
        FROM visitrecord AS v
        INNER JOIN appointment AS a ON a.AppointmentId = v.AppointmentId
        INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
        LEFT JOIN provider AS pr ON pr.ProviderId = a.ProviderId
        LEFT JOIN useraccount AS ua ON ua.UserId = pr.UserId
        LEFT JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
        WHERE a.PatientId = @patient_id
          AND a.AppointmentId <> @exclude_id
          AND (v.IsComplete = 1 OR s.StatusName = 'Completed')
        """;

    /// <summary>Completed visits of a patient, newest first, with diagnoses and prescriptions (3 queries in total).</summary>
    /// <param name="excludeAppointmentId">Leaves out the visit currently open in the visit note.</param>
    /// <param name="includeObservations">False for the patient portal: the provider's observations stay internal.</param>
    public static async Task<List<VisitHistoryEntry>> GetVisitHistoryAsync(int patientId, int excludeAppointmentId = 0, bool includeObservations = true)
    {
        var parameters = new (string, object?)[] { ("@patient_id", patientId), ("@exclude_id", excludeAppointmentId) };

        var visits = await Db.QueryAsync($"""
            SELECT v.VisitId, a.AppointmentId, a.StartDateTime,
                   COALESCE(ua.FullName, ua.Username, '') AS ProviderName,
                   COALESCE(t.TypeName, '') AS TypeName,
                   v.ChiefComplaint, v.Observations, v.TreatmentPlan
            {VisitScope}
            ORDER BY a.StartDateTime DESC;
            """,
            r => new
            {
                VisitId = r.Int("VisitId"),
                AppointmentId = r.Int("AppointmentId"),
                Date = r.Date("StartDateTime") ?? DateTime.MinValue,
                Provider = r.Str("ProviderName"),
                Type = r.Str("TypeName"),
                Complaint = r.Str("ChiefComplaint"),
                Observations = r.Str("Observations"),
                Plan = r.Str("TreatmentPlan")
            },
            parameters);

        if (visits.Count == 0)
        {
            return new List<VisitHistoryEntry>();
        }

        var diagnoses = (await Db.QueryAsync($"""
            SELECT d.VisitId, d.Description, d.DiagnosisCode
            FROM diagnosis AS d
            WHERE d.VisitId IN (SELECT v.VisitId {VisitScope})
            ORDER BY d.DiagnosisId;
            """,
            r => (VisitId: r.Int("VisitId"), Item: new ProviderDiagnosis(r.Str("Description"), r.Str("DiagnosisCode"))),
            parameters)).ToLookup(x => x.VisitId, x => x.Item);

        var prescriptions = (await Db.QueryAsync($"""
            SELECT p.VisitId, p.MedicationName, p.Dosage, p.Frequency, p.Duration, p.Instructions
            FROM prescription AS p
            WHERE p.VisitId IN (SELECT v.VisitId {VisitScope})
            ORDER BY p.PrescriptionId;
            """,
            r => (VisitId: r.Int("VisitId"), Item: new ProviderPrescription(r.Str("MedicationName"), r.Str("Dosage"), r.Str("Frequency"), r.Str("Duration"), r.Str("Instructions"))),
            parameters)).ToLookup(x => x.VisitId, x => x.Item);

        return visits.Select(v => new VisitHistoryEntry(
                v.VisitId, v.AppointmentId, v.Date, v.Provider, v.Type, v.Complaint,
                includeObservations ? v.Observations : string.Empty,
                v.Plan,
                diagnoses[v.VisitId].ToList(),
                prescriptions[v.VisitId].ToList()))
            .ToList();
    }

    /// <summary>
    /// Every appointment of a patient, newest first, with a billing summary.
    /// Contains no clinical information, so it is safe for the reception screens.
    /// </summary>
    public static Task<List<PatientAppointmentRow>> GetAppointmentHistoryAsync(int patientId) =>
        Db.QueryAsync("""
            SELECT a.AppointmentId, a.StartDateTime,
                   COALESCE(ua.FullName, ua.Username, '') AS ProviderName,
                   COALESCE(t.TypeName, '') AS TypeName,
                   s.StatusName, COALESCE(a.ReasonForVisit, '') AS Reason,
                   inv.InvoiceNumber,
                   COALESCE(inv.Total, 0) AS Total,
                   COALESCE(inv.Paid, 0) AS Paid
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            LEFT JOIN provider AS pr ON pr.ProviderId = a.ProviderId
            LEFT JOIN useraccount AS ua ON ua.UserId = pr.UserId
            LEFT JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            LEFT JOIN (
                SELECT i.AppointmentId, i.InvoiceNumber,
                       (SELECT COALESCE(SUM(COALESCE(ii.Quantity, 1) * COALESCE(ii.UnitPrice, 0)), 0)
                        FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS Total,
                       (SELECT COALESCE(SUM(py.Amount), 0) FROM payment AS py WHERE py.InvoiceId = i.InvoiceId) AS Paid
                FROM invoice AS i
                WHERE i.AppointmentId IS NOT NULL AND i.VoidedAt IS NULL
            ) AS inv ON inv.AppointmentId = a.AppointmentId
            WHERE a.PatientId = @patient_id
            ORDER BY a.StartDateTime DESC;
            """,
            r =>
            {
                string status = r.Str("StatusName");
                string billing = BillingLabel(status, r.Str("InvoiceNumber"), r.Dec("Total"), r.Dec("Paid"));

                return new PatientAppointmentRow(
                    r.Int("AppointmentId"),
                    r.Date("StartDateTime") ?? DateTime.MinValue,
                    r.Str("ProviderName"),
                    r.Str("TypeName"),
                    status,
                    r.Str("Reason"),
                    billing);
            },
            ("@patient_id", patientId));

    /// <summary>"INV-0001 - Paid", "INV-0001 - ₱300.00 due", "Not billed" (completed, no invoice) or "-".</summary>
    public static string BillingLabel(string status, string invoiceNumber, decimal total, decimal paid)
    {
        if (invoiceNumber.Length == 0)
            return status == "Completed" ? "Not billed" : "-";

        decimal balance = total - paid;
        return balance > 0m ? $"{invoiceNumber} - ₱{balance:N2} due" : $"{invoiceNumber} - Paid";
    }

    /// <summary>Billing label per appointment starting in [from, to), for the reception appointment list.</summary>
    public static async Task<Dictionary<int, string>> GetBillingByAppointmentAsync(DateTime from, DateTime to)
    {
        var rows = await Db.QueryAsync("""
            SELECT a.AppointmentId, s.StatusName, inv.InvoiceNumber,
                   COALESCE(inv.Total, 0) AS Total, COALESCE(inv.Paid, 0) AS Paid
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            LEFT JOIN (
                SELECT i.AppointmentId, i.InvoiceNumber,
                       (SELECT COALESCE(SUM(COALESCE(ii.Quantity, 1) * COALESCE(ii.UnitPrice, 0)), 0)
                        FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS Total,
                       (SELECT COALESCE(SUM(py.Amount), 0) FROM payment AS py WHERE py.InvoiceId = i.InvoiceId) AS Paid
                FROM invoice AS i
                WHERE i.AppointmentId IS NOT NULL AND i.VoidedAt IS NULL
            ) AS inv ON inv.AppointmentId = a.AppointmentId
            WHERE a.StartDateTime >= @from AND a.StartDateTime < @to;
            """,
            r => (Id: r.Int("AppointmentId"), Label: BillingLabel(r.Str("StatusName"), r.Str("InvoiceNumber"), r.Dec("Total"), r.Dec("Paid"))),
            ("@from", from), ("@to", to));
        return rows.ToDictionary(x => x.Id, x => x.Label);
    }
}
