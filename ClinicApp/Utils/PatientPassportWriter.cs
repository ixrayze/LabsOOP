using System.Text;
using ClinicApp.Events;
using ClinicApp.Models;

namespace ClinicApp.Utils;

// Другий незалежний підписник: менеджери про нього не знають, підписку робить Clinic.
public class PatientPassportWriter
{
    private readonly Clinic _clinic;
    private readonly string _directory;

    public PatientPassportWriter(Clinic clinic, string directory = "patients")
    {
        _clinic = clinic;
        _directory = directory;

        Directory.CreateDirectory(_directory);
    }

    // Три тригери — одна логіка: обробники лише передають PatientId.
    public void OnPatientAdded(object? sender, PatientEventArgs e) =>
        WritePassport(e.PatientId);

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e) =>
        WritePassport(e.PatientId);

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e) =>
        WritePassport(e.PatientId);

    private void WritePassport(int patientId)
    {
        Patient? patient = _clinic.Patients.FindById(patientId);

        // Ранній вихід: без пацієнта не створюємо порожній файл.
        if (patient == null)
        {
            return;
        }

        string path = Path.Combine(_directory, $"passport_{patient.Id}.txt");

        // append: false — паспорт є знімком поточного стану, а не журналом.
        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

        writer.WriteLine($"=== Паспорт пацієнта #{patient.Id} ===");
        writer.WriteLine($"Згенеровано: {DateTime.Now:dd.MM.yyyy HH:mm}");
        writer.WriteLine();

        writer.WriteLine($"Ім'я: {patient.FullName}");
        writer.WriteLine(
            $"Дата народження: {patient.DateOfBirth:dd.MM.yyyy} " +
            $"({ClinicFormatter.FormatAge(patient.Age)})");
        writer.WriteLine(
            $"Група крові: {ClinicFormatter.FormatBloodType(patient.BloodType)}   " +
            $"Телефон: {ClinicFormatter.FormatPhone(patient.Phone)}");
        writer.WriteLine();

        Diagnosis[] diagnoses = _clinic.MedicalRecords.GetDiagnoses(patient.Id);
        writer.WriteLine("-- Діагнози --");

        for (int i = 0; i < diagnoses.Length; i++)
        {
            writer.WriteLine(diagnoses[i].GetSummary());
        }

        WriteEmptyMark(writer, diagnoses.Length);

        LabResult[] labResults = _clinic.MedicalRecords.GetLabResults(patient.Id);
        writer.WriteLine("-- Аналізи --");

        for (int i = 0; i < labResults.Length; i++)
        {
            writer.WriteLine(labResults[i].GetSummary());
        }

        WriteEmptyMark(writer, labResults.Length);

        Prescription[] prescriptions = _clinic.MedicalRecords.GetPrescriptions(patient.Id);
        writer.WriteLine("-- Рецепти --");

        for (int i = 0; i < prescriptions.Length; i++)
        {
            writer.WriteLine(prescriptions[i].GetSummary());
        }

        WriteEmptyMark(writer, prescriptions.Length);
        writer.WriteLine();

        Appointment[] appointments = _clinic.Appointments.GetByPatient(patient.Id);
        writer.WriteLine("-- Записи --");

        for (int i = 0; i < appointments.Length; i++)
        {
            Appointment a = appointments[i];

            writer.WriteLine(
                $"[{a.Id}] {a.GetDescription()} | {a.ScheduledAt:dd.MM.yyyy HH:mm} | " +
                $"{a.Status} | {a.GetCost():F2} грн");
        }

        WriteEmptyMark(writer, appointments.Length);
        writer.WriteLine();

        TreatmentPlan[] plans = _clinic.TreatmentPlans.GetByPatient(patient.Id);
        writer.WriteLine("-- Плани лікування --");

        for (int i = 0; i < plans.Length; i++)
        {
            writer.WriteLine(
                $"[{plans[i].Id}] {plans[i].Diagnosis} | " +
                $"{plans[i].DurationDays} днів | {plans[i].Status}");
        }

        WriteEmptyMark(writer, plans.Length);
        writer.WriteLine();

        writer.WriteLine(
            $"Заборгованість: {_clinic.Billing.GetPatientDebt(patient.Id):F2} грн");
    }

    private static void WriteEmptyMark(StreamWriter writer, int count)
    {
        if (count == 0)
        {
            writer.WriteLine("(немає)");
        }
    }
}
