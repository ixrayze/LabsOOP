using System.Text;
using ClinicApp.Interfaces;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class ClinicExporter
{
    private const string Separator = "----------------------------------------";

    private readonly Clinic _clinic;
    private readonly string _baseDir;

    public ClinicExporter(Clinic clinic, string baseDir = "reports")
    {
        _clinic = clinic;
        _baseDir = baseDir;
    }

    public string ExportPatients()
    {
        string path = PrepareFilePath("patients.txt");
        Patient[] patients = _clinic.Patients.GetAll();

        // using закриває файл навіть якщо під час запису станеться виняток.
        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

        WriteHeader(writer, "Пацієнти");

        for (int i = 0; i < patients.Length; i++)
        {
            Patient p = patients[i];

            writer.WriteLine(
                $"{i + 1,3}. [{p.Id}] {p.FullName} | " +
                $"{ClinicFormatter.FormatAge(p.Age)} | " +
                $"{ClinicFormatter.FormatBloodType(p.BloodType)} | " +
                $"{ClinicFormatter.FormatPhone(p.Phone)}");
        }

        WriteFooter(writer, patients.Length);

        return path;
    }

    public string ExportAppointments()
    {
        string path = PrepareFilePath("appointments.txt");
        Appointment[] appointments = _clinic.Appointments.GetAll();

        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

        WriteHeader(writer, "Записи на прийом");

        for (int i = 0; i < appointments.Length; i++)
        {
            writer.WriteLine($"{i + 1,3}. {appointments[i]}");
        }

        WriteFooter(writer, appointments.Length);

        return path;
    }

    public string ExportBilling()
    {
        string path = PrepareFilePath("billing.txt");
        IPayable[] unpaid = _clinic.Billing.GetAllUnpaid();

        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

        WriteHeader(writer, "Неоплачені записи");

        for (int i = 0; i < unpaid.Length; i++)
        {
            writer.WriteLine(
                $"{i + 1,3}. {unpaid[i]} | Сума: {unpaid[i].GetCost():F2} грн");
        }

        WriteFooter(writer, unpaid.Length);
        writer.WriteLine($"Загальний борг: {_clinic.Billing.GetTotalDebt():F2} грн");

        return path;
    }

    public string ExportTreatmentPlans()
    {
        string path = PrepareFilePath("treatment_plans.txt");
        TreatmentPlan[] plans = _clinic.TreatmentPlans.GetAll();

        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

        WriteHeader(writer, "Плани лікування");

        for (int i = 0; i < plans.Length; i++)
        {
            writer.WriteLine($"{i + 1,3}. {plans[i]}");
        }

        WriteFooter(writer, plans.Length);

        return path;
    }

    public string[] ExportAll()
    {
        string[] paths = new string[4];

        paths[0] = ExportPatients();
        paths[1] = ExportAppointments();
        paths[2] = ExportBilling();
        paths[3] = ExportTreatmentPlans();

        return paths;
    }

    // Тека reports/yyyy-MM-dd/ спільна для всіх звітів; CreateDirectory не падає, якщо вона вже є.
    private string PrepareFilePath(string fileName)
    {
        string dir = Path.Combine(_baseDir, DateTime.Today.ToString("yyyy-MM-dd"));

        Directory.CreateDirectory(dir);

        return Path.Combine(dir, fileName);
    }

    private static void WriteHeader(StreamWriter writer, string title)
    {
        writer.WriteLine($"=== {title} — звіт ===");
        writer.WriteLine($"Згенеровано: {DateTime.Now:dd.MM.yyyy HH:mm}");
        writer.WriteLine(Separator);
    }

    private static void WriteFooter(StreamWriter writer, int count)
    {
        writer.WriteLine(Separator);
        writer.WriteLine($"Всього: {count}");
    }
}
