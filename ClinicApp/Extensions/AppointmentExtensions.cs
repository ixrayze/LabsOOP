using ClinicApp.Models;

namespace ClinicApp.Extensions;

// Кожна умова названа одним словом і написана один раз — далі її викликають ланцюгом,
// ніби метод завжди був у IEnumerable<Appointment>: all.Unpaid().TotalCost().
public static class AppointmentExtensions
{
    public static IEnumerable<Appointment> Unpaid(this IEnumerable<Appointment> source)
    {
        return source.Where(a => !a.IsPaid && !a.IsCancelled);
    }

    public static IEnumerable<Appointment> Upcoming(this IEnumerable<Appointment> source)
    {
        return source.Where(a => a.IsUpcoming);
    }

    public static IEnumerable<Appointment> ByDoctor(this IEnumerable<Appointment> source, int doctorId)
    {
        return source.Where(a => a.DoctorId == doctorId);
    }

    public static IEnumerable<Appointment> ByPatient(this IEnumerable<Appointment> source, int patientId)
    {
        return source.Where(a => a.PatientId == patientId);
    }

    public static IEnumerable<Appointment> Overdue(this IEnumerable<Appointment> source)
    {
        return source.Where(a => a.ScheduledAt < DateTime.Now && !a.IsCancelled && !a.IsPaid);
    }

    // minCost потрапляє в лямбду — замикання: лямбда пам'ятає його і після виходу з методу.
    public static IEnumerable<Appointment> CostAbove(this IEnumerable<Appointment> source, decimal minCost)
    {
        return source.Where(a => a.GetCost() > minCost);
    }

    // Термінальний метод: повертає число, а не продовження ланцюга.
    public static decimal TotalCost(this IEnumerable<Appointment> source)
    {
        return source.Sum(a => a.GetCost());
    }
}
