using ClinicApp.Models;

namespace ClinicApp.Managers;

// Збирає умови по одній і комбінує їх через «і», «або», «не».
public class AppointmentFilter
{
    // null — порожній фільтр, що пропускає все.
    private Func<Appointment, bool>? _predicate;

    public AppointmentFilter Add(Func<Appointment, bool> predicate)
    {
        // Пастка замикання: якщо в лямбді звернутися до поля _predicate, вона захопить саме поле,
        // а не його поточне значення, і після присвоєння викличе сама себе — нескінченна рекурсія.
        // Тому спершу копіюємо поточний предикат у локальну змінну, яка далі вже не змінюється.
        Func<Appointment, bool>? current = _predicate;

        if (current == null)
        {
            _predicate = predicate;
        }
        else
        {
            _predicate = a => current(a) && predicate(a);
        }

        return this;
    }

    public AppointmentFilter And(Func<Appointment, bool> predicate)
    {
        return Add(predicate);
    }

    public AppointmentFilter Or(Func<Appointment, bool> predicate)
    {
        Func<Appointment, bool>? current = _predicate;

        if (current == null)
        {
            _predicate = predicate;
        }
        else
        {
            _predicate = a => current(a) || predicate(a);
        }

        return this;
    }

    public AppointmentFilter Negate()
    {
        Func<Appointment, bool>? current = _predicate;

        if (current == null)
        {
            // Порожній фільтр пропускає все, тож його заперечення не пропускає нічого.
            _predicate = a => false;
        }
        else
        {
            _predicate = a => !current(a);
        }

        return this;
    }

    public IEnumerable<Appointment> Apply(IEnumerable<Appointment> source)
    {
        if (_predicate == null)
        {
            return source;
        }

        return source.Where(_predicate);
    }

    public void Reset()
    {
        _predicate = null;
    }
}
