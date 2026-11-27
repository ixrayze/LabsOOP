using System.Text;
using ClinicApp.Events;

namespace ClinicApp.Utils;

// Рахує події за сесію і реагує на скасування з іншої підсистеми (черга очікування),
// не створюючи прямої залежності між AppointmentManager і чергою.
public class SessionEventTracker
{
    private readonly Clinic _clinic;

    public int PatientsAdded { get; private set; }
    public int AppointmentsBooked { get; private set; }
    public int UrgentBooked { get; private set; }
    public int AppointmentsCancelled { get; private set; }
    public int AppointmentsCompleted { get; private set; }
    public int PaymentsReceived { get; private set; }
    public int PlansCompleted { get; private set; }

    public SessionEventTracker(Clinic clinic)
    {
        _clinic = clinic;
    }

    public void OnPatientAdded(object? sender, PatientEventArgs e) => PatientsAdded++;

    public void OnAppointmentBooked(object? sender, AppointmentEventArgs e) => AppointmentsBooked++;

    public void OnUrgentAppointmentBooked(object? sender, AppointmentEventArgs e) => UrgentBooked++;

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e) => AppointmentsCompleted++;

    public void OnPaymentReceived(object? sender, PaymentEventArgs e) => PaymentsReceived++;

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e) => PlansCompleted++;

    public void OnAppointmentCancelled(object? sender, AppointmentEventArgs e)
    {
        AppointmentsCancelled++;

        // Peek, а не Dequeue: трекер лише повідомляє, прийом — дія користувача.
        if (!_clinic.WaitingRoom.IsEmpty)
        {
            Console.WriteLine(
                $"  [ЧЕРГА] Слот звільнився. Наступний: {_clinic.WaitingRoom.Peek().FullName}");
        }
    }

    public void PrintSummary()
    {
        Console.WriteLine();
        Console.Write(BuildSummary());
    }

    public void SaveSummary(string path = "session_summary.txt")
    {
        using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

        writer.WriteLine($"Сформовано: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.Write(BuildSummary());
    }

    // Один текст для консолі й файлу — щоб вони не розійшлися.
    private string BuildSummary()
    {
        StringBuilder summary = new StringBuilder();

        summary.AppendLine("=== Підсумок сесії ===");
        summary.AppendLine($"Пацієнтів додано:    {PatientsAdded}");
        summary.AppendLine($"Записів створено:    {AppointmentsBooked} (термінових: {UrgentBooked})");
        summary.AppendLine($"Скасовано:           {AppointmentsCancelled}");
        summary.AppendLine($"Завершено:           {AppointmentsCompleted}");
        summary.AppendLine($"Оплат:               {PaymentsReceived}");
        summary.AppendLine($"Планів завершено:    {PlansCompleted}");

        return summary.ToString();
    }
}
